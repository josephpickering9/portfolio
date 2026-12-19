<template>
  <ReferenceForm :id="id" />
</template>

<script setup lang="ts">
import { useRoute } from 'vue-router'
import { definePageMeta } from '#imports'
import useMeta from '~/composables/useMeta'
import ReferenceForm from '~/components/reference/form/ReferenceForm.vue'

definePageMeta({ middleware: 'auth' })

const route = useRoute()
const id = String(route.params['id'])

const { updateMeta } = useMeta()
updateMeta({ title: 'Update reference' })
</script>
