<template>
  <div v-if="framed" class="border-line bg-surface shadow-glow w-45 flex-[0_0_180px] rounded-[30px] border p-1.5">
    <NuxtImg
      format="webp"
      :src="src"
      :alt="alt"
      width="168"
      height="364"
      fit="cover"
      :modifiers="{ position: 'top' }"
      loading="lazy"
      class="block aspect-9/19.5 w-full rounded-3xl object-cover object-top"
    />
  </div>
  <NuxtImg
    v-else
    format="webp"
    :src="src"
    :alt="alt"
    width="180"
    height="390"
    fit="cover"
    :modifiers="{ position: 'top' }"
    loading="lazy"
    class="border-line block aspect-9/19.5 w-45 flex-[0_0_180px] rounded-3xl border object-cover object-top"
  />
</template>

<script setup lang="ts">
interface Props {
  src: string
  alt?: string
  framed?: boolean
}

withDefaults(defineProps<Props>(), {
  alt: '',
  framed: false,
})
</script>
