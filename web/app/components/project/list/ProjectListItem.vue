<template>
  <NuxtLink
    :to="`/projects/${project.slug}`"
    class="text-text ease-lift hover:text-text flex flex-col gap-4 transition-transform duration-350 hover:-translate-y-1.5"
    data-testid="project-card"
  >
    <MockupBrowser size="sm">
      <NuxtImg
        v-if="project.cardImageUrl"
        format="webp"
        :src="getImageUrl(project.cardImageUrl)"
        :alt="project.title"
        width="358"
        height="224"
        fit="cover"
        :modifiers="{ position: 'left top' }"
        sizes="100vw md:50vw lg:358px"
        loading="lazy"
        class="block aspect-16/10 w-full object-cover object-left-top"
      />
      <div v-else class="aspect-16/10" />
    </MockupBrowser>
    <div class="flex flex-col gap-2">
      <h3 class="m-0 text-[21px] font-semibold tracking-[-0.01em]">{{ project.title }}</h3>
      <p class="text-muted m-0 text-[15px] leading-[1.55]">{{ project.shortDescription }}</p>
      <span class="text-muted font-mono text-xs">{{ getTagSummary(project) }}</span>
    </div>
  </NuxtLink>
</template>

<script setup lang="ts">
import type { ProjectSummary } from '@api'
import { useImageUrl } from '~/composables/useImageUrl'
import { getTagSummary } from '~/utils/project-helper'
import MockupBrowser from '~/components/mockup/MockupBrowser.vue'

interface Props {
  project: ProjectSummary
}

defineProps<Props>()

const { getImageUrl } = useImageUrl()
</script>
