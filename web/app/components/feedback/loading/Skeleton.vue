<template>
  <div v-if="type === LoadingType.CARD" class="flex flex-col gap-4" aria-hidden="true" data-testid="skeleton">
    <div class="skeleton-pulse rounded-card border-line bg-surface aspect-16/10 border" />
    <div class="skeleton-pulse bg-surface2 h-5.5 w-[45%] rounded-md" />
    <div class="skeleton-pulse bg-surface2 h-3.5 w-[85%] rounded-md" />
  </div>
  <div v-else class="flex flex-col gap-3.5" aria-hidden="true" data-testid="skeleton">
    <div class="flex items-center gap-4">
      <div class="skeleton-pulse bg-surface2 size-12 shrink-0 rounded-full" />
      <div class="skeleton-pulse bg-surface2 h-7 w-55 max-w-full rounded-md" />
    </div>
    <div class="skeleton-pulse bg-surface2 h-3.5 w-4/5 max-w-150 rounded-md" />
    <div class="skeleton-pulse bg-surface2 h-3.5 w-3/5 max-w-115 rounded-md" />
  </div>
</template>

<script setup lang="ts">
import { LoadingType } from '~/types/LoadingType'

interface Props {
  type?: LoadingType
}

withDefaults(defineProps<Props>(), {
  type: LoadingType.PROFILE,
})
</script>
