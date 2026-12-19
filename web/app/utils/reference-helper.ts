import type { CreateReference, Reference } from '@api'

const DISPLAY_ORDER_PATTERN = /^\d+$/

export function isDisplayOrder(value: string): boolean {
  return DISPLAY_ORDER_PATTERN.test(value.trim())
}

export function referenceToForm(reference: Reference): CreateReference {
  return {
    name: reference.name,
    role: reference.role,
    organisation: reference.organisation,
    relationship: reference.relationship ?? '',
    quote: reference.quote,
    linkedInUrl: reference.linkedInUrl ?? '',
    displayOrder: reference.displayOrder,
    isVisible: reference.isVisible,
  }
}

export function buildReferencePayload(form: CreateReference, displayOrderText: string): CreateReference {
  return {
    ...form,
    name: form.name.trim(),
    role: form.role.trim(),
    organisation: form.organisation.trim(),
    relationship: form.relationship?.trim() || undefined,
    quote: form.quote.trim(),
    linkedInUrl: form.linkedInUrl?.trim() || undefined,
    displayOrder: Number(displayOrderText.trim()),
  }
}

export function describeReferee(reference: Pick<Reference, 'role' | 'organisation'>): string {
  return `${reference.role}, ${reference.organisation}`
}
