<script setup lang="ts">
import { cn } from '@/lib/utils'

interface Props {
  class?: string
}

defineProps<Props>()
</script>

<template>
  <span
    :class="cn(
      'inline-flex items-center justify-center border border-border bg-background px-1.5 py-0.5 font-mono text-[10px] text-muted',
      $props.class,
    )"
  >
    <slot />
  </span>
</template>
