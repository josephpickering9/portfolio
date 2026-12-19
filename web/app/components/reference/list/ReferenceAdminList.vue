<template>
  <div class="mx-auto flex w-full max-w-300 flex-col gap-10 px-7 pt-16 pb-24">
    <div class="flex flex-wrap items-end justify-between gap-6">
      <PageHeader eyebrow="References" title="Manage references" lede="Quotes from people I've worked with. Hidden references don't appear on the home page." />
      <FormButton href="/references/new" label="New reference" icon="heroicons:plus" />
    </div>

    <LoadError
      v-if="referenceStore.allReferencesError && !referenceStore.allReferencesLoading"
      message="Couldn't load references. Check your connection and try again."
      @retry="referenceStore.getAllReferences()"
    />
    <div v-else-if="referenceStore.allReferencesPending" class="skeleton-pulse h-60 rounded-panel border border-line bg-surface" aria-hidden="true" />
    <p v-else-if="!referenceStore.allReferences.length" class="m-0 text-muted" data-testid="references-empty">No references yet.</p>
    <ul v-else class="m-0 flex list-none flex-col gap-3 p-0">
      <li
        v-for="reference in referenceStore.allReferences"
        :key="reference.id"
        class="flex flex-wrap items-center justify-between gap-4 rounded-card border border-line bg-surface px-6 py-4.5"
        data-testid="reference-row"
      >
        <div class="flex min-w-0 flex-col gap-1">
          <span class="font-semibold">{{ reference.name }}</span>
          <span class="text-sm text-muted">{{ describeReferee(reference) }}</span>
        </div>
        <div class="flex items-center gap-3">
          <span class="font-mono text-xs text-muted">#{{ reference.displayOrder }}</span>
          <span class="rounded-full border border-line px-3 py-1 text-xs" :class="reference.isVisible ? 'text-ok' : 'text-muted'">
            {{ reference.isVisible ? 'Visible' : 'Hidden' }}
          </span>
          <FormButton :href="`/references/${reference.id}/update`" label="Edit" variant="outline" icon="heroicons:pencil" />
        </div>
      </li>
    </ul>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useReferenceStore } from '~/store/ReferenceStore'
import { describeReferee } from '~/utils/reference-helper'
import PageHeader from '~/components/ui/layout/PageHeader.vue'
import FormButton from '~/components/ui/form/FormButton.vue'
import LoadError from '~/components/feedback/LoadError.vue'

const referenceStore = useReferenceStore()

onMounted(() => referenceStore.getAllReferences())
</script>
