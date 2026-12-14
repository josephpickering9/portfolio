<template>
  <NuxtLayout>
    <div class="relative mx-auto flex min-h-[70vh] w-full max-w-300 flex-col justify-center gap-6 px-7 py-24">
      <div
        class="pointer-events-none absolute inset-x-0 top-0 left-[30%] h-120 bg-[radial-gradient(closest-side,var(--glow),transparent)]"
        aria-hidden="true"
      />
      <span class="text-accent relative font-mono text-[13px] tracking-[0.06em] uppercase">
        Error {{ error.statusCode }}
      </span>
      <h1
        data-testid="error-heading"
        class="font-display relative m-0 text-[clamp(56px,10vw,136px)] leading-[0.9] font-normal tracking-tight"
      >
        <template v-if="isNotFound">
          Page not
          <span class="text-accent">found</span>
        </template>
        <template v-else>
          Something went
          <span class="text-accent">wrong</span>
        </template>
      </h1>
      <p class="text-muted relative m-0 max-w-140 text-[19px] leading-[1.55]">
        {{
          isNotFound
            ? "The page you're looking for doesn't exist or has moved."
            : 'An unexpected error occurred. Try again in a moment.'
        }}
      </p>
      <div class="relative flex flex-wrap gap-3">
        <button
          type="button"
          class="bg-accent text-accent-ink flex items-center gap-2 rounded-full px-5 py-3 text-[15px] font-medium"
          @click="goTo('/')"
        >
          Back to home
        </button>
        <button
          type="button"
          class="border-line text-text flex items-center gap-2 rounded-full border px-5 py-3 text-[15px] font-medium"
          @click="goTo('/projects')"
        >
          All projects
        </button>
        <button
          type="button"
          class="border-line text-text flex items-center gap-2 rounded-full border px-5 py-3 text-[15px] font-medium"
          @click="goTo('/search')"
        >
          <Icon name="mdi:robot-happy-outline" />
          Ask AI Search
        </button>
      </div>
    </div>
  </NuxtLayout>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { NuxtError } from '#app'
import { clearError, useHead } from '#imports'
import { useThemeStore } from '~/store/ThemeStore'
import { formatPageTitle } from '~/utils/meta-helper'
import { HTTP_NOT_FOUND } from '~/types/errors'

interface Props {
  error: NuxtError
}

const props = defineProps<Props>()

const themeStore = useThemeStore()

const isNotFound = computed(() => props.error.statusCode === HTTP_NOT_FOUND)

async function goTo(path: string) {
  await clearError({ redirect: path })
}

useHead({
  title: computed(() => formatPageTitle(isNotFound.value ? 'Page not found' : 'Error')),
  htmlAttrs: { 'data-theme': computed(() => themeStore.theme) },
})
</script>
