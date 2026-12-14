<template>
  <section class="mx-auto w-full max-w-300 px-7 py-10">
    <div class="border-line mb-9 flex flex-wrap items-baseline justify-between gap-4 border-t pt-7">
      <h2 class="font-display m-0 text-[44px] font-normal tracking-[-0.01em]">Selected work</h2>
      <NuxtLink to="/projects" class="text-muted text-sm">All projects →</NuxtLink>
    </div>

    <LoadError v-if="projectStore.projectsError && !projectStore.projectsLoading" @retry="projectStore.getProjects()" />

    <div
      v-else
      class="grid grid-cols-[repeat(auto-fit,minmax(min(100%,460px),1fr))] gap-7"
      data-testid="featured-projects"
    >
      <template v-if="projectStore.projectsPending">
        <Skeleton v-for="n in FEATURED_SLUGS.length" :key="n" :type="LoadingType.CARD" />
      </template>
      <template v-else>
        <NuxtLink
          v-for="(project, index) in featured"
          :key="project.id"
          :to="`/projects/${project.slug}`"
          class="text-text ease-lift hover:text-text flex flex-col gap-5 transition-transform duration-350 hover:-translate-y-1.5"
          data-testid="project-card"
        >
          <MockupBrowser>
            <NuxtImg
              v-if="project.cardImageUrl"
              format="webp"
              :src="getImageUrl(project.cardImageUrl)"
              :alt="project.title"
              width="556"
              height="348"
              fit="cover"
              :modifiers="{ position: isLeftAligned(project) ? 'left top' : 'top' }"
              sizes="100vw lg:556px"
              loading="lazy"
              class="block aspect-16/10 w-full object-cover"
              :class="isLeftAligned(project) ? 'object-left-top' : 'object-top'"
            />
            <div v-else class="aspect-16/10" />
          </MockupBrowser>
          <div class="flex gap-4.5">
            <span class="text-accent pt-1.5 font-mono text-[13px]">{{ padNumber(index + 1) }}</span>
            <div class="flex flex-col gap-2">
              <h3 class="m-0 text-2xl font-semibold tracking-[-0.01em]">{{ project.title }}</h3>
              <p
                v-if="FEATURED_ROLE_LINES[project.slug]"
                class="text-accent m-0 text-sm font-medium"
                data-testid="project-role-line"
              >
                {{ FEATURED_ROLE_LINES[project.slug] }}
              </p>
              <p class="text-muted m-0 leading-[1.55]">{{ project.shortDescription }}</p>
              <span class="text-muted font-mono text-xs">{{ getTagSummary(project) }}</span>
            </div>
          </div>
        </NuxtLink>
      </template>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { ProjectSummary } from '@api'
import { useProjectStore } from '~/store/ProjectStore'
import { LoadingType } from '~/types/LoadingType'
import { useImageUrl } from '~/composables/useImageUrl'
import { FEATURED_ROLE_LINES } from '~/data/FeaturedWork'
import { getTagSummary, pickBySlug } from '~/utils/project-helper'
import { padNumber } from '~/utils/string-helper'
import MockupBrowser from '~/components/mockup/MockupBrowser.vue'
import Skeleton from '~/components/feedback/loading/Skeleton.vue'
import LoadError from '~/components/feedback/LoadError.vue'

const FEATURED_SLUGS = ['pulse', 'ai-chatbot', 'data-extractor', 'document-creator']
const LEFT_ALIGNED_SLUGS = ['pulse']

const projectStore = useProjectStore()
const { getImageUrl } = useImageUrl()

const featured = computed(() => pickBySlug(projectStore.projects, FEATURED_SLUGS))

function isLeftAligned(project: ProjectSummary): boolean {
  return LEFT_ALIGNED_SLUGS.includes(project.slug)
}
</script>
