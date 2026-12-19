import { defineStore } from 'pinia'
import { ref } from 'vue'
import { deleteReferenceById, getReference, getReferenceAll, getReferenceById, postReference, putReferenceById } from '@api'
import type { CreateReference, Reference } from '@api'
import { asyncForm, isAwaitingData, tryCatchFinally, unwrap } from '~/utils/async-helper'

export const useReferenceStore = defineStore('referenceStore', {
  state: () => ({
    referencesForm: asyncForm<Reference[]>(),
    allReferencesForm: asyncForm<Reference[]>(),
    referenceForm: asyncForm<Reference>(),
    referenceSaveForm: asyncForm<Reference>(),
    referenceDeleteForm: asyncForm<unknown>(),
  }),
  getters: {
    references: (state) => state.referencesForm.data ?? [],
    referencesLoading: (state) => state.referencesForm.loading,
    referencesPending: (state) => isAwaitingData(state.referencesForm),
    referencesError: (state) => state.referencesForm.error,
    allReferences: (state) => state.allReferencesForm.data ?? [],
    allReferencesLoading: (state) => state.allReferencesForm.loading,
    allReferencesPending: (state) => isAwaitingData(state.allReferencesForm),
    allReferencesError: (state) => state.allReferencesForm.error,
    reference: (state) => state.referenceForm.data,
    referenceLoading: (state) => state.referenceForm.loading,
    referenceError: (state) => state.referenceForm.error,
    referenceSaving: (state) => state.referenceSaveForm.loading,
    referenceSaveError: (state) => state.referenceSaveForm.error,
    referenceDeleting: (state) => state.referenceDeleteForm.loading,
    referenceDeleteError: (state) => state.referenceDeleteForm.error,
  },
  actions: {
    async getReferences(): Promise<Reference[]> {
      if (this.referencesForm.loading) return []

      const references = await tryCatchFinally(ref(this.referencesForm), async () => unwrap(await getReference()))
      return references ?? []
    },
    async ensureReferences(): Promise<void> {
      if (!this.referencesForm.data) await this.getReferences()
    },
    async getAllReferences(): Promise<Reference[]> {
      if (this.allReferencesForm.loading) return []

      const references = await tryCatchFinally(ref(this.allReferencesForm), async () => unwrap(await getReferenceAll()))
      return references ?? []
    },
    async getReference(id: string): Promise<Reference | undefined> {
      if (!id || this.referenceForm.loading) return undefined

      return await tryCatchFinally(ref(this.referenceForm), async () => unwrap(await getReferenceById({ path: { id } })))
    },
    async createReference(reference: CreateReference): Promise<Reference | undefined> {
      if (this.referenceSaveForm.loading) return undefined

      const created = await tryCatchFinally(ref(this.referenceSaveForm), async () => unwrap(await postReference({ body: reference })))
      if (created) this.dropCachedLists()
      return created
    },
    async updateReference(id: string, reference: CreateReference): Promise<Reference | undefined> {
      if (this.referenceSaveForm.loading) return undefined

      const updated = await tryCatchFinally(ref(this.referenceSaveForm), async () =>
        unwrap(await putReferenceById({ path: { id }, body: reference })),
      )
      if (updated) this.dropCachedLists()
      return updated
    },
    async deleteReference(id: string): Promise<void> {
      if (!id || this.referenceDeleteForm.loading) return

      await tryCatchFinally(ref(this.referenceDeleteForm), async () => unwrap(await deleteReferenceById({ path: { id } })))
      if (this.referenceDeleteForm.error) return

      this.dropCachedLists()
      if (this.referenceForm.data?.id === id) this.referenceForm.data = undefined
    },
    dropCachedLists(): void {
      this.referencesForm.data = undefined
      this.allReferencesForm.data = undefined
    },
  },
})
