import type { NuxtApp } from '#app'
import type { Pinia } from 'pinia'
import { useAsyncData } from '#imports'
import { useReferenceStore } from '~/store/ReferenceStore'

const REFERENCES_KEY = 'references'

async function loadReferences(nuxtApp: NuxtApp): Promise<boolean> {
  await useReferenceStore(nuxtApp.$pinia as Pinia).ensureReferences()
  return true
}

export default function useReferencesData() {
  return useAsyncData(REFERENCES_KEY, loadReferences, { lazy: true })
}
