<script setup lang="ts">
import { cn } from '@/lib/utils'

interface Props {
  variant?: 'default' | 'success' | 'danger' | 'warning'
  class?: string
}

const props = withDefaults(defineProps<Props>(), { variant: 'default' })

const variants = {
  default: 'bg-panel-hover text-muted border-border',
  success: 'bg-success/10 text-success border-success/30',
  danger: 'bg-danger/10 text-danger border-danger/30',
  warning: 'bg-warning/10 text-warning border-warning/30',
}
</script>

<template>
  <span :class="cn('inline-flex items-center border px-1.5 py-0.5 text-[10px] font-medium', variants[variant], props.class)">
    <slot />
  </span>
</template>
