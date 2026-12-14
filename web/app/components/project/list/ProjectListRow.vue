<template>
  <NuxtLink
    :to="`/projects/${project.slug}`"
    class="border-line text-text hover:text-text flex flex-wrap items-baseline gap-x-7 gap-y-2 border-b py-5.5 transition-[padding] duration-200 hover:pl-2.5"
    data-testid="project-row"
  >
    <span class="text-accent flex-[0_0_28px] font-mono text-[13px]">{{ padNumber(index + 1) }}</span>
    <span class="flex-[0_0_200px] text-[22px] font-semibold">{{ project.title }}</span>
    <span class="text-muted flex-[1_1_320px] leading-[1.55]">{{ project.shortDescription }}</span>
    <span class="text-muted flex-none font-mono text-xs">{{ getTagSummary(project) }}</span>
  </NuxtLink>
</template>

<script setup lang="ts">
import type { ProjectSummary } from '@api'
import { getTagSummary } from '~/utils/project-helper'
import { padNumber } from '~/utils/string-helper'

interface Props {
  project: ProjectSummary
  index: number
}

defineProps<Props>()
</script>
