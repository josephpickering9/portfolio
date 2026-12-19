import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import type { CreateReference, Reference } from '@api'
import { ERROR_MESSAGES, ErrorCodes } from '~/types/errors'
import { fail, ok } from '../helpers/api-responses'

const api = vi.hoisted(() => ({
  getReference: vi.fn(),
  getReferenceAll: vi.fn(),
  getReferenceById: vi.fn(),
  postReference: vi.fn(),
  putReferenceById: vi.fn(),
  deleteReferenceById: vi.fn(),
}))

vi.mock('@api', async (importOriginal) => ({ ...(await importOriginal<object>()), ...api }))

const { useReferenceStore } = await import('~/store/ReferenceStore')

const reference = (id: string): Reference => ({
  id,
  name: id,
  role: 'Role',
  organisation: 'Org',
  quote: 'Quote',
  displayOrder: 0,
  isVisible: true,
})
const payload: CreateReference = { name: 'Jane', role: 'Role', organisation: 'Org', quote: 'Quote' }

describe('ReferenceStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.resetAllMocks()
  })

  describe('getReferences', () => {
    it('sets loading, then stores the visible references', async () => {
      const store = useReferenceStore()
      api.getReference.mockResolvedValue(ok([reference('a')]))

      const pending = store.getReferences()
      expect(store.referencesLoading).toBe(true)
      expect(await pending).toHaveLength(1)

      expect(store.references.map((item) => item.id)).toEqual(['a'])
      expect(store.referencesPending).toBe(false)
    })

    it('records the mapped error on failure', async () => {
      const store = useReferenceStore()
      api.getReference.mockResolvedValue(fail(ErrorCodes.InternalError, 500))

      expect(await store.getReferences()).toEqual([])
      expect(store.referencesError).toBe(ERROR_MESSAGES[ErrorCodes.InternalError])
      expect(store.referencesPending).toBe(false)
    })
  })

  describe('ensureReferences', () => {
    it('only loads when nothing is cached', async () => {
      const store = useReferenceStore()
      api.getReference.mockResolvedValue(ok([reference('a')]))

      await store.ensureReferences()
      await store.ensureReferences()

      expect(api.getReference).toHaveBeenCalledTimes(1)
    })
  })

  describe('getAllReferences', () => {
    it('stores every reference, hidden included', async () => {
      const store = useReferenceStore()
      api.getReferenceAll.mockResolvedValue(ok([reference('a'), { ...reference('b'), isVisible: false }]))

      await store.getAllReferences()

      expect(store.allReferences.map((item) => item.id)).toEqual(['a', 'b'])
      expect(store.allReferencesPending).toBe(false)
    })

    it('records an authorisation error', async () => {
      const store = useReferenceStore()
      api.getReferenceAll.mockResolvedValue(fail(ErrorCodes.Unauthorized, 401))

      await store.getAllReferences()

      expect(store.allReferencesError).toBe(ERROR_MESSAGES[ErrorCodes.Unauthorized])
    })
  })

  describe('getReference', () => {
    it('stores the loaded reference', async () => {
      const store = useReferenceStore()
      api.getReferenceById.mockResolvedValue(ok(reference('a')))

      await store.getReference('a')

      expect(store.reference?.id).toBe('a')
      expect(api.getReferenceById).toHaveBeenCalledWith({ path: { id: 'a' } })
    })

    it('records a not-found error', async () => {
      const store = useReferenceStore()
      api.getReferenceById.mockResolvedValue(fail(ErrorCodes.ReferenceNotFound, 404))

      expect(await store.getReference('missing')).toBeUndefined()
      expect(store.referenceError).toBe(ERROR_MESSAGES[ErrorCodes.ReferenceNotFound])
    })

    it('does nothing without an id', async () => {
      const store = useReferenceStore()

      expect(await store.getReference('')).toBeUndefined()
      expect(api.getReferenceById).not.toHaveBeenCalled()
    })
  })

  describe('createReference', () => {
    it('returns the created reference, sends JSON and clears the cached lists', async () => {
      const store = useReferenceStore()
      store.referencesForm.data = [reference('old')]
      store.allReferencesForm.data = [reference('old')]
      api.postReference.mockResolvedValue(ok(reference('new')))

      const pending = store.createReference(payload)
      expect(store.referenceSaving).toBe(true)

      expect((await pending)?.id).toBe('new')
      expect(api.postReference).toHaveBeenCalledWith({ body: payload })
      expect(store.referencesForm.data).toBeUndefined()
      expect(store.allReferencesForm.data).toBeUndefined()
      expect(store.referenceSaving).toBe(false)
    })

    it('keeps the cached lists and records the error when saving fails', async () => {
      const store = useReferenceStore()
      store.referencesForm.data = [reference('old')]
      api.postReference.mockResolvedValue(fail(ErrorCodes.QuoteRequired, 400))

      expect(await store.createReference(payload)).toBeUndefined()
      expect(store.referenceSaveError).toBe(ERROR_MESSAGES[ErrorCodes.QuoteRequired])
      expect(store.references).toHaveLength(1)
    })
  })

  describe('updateReference', () => {
    it('returns the updated reference and clears the cached lists', async () => {
      const store = useReferenceStore()
      store.referencesForm.data = [reference('a')]
      api.putReferenceById.mockResolvedValue(ok(reference('a')))

      expect((await store.updateReference('a', payload))?.id).toBe('a')
      expect(api.putReferenceById).toHaveBeenCalledWith({ path: { id: 'a' }, body: payload })
      expect(store.referencesForm.data).toBeUndefined()
    })

    it('records a not-found error', async () => {
      const store = useReferenceStore()
      api.putReferenceById.mockResolvedValue(fail(ErrorCodes.ReferenceNotFound, 404))

      expect(await store.updateReference('a', payload)).toBeUndefined()
      expect(store.referenceSaveError).toBe(ERROR_MESSAGES[ErrorCodes.ReferenceNotFound])
    })
  })

  describe('deleteReference', () => {
    it('clears the cached lists and the loaded reference', async () => {
      const store = useReferenceStore()
      store.referencesForm.data = [reference('a')]
      store.allReferencesForm.data = [reference('a')]
      store.referenceForm.data = reference('a')
      api.deleteReferenceById.mockResolvedValue(ok({}))

      const pending = store.deleteReference('a')
      expect(store.referenceDeleting).toBe(true)
      await pending

      expect(store.referencesForm.data).toBeUndefined()
      expect(store.allReferencesForm.data).toBeUndefined()
      expect(store.reference).toBeUndefined()
      expect(store.referenceDeleting).toBe(false)
    })

    it('keeps the cache and records the error when the delete fails', async () => {
      const store = useReferenceStore()
      store.referencesForm.data = [reference('a')]
      api.deleteReferenceById.mockResolvedValue(fail(ErrorCodes.Forbidden, 403))

      await store.deleteReference('a')

      expect(store.references).toHaveLength(1)
      expect(store.referenceDeleteError).toBe(ERROR_MESSAGES[ErrorCodes.Forbidden])
    })
  })
})
