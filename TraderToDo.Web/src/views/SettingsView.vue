<script setup lang="ts">
import AppShell from '@/components/layout/AppShell.vue'
import Kbd from '@/components/ui/Kbd.vue'
</script>

<template>
  <AppShell>
    <div class="panel m-4 max-w-md p-4">
      <h2 class="text-xs font-semibold uppercase tracking-wider mb-4">Keyboard Shortcuts</h2>
      <div class="space-y-2 text-xs">
        <div class="flex justify-between"><span>New task</span><Kbd>N</Kbd></div>
        <div class="flex justify-between"><span>Search</span><Kbd>/</Kbd></div>
        <div class="flex justify-between"><span>Toggle watchlist</span><Kbd>W</Kbd></div>
        <div class="flex justify-between"><span>Navigate</span><Kbd>1-4</Kbd></div>
      </div>
    </div>
  </AppShell>
</template>
