<template>
  <section class="relative mx-auto w-full max-w-300 px-7 pt-24 pb-18">
    <div
      class="pointer-events-none absolute -top-20 right-0 left-[40%] h-130 bg-[radial-gradient(closest-side,var(--glow),transparent)] blur-[20px]"
      aria-hidden="true"
    />
    <div class="relative flex max-w-285 flex-col gap-7">
      <div class="flex items-center gap-3.5">
        <NuxtImg
          src="/profile.png"
          :alt="SITE_NAME"
          format="webp"
          width="104"
          height="104"
          loading="eager"
          class="border-line size-13 rounded-full border object-cover"
        />
        <span class="text-muted font-mono text-[13px] tracking-[0.06em] uppercase" data-testid="hero-role">
          Senior Full-Stack Engineer · London · Open to work
        </span>
      </div>

      <h1 class="font-display m-0 text-[clamp(56px,10vw,136px)] leading-[0.9] font-normal tracking-tight">
        Joseph
        <span class="text-accent">Pickering</span>
      </h1>

      <p class="text-muted m-0 max-w-155 text-[19px] leading-[1.6]">
        {{ yearsExperience }} years working across the stack, from
        <span class="text-text">Vue, React &amp; TypeScript</span>
        to
        <span class="text-text">.NET, C# &amp; Kotlin</span>
        .
      </p>

      <HeroAiPrompt />

      <div class="text-muted flex flex-wrap gap-5.5 text-sm">
        <a
          v-for="link in contactLinks"
          :key="link.label"
          :href="link.href"
          :target="link.external ? '_blank' : undefined"
          :rel="link.external ? 'noopener noreferrer' : undefined"
          class="flex items-center gap-1.75"
        >
          <Icon :name="link.icon" />
          {{ link.label }}
        </a>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { useContactLinks } from '~/composables/useContactLinks'
import { CAREER_START } from '~/data/NavItems'
import { wholeYearsSince } from '~/utils/date-helper'
import { SITE_NAME } from '~/utils/meta-helper'
import HeroAiPrompt from '~/components/home/HeroAiPrompt.vue'

const contactLinks = useContactLinks()

const yearsExperience = wholeYearsSince(CAREER_START)
</script>
