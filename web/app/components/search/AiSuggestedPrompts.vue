<template>
  <div class="relative flex min-h-10 flex-wrap justify-center gap-2 [view-transition-name:ai-search-prompts]">
    <button
      v-for="prompt in prompts"
      :key="prompt.text"
      type="button"
      class="border-line bg-surface text-text hover:border-accent flex items-center gap-2 rounded-full border px-3.5 py-2.25 text-left text-sm transition-colors duration-200"
      data-testid="suggested-prompt"
      @click="emit('select', prompt.text)"
    >
      <Icon :name="prompt.icon" class="shrink-0" />
      {{ prompt.text }}
    </button>
    <button
      type="button"
      class="border-line text-muted hover:text-text flex items-center gap-1.5 rounded-full border border-dashed px-3.5 py-2.25 text-sm"
      aria-label="More prompts"
      @click="emit('shuffle')"
    >
      <Icon name="mdi:shuffle-variant" />
      More
    </button>
  </div>
</template>

<script setup lang="ts">
import type { AiPrompt } from '~/data/AiPrompts'

interface Props {
  prompts: AiPrompt[]
}

defineProps<Props>()

const emit = defineEmits<{
  (e: 'select', value: string): void
  (e: 'shuffle'): void
}>()
</script>
