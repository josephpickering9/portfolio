<template>
  <FormLayout
    :copy="copy"
    :show-delete="Boolean(id)"
    :loading="loading"
    :saving="referenceStore.referenceSaving"
    :deleting="referenceStore.referenceDeleting"
    @save="save"
    @delete="remove"
  >
    <div v-if="referenceStore.referenceLoading" class="skeleton-pulse h-120 rounded-panel border border-line bg-surface" aria-hidden="true" />
    <div v-else class="grid items-start gap-5 lg:grid-cols-3">
      <section class="flex min-w-0 flex-col gap-5 rounded-panel border border-line bg-surface p-6.5 lg:col-span-2">
        <h2 class="m-0 font-display text-[26px] font-normal">Reference</h2>
        <FormGroup label="Name" required :errors="v$.form.name.$errors">
          <TextInput v-model="form.name" placeholder="Full name" :disabled="loading" />
        </FormGroup>
        <FormGroup label="Role" required :errors="v$.form.role.$errors">
          <TextInput v-model="form.role" placeholder="Engineering Manager" :disabled="loading" />
        </FormGroup>
        <FormGroup label="Organisation" required :errors="v$.form.organisation.$errors">
          <TextInput v-model="form.organisation" placeholder="Company name" :disabled="loading" />
        </FormGroup>
        <FormGroup label="Relationship" helper="How you worked together, e.g. Line manager, or Tech lead on the Pulse project">
          <TextInput v-model="form.relationship" :disabled="loading" />
        </FormGroup>
        <FormGroup label="Quote" required :errors="v$.form.quote.$errors" helper="Use the wording they approved">
          <TextArea v-model="form.quote" :rows="QUOTE_ROWS" :disabled="loading" />
        </FormGroup>
      </section>
      <div class="flex min-w-0 flex-col gap-5">
        <section class="flex flex-col gap-4 rounded-panel border border-line bg-surface p-6.5">
          <h2 class="m-0 font-display text-[26px] font-normal">Display</h2>
          <Toggle v-model="isVisible" label="Visible" description="Show this on the home page" :disabled="loading" />
          <FormGroup label="Order" helper="Lowest first" :errors="v$.displayOrderText.$errors">
            <TextInput v-model="displayOrderText" mono :disabled="loading" />
          </FormGroup>
        </section>
        <section class="flex flex-col gap-4 rounded-panel border border-line bg-surface p-6.5">
          <h2 class="m-0 font-display text-[26px] font-normal">Link</h2>
          <FormGroup label="LinkedIn" :errors="v$.form.linkedInUrl.$errors">
            <TextInput v-model="form.linkedInUrl" placeholder="https://www.linkedin.com/in/…" :disabled="loading" />
          </FormGroup>
        </section>
      </div>
    </div>
  </FormLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useVuelidate } from '@vuelidate/core'
import { helpers, required } from '@vuelidate/validators'
import type { CreateReference, Reference } from '@api'
import { useReferenceStore } from '~/store/ReferenceStore'
import { useEntityForm } from '~/composables/useEntityForm'
import { defaultReferenceForm } from '~/utils/default-helper'
import { getEntityFormCopy } from '~/utils/entity-form-helper'
import { buildReferencePayload, isDisplayOrder, referenceToForm } from '~/utils/reference-helper'
import { HTTPS_URL_MESSAGE, isHttpsUrl } from '~/utils/validation-helper'
import FormLayout from '~/components/ui/layout/FormLayout.vue'
import FormGroup from '~/components/ui/form/FormGroup.vue'
import TextInput from '~/components/ui/input/TextInput.vue'
import TextArea from '~/components/ui/input/TextArea.vue'
import Toggle from '~/components/ui/input/Toggle.vue'

interface Props {
  id?: string
}

const props = withDefaults(defineProps<Props>(), {
  id: undefined,
})

const ENTITY_NAME = 'reference'
const QUOTE_ROWS = 8
const DISPLAY_ORDER_MESSAGE = 'Enter a whole number, 0 or more'

const referenceStore = useReferenceStore()
const entityForm = useEntityForm<Reference, CreateReference>({
  entityName: ENTITY_NAME,
  listRoute: '/references',
  actions: {
    get: referenceStore.getReference,
    create: referenceStore.createReference,
    update: referenceStore.updateReference,
    delete: referenceStore.deleteReference,
  },
  state: {
    loadError: () => referenceStore.referenceError,
    saveError: () => referenceStore.referenceSaveError,
    deleteError: () => referenceStore.referenceDeleteError,
  },
})

const form = ref<CreateReference>({ ...defaultReferenceForm })
const displayOrderText = ref(String(defaultReferenceForm.displayOrder))

const rules = computed(() => ({
  form: {
    name: { required },
    role: { required },
    organisation: { required },
    quote: { required },
    linkedInUrl: { https: helpers.withMessage(HTTPS_URL_MESSAGE, (value: string | null | undefined) => isHttpsUrl(value)) },
  },
  displayOrderText: { whole: helpers.withMessage(DISPLAY_ORDER_MESSAGE, (value: string) => isDisplayOrder(value)) },
}))
const v$ = useVuelidate(rules, { form, displayOrderText })

const isVisible = computed({
  get: () => form.value.isVisible ?? true,
  set: (value: boolean) => {
    form.value.isVisible = value
  },
})
const loading = computed(() => Boolean(referenceStore.referenceSaving || referenceStore.referenceLoading))
const copy = computed(() => getEntityFormCopy(ENTITY_NAME, Boolean(props.id), form.value.name))

async function save() {
  if (!(await v$.value.$validate())) return entityForm.invalid()
  await entityForm.save(props.id, buildReferencePayload(form.value, displayOrderText.value))
}

async function remove() {
  if (props.id) await entityForm.remove(props.id)
}

onMounted(async () => {
  if (!props.id) return
  const reference = await entityForm.fetch(props.id)
  if (!reference) return

  form.value = referenceToForm(reference)
  displayOrderText.value = String(reference.displayOrder)
})
</script>
