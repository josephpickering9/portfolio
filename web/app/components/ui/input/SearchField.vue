<template>
  <label class="border-line bg-surface focus-within:border-accent flex items-center gap-2.5 rounded-xl border px-4">
    <Icon name="heroicons:magnifying-glass" class="text-muted shrink-0" />
    <span class="sr-only">{{ placeholder }}</span>
    <input
      :value="modelValue"
      type="search"
      :placeholder="placeholder"
      data-testid="search-field"
      class="text-text min-w-0 flex-1 border-0 bg-transparent py-3.25 text-[15px] outline-none"
      @input="emit('update:modelValue', ($event.target as HTMLInputElement).value)"
      @keydown.enter="emit('enter')"
    />
  </label>
</template>

<script setup lang="ts">
interface Props {
  modelValue: string
  placeholder: string
}

defineProps<Props>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void
  (e: 'enter'): void
}>()
</script>
