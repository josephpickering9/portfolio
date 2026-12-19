<template>
  <ReferenceForm />
</template>

<script setup lang="ts">
import { definePageMeta } from '#imports'
import useMeta from '~/composables/useMeta'
import ReferenceForm from '~/components/reference/form/ReferenceForm.vue'

definePageMeta({ middleware: 'auth' })

const { updateMeta } = useMeta()
updateMeta({ title: 'New reference' })
</script>
