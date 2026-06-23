<script setup lang="ts">
import { cn } from '@/lib/utils'

interface Props {
  class?: string
}

defineProps<Props>()
</script>

<template>
  <div :class="cn('h-px w-full bg-border', $props.class)" />
</template>
