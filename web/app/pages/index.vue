<template>
  <div>
    <HeroSection />
    <FeaturedProjects />
    <ThisSiteCard />
    <ReferencesSection />
    <ContactCta />
  </div>
</template>

<script setup lang="ts">
import useMeta from '~/composables/useMeta'
import { usePersonDetails, useStructuredData } from '~/composables/useStructuredData'
import useProjectsData from '~/composables/useProjectsData'
import useReferencesData from '~/composables/useReferencesData'
import HeroSection from '~/components/home/HeroSection.vue'
import FeaturedProjects from '~/components/home/FeaturedProjects.vue'
import ThisSiteCard from '~/components/home/ThisSiteCard.vue'
import ContactCta from '~/components/home/ContactCta.vue'
import ReferencesSection from '~/components/reference/ReferencesSection.vue'
import { buildPersonJsonLd } from '~/utils/structured-data-helper'

const { updateMeta } = useMeta()
const projectsData = useProjectsData()
const referencesData = useReferencesData()
const person = usePersonDetails()

if (import.meta.server) await Promise.all([projectsData, referencesData])

updateMeta({
  title: 'Home',
  description: 'Joseph Pickering, senior full-stack engineer based in London and open to senior roles. Selected work, case studies and an AI search over my projects.',
})

useStructuredData(() => buildPersonJsonLd(person.value))
</script>
