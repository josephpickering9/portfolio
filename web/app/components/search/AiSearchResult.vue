<template>
  <div
    class="border-line bg-surface relative flex flex-col gap-5.5 rounded-[18px] border p-6.5 [view-transition-name:ai-search-answer]"
    data-testid="ai-search-result"
  >
    <div class="flex flex-wrap items-baseline justify-between gap-3">
      <span
        class="font-display flex-[1_1_300px] text-[28px] leading-[1.15] text-balance"
        data-testid="ai-search-question"
      >
        {{ result.question }}
      </span>
      <button
        type="button"
        class="border-line text-muted hover:text-text rounded-full border px-3 py-1.75 text-[13px]"
        data-testid="ai-search-reset"
        @click="emit('reset')"
      >
        New search
      </button>
    </div>

    <div v-if="result.thinking" class="flex flex-col gap-3.5" aria-live="polite" data-testid="ai-search-thinking">
      <div class="text-muted flex items-center gap-3 text-sm">
        <span class="flex gap-1.5" aria-hidden="true">
          <span
            v-for="delay in DOT_DELAY_CLASSES"
            :key="delay"
            class="pf-dot bg-accent size-2 rounded-full"
            :class="delay"
          />
        </span>
        <span>Searching my projects…</span>
      </div>
      <div
        v-for="width in SHIMMER_WIDTH_CLASSES"
        :key="width"
        class="skeleton-pulse bg-surface2 h-3.5 rounded-md"
        :class="width"
      />
    </div>

    <div
      v-else-if="result.failed"
      class="border-line bg-surface2 flex flex-wrap items-center justify-between gap-3.5 rounded-xl border px-4.5 py-4"
      role="alert"
      data-testid="ai-search-error"
    >
      <div class="flex items-center gap-2.5">
        <Icon name="heroicons:exclamation-triangle" size="20" class="text-accent" />
        <span>AI search is unavailable right now.</span>
      </div>
      <div class="flex gap-2">
        <button
          type="button"
          class="bg-accent text-accent-ink rounded-full px-3.5 py-2 text-sm font-medium"
          data-testid="ai-search-retry"
          @click="emit('retry')"
        >
          Try again
        </button>
        <NuxtLink to="/projects" class="border-line rounded-full border px-3.5 py-2 text-sm">Browse projects</NuxtLink>
      </div>
    </div>

    <template v-else-if="result.answer">
      <div class="rich-text text-[17px] leading-[1.7]" aria-live="polite" data-testid="ai-search-answer">
        <div class="contents" v-html="renderedAnswer" />
        <span v-if="revealing" class="text-accent" aria-hidden="true">▍</span>
      </div>

      <div v-if="!revealing && result.citations.length" class="border-line flex flex-col gap-3 border-t pt-5">
        <span class="eyebrow text-muted">{{ formatCount(result.citations.length, 'cited project') }}</span>
        <div class="grid grid-cols-[repeat(auto-fill,minmax(min(100%,220px),1fr))] gap-3">
          <NuxtLink
            v-for="project in result.citations"
            :key="project.slug"
            :to="`/projects/${project.slug}`"
            class="border-line bg-bg text-text hover:border-accent hover:text-text flex flex-col overflow-hidden rounded-xl border transition-[border-color,transform] duration-300 hover:-translate-y-0.75"
            data-testid="ai-search-citation"
          >
            <NuxtImg
              v-if="project.cardImageUrl"
              format="webp"
              :src="getImageUrl(project.cardImageUrl)"
              :alt="project.title"
              width="260"
              height="146"
              fit="cover"
              :modifiers="{ position: 'left top' }"
              sizes="100vw sm:50vw md:260px"
              loading="lazy"
              class="bg-surface2 block aspect-video w-full object-cover object-left-top"
            />
            <div v-else class="bg-surface2 aspect-video" />
            <div class="flex flex-col gap-1 px-3.5 py-3">
              <span class="font-semibold">{{ project.title }}</span>
              <span class="text-muted text-[13px] leading-[1.45]">{{ project.shortDescription }}</span>
            </div>
          </NuxtLink>
        </div>
      </div>
      <span v-else-if="!revealing && !result.citationsLoading" class="text-muted text-sm">
        No projects were cited for this answer.
      </span>
    </template>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch } from 'vue'
import type { AiAnswer } from '~/types/AiAnswer'
import { useReducedMotion } from '~/composables/useReducedMotion'
import { useImageUrl } from '~/composables/useImageUrl'
import { renderMarkdown } from '~/utils/markdown-helper'
import { formatCount } from '~/utils/string-helper'

interface Props {
  result: AiAnswer
}

const props = defineProps<Props>()

const emit = defineEmits<{
  (e: 'reset' | 'retry'): void
}>()

const DOT_DELAY_CLASSES = ['[--dot-delay:0ms]', '[--dot-delay:150ms]', '[--dot-delay:300ms]']
const SHIMMER_WIDTH_CLASSES = ['w-[92%]', 'w-[78%]', 'w-[64%]']
const CHARS_PER_TICK = 7
const TICK_MS = 16

const { prefersReducedMotion } = useReducedMotion()
const { getImageUrl } = useImageUrl()

const shown = ref(0)
let timer: ReturnType<typeof setInterval> | undefined

const revealing = computed(() => shown.value < props.result.answer.length)
const renderedAnswer = computed(() => renderMarkdown(props.result.answer.slice(0, shown.value)))

function stopReveal() {
  if (timer) clearInterval(timer)
  timer = undefined
}

function startReveal() {
  stopReveal()
  shown.value = 0
  if (prefersReducedMotion()) {
    shown.value = props.result.answer.length
    return
  }
  timer = setInterval(() => {
    shown.value = Math.min(props.result.answer.length, shown.value + CHARS_PER_TICK)
    if (!revealing.value) stopReveal()
  }, TICK_MS)
}

onBeforeUnmount(stopReveal)

watch(
  () => props.result.answer,
  (answer) => {
    if (answer) startReveal()
    else stopReveal()
  },
  { immediate: true },
)
</script>
