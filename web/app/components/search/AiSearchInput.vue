<template>
  <form
    class="border-line bg-surface relative flex items-center gap-3 rounded-[18px] border py-2 pr-2 pl-5.5 shadow-[0_24px_70px_-24px_var(--glow)] [view-transition-name:ai-search-field]"
    role="search"
    @submit.prevent="submit"
  >
    <input
      :value="modelValue"
      type="text"
      aria-label="Ask about my work"
      placeholder="What has Joe built with .NET?"
      class="text-text min-w-0 flex-1 border-0 bg-transparent py-3.5 text-lg outline-none"
      data-testid="ai-search-input"
      @input="emit('update:modelValue', ($event.target as HTMLInputElement).value)"
    />
    <button
      type="submit"
      class="bg-accent text-accent-ink rounded-xl px-5.5 py-3.5 text-[15px] font-medium"
      data-testid="ai-search-submit"
    >
      Ask
    </button>
  </form>
</template>

<script setup lang="ts">
interface Props {
  modelValue: string
}

const props = defineProps<Props>()

const emit = defineEmits<{
  (e: 'update:modelValue' | 'submit', value: string): void
}>()

function submit() {
  const question = props.modelValue.trim()
  if (question) emit('submit', question)
}
</script>
