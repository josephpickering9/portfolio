<template>
  <div
    class="rounded-card border-line bg-surface flex flex-wrap items-center justify-between gap-4 border px-6 py-5.5"
    role="alert"
    data-testid="load-error"
  >
    <div class="flex items-center gap-3">
      <Icon name="heroicons:exclamation-triangle" size="22" class="text-accent shrink-0" />
      <span>{{ message }}</span>
    </div>
    <button
      type="button"
      class="bg-accent text-accent-ink rounded-full px-4 py-2.25 text-sm font-medium"
      data-testid="load-error-retry"
      @click="emit('retry')"
    >
      Retry
    </button>
  </div>
</template>

<script setup lang="ts">
interface Props {
  message?: string
}

withDefaults(defineProps<Props>(), {
  message: "Couldn't load projects. Check your connection and try again.",
})

const emit = defineEmits<{ (e: 'retry'): void }>()
</script>
