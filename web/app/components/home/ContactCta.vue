<template>
  <section class="mx-auto w-full max-w-300 px-7 pt-20 pb-24">
    <div class="border-line flex flex-col items-start gap-5.5 border-t pt-14">
      <h2 class="font-display m-0 max-w-200 text-[clamp(40px,6vw,72px)] leading-none font-normal tracking-[-0.02em]">
        Hiring a senior product engineer?
        <em class="text-accent">Let's talk.</em>
      </h2>
      <div class="flex flex-wrap gap-3">
        <a
          :href="`mailto:${EMAIL}`"
          class="bg-accent text-accent-ink hover:text-accent-ink flex items-center gap-2 rounded-full px-5.5 py-3.25 font-medium hover:opacity-90"
        >
          <Icon name="heroicons:envelope" />
          {{ EMAIL }}
        </a>
        <a
          :href="linkedInUrl"
          target="_blank"
          rel="noopener noreferrer"
          class="border-line text-text flex items-center gap-2 rounded-full border px-5.5 py-3.25 font-medium"
        >
          <Icon name="mdi:linkedin" />
          LinkedIn
        </a>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import useLinkedInUrl from '~/composables/useLinkedInUrl'
import { EMAIL } from '~/data/NavItems'

const linkedInUrl = useLinkedInUrl()
</script>
