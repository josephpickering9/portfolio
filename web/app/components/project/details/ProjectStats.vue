<template>
  <dl
    v-if="sortedStats.length"
    class="border-line m-0 flex flex-wrap gap-x-10 gap-y-6 border-t pt-6"
    data-testid="project-stats"
  >
    <div v-for="stat in sortedStats" :key="stat.id" class="flex flex-col gap-1" data-testid="project-stat">
      <dt class="eyebrow text-muted order-2">{{ stat.label }}</dt>
      <dd class="font-display text-text order-1 m-0 text-[44px] leading-none">{{ stat.value }}</dd>
    </div>
  </dl>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { sortBy } from 'lodash-es'
import type { ProjectStat } from '@api'

interface Props {
  stats: ProjectStat[]
}

const props = defineProps<Props>()

const sortedStats = computed(() => sortBy(props.stats, (stat) => stat.order ?? 0))
</script>
