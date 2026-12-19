<template>
  <ReferenceAdminList />
</template>

<script setup lang="ts">
import { definePageMeta } from '#imports'
import useMeta from '~/composables/useMeta'
import ReferenceAdminList from '~/components/reference/list/ReferenceAdminList.vue'

definePageMeta({ middleware: 'auth' })

const { updateMeta } = useMeta()
updateMeta({ title: 'References' })
</script>
