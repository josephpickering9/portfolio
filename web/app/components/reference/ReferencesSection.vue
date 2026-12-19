<template>
  <section v-if="showSection" class="mx-auto w-full max-w-300 px-7 py-10" data-testid="references-section">
    <div class="mb-9 border-t border-line pt-7">
      <h2 class="m-0 font-display text-[44px] font-normal tracking-[-0.01em]">What people say</h2>
    </div>

    <LoadError
      v-if="referenceStore.referencesError && !referenceStore.referencesLoading"
      message="Couldn't load references. Check your connection and try again."
      @retry="referenceStore.getReferences()"
    />

    <ul v-else class="m-0 grid list-none grid-cols-[repeat(auto-fit,minmax(min(100%,360px),1fr))] gap-6 p-0">
      <li v-for="reference in referenceStore.references" :key="reference.id" class="flex" data-testid="reference-card">
        <figure class="m-0 flex w-full flex-col justify-between gap-6 rounded-panel border border-line bg-surface p-6.5">
          <blockquote class="m-0 text-[17px] leading-[1.6] text-pretty">
            <span aria-hidden="true" class="font-display text-accent">“</span>{{ reference.quote }}<span aria-hidden="true" class="font-display text-accent">”</span>
          </blockquote>
          <figcaption class="flex flex-col gap-1">
            <a
              v-if="reference.linkedInUrl"
              :href="reference.linkedInUrl"
              target="_blank"
              rel="noopener noreferrer"
              class="w-fit font-semibold text-text hover:text-accent"
            >
              {{ reference.name }}
            </a>
            <span v-else class="font-semibold">{{ reference.name }}</span>
            <span class="text-sm text-muted">{{ describeReferee(reference) }}</span>
            <span v-if="reference.relationship" class="font-mono text-xs text-muted">{{ reference.relationship }}</span>
          </figcaption>
        </figure>
      </li>
    </ul>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useReferenceStore } from '~/store/ReferenceStore'
import { describeReferee } from '~/utils/reference-helper'
import LoadError from '~/components/feedback/LoadError.vue'

const referenceStore = useReferenceStore()

const showSection = computed(() => referenceStore.references.length > 0 || Boolean(referenceStore.referencesError))
</script>
