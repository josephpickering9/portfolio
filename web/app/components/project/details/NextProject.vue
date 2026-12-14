<template>
  <NuxtLink
    :to="`/projects/${project.slug}`"
    class="border-line text-text hover:text-accent flex flex-wrap items-baseline justify-between gap-4 border-y py-7 transition-colors duration-200"
    data-testid="next-project"
  >
    <span class="eyebrow text-muted">Next project</span>
    <span class="font-display text-4xl">{{ project.title }} →</span>
  </NuxtLink>
</template>

<script setup lang="ts">
import type { ProjectSummary } from '@api'

interface Props {
  project: ProjectSummary
}

defineProps<Props>()
</script>
