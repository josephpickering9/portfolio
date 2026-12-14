<template>
  <button
    type="button"
    class="rounded-field border-line text-muted hover:border-danger hover:text-danger flex size-11 shrink-0 items-center justify-center border text-lg"
    :aria-label="label"
    @click="emit('click')"
  >
    <Icon name="heroicons:trash" />
  </button>
</template>

<script setup lang="ts">
interface Props {
  label: string
}

defineProps<Props>()

const emit = defineEmits<{ (e: 'click'): void }>()
</script>
