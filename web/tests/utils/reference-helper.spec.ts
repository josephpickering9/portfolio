import { describe, expect, it } from 'vitest'
import type { CreateReference, Reference } from '@api'
import { buildReferencePayload, describeReferee, isDisplayOrder, referenceToForm } from '~/utils/reference-helper'

const reference: Reference = {
  id: 'ref-1',
  name: 'Jane Doe',
  role: 'Engineering Manager',
  organisation: 'Acme',
  relationship: 'Line manager',
  quote: 'A reliable engineer.',
  linkedInUrl: 'https://www.linkedin.com/in/jane-doe',
  displayOrder: 2,
  isVisible: false,
}

describe('isDisplayOrder', () => {
  it('accepts whole numbers, including zero and padded input', () => {
    expect(isDisplayOrder('0')).toBe(true)
    expect(isDisplayOrder('12')).toBe(true)
    expect(isDisplayOrder(' 3 ')).toBe(true)
  })

  it('rejects empty, negative, decimal and non-numeric input', () => {
    expect(isDisplayOrder('')).toBe(false)
    expect(isDisplayOrder('-1')).toBe(false)
    expect(isDisplayOrder('1.5')).toBe(false)
    expect(isDisplayOrder('abc')).toBe(false)
  })
})

describe('referenceToForm', () => {
  it('copies the editable fields', () => {
    expect(referenceToForm(reference)).toEqual({
      name: 'Jane Doe',
      role: 'Engineering Manager',
      organisation: 'Acme',
      relationship: 'Line manager',
      quote: 'A reliable engineer.',
      linkedInUrl: 'https://www.linkedin.com/in/jane-doe',
      displayOrder: 2,
      isVisible: false,
    })
  })

  it('turns missing optional fields into empty strings for the inputs', () => {
    const form = referenceToForm({ ...reference, relationship: null, linkedInUrl: undefined })

    expect(form.relationship).toBe('')
    expect(form.linkedInUrl).toBe('')
  })
})

describe('buildReferencePayload', () => {
  const form: CreateReference = {
    name: '  Jane Doe ',
    role: ' Engineering Manager',
    organisation: 'Acme ',
    relationship: '  ',
    quote: ' A reliable engineer. ',
    linkedInUrl: '',
    displayOrder: 0,
    isVisible: true,
  }

  it('trims text, drops blank optional fields and parses the display order', () => {
    expect(buildReferencePayload(form, ' 4 ')).toEqual({
      name: 'Jane Doe',
      role: 'Engineering Manager',
      organisation: 'Acme',
      relationship: undefined,
      quote: 'A reliable engineer.',
      linkedInUrl: undefined,
      displayOrder: 4,
      isVisible: true,
    })
  })

  it('keeps provided optional fields', () => {
    const payload = buildReferencePayload({ ...form, relationship: ' Mentor ', linkedInUrl: ' https://example.com ' }, '0')

    expect(payload.relationship).toBe('Mentor')
    expect(payload.linkedInUrl).toBe('https://example.com')
  })
})

describe('describeReferee', () => {
  it('joins role and organisation', () => {
    expect(describeReferee(reference)).toBe('Engineering Manager, Acme')
  })
})
