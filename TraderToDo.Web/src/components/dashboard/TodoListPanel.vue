<script setup lang="ts">
import { ref, computed } from 'vue'
import draggable from 'vuedraggable'
import { CheckSquare, GripVertical, Plus, Trash2 } from 'lucide-vue-next'
import { useTasksStore } from '@/stores/tasks'
import Button from '@/components/ui/Button.vue'
import Input from '@/components/ui/Input.vue'
import Kbd from '@/components/ui/Kbd.vue'
import ScrollArea from '@/components/ui/ScrollArea.vue'
import type { TaskItem } from '@/types'

const tasksStore = useTasksStore()
const newTitle = ref('')
const inputRef = ref<InstanceType<typeof Input> | null>(null)

const pendingList = computed({
  get: () => tasksStore.pending,
  set: (items: TaskItem[]) => tasksStore.reorder(items.map((t) => t.id)),
})

async function add() {
  const title = newTitle.value.trim()
  if (!title) return
  await tasksStore.addTask(title)
  newTitle.value = ''
}

function focusInput() {
  const el = inputRef.value?.$el as HTMLInputElement | undefined
  el?.focus()
}

defineExpose({ focusInput })
</script>

<template>
  <section class="panel flex flex-col min-h-0">
    <div class="panel-header">
      <div class="flex items-center gap-2">
        <CheckSquare class="h-3.5 w-3.5 text-success" />
        <span class="text-[10px] font-semibold uppercase tracking-wider">Todo List</span>
        <span class="text-[10px] text-muted font-mono">{{ tasksStore.pending.length }}</span>
      </div>
      <Kbd>N</Kbd>
    </div>

    <div class="flex gap-1 border-b border-border p-2">
      <Input
        ref="inputRef"
        v-model="newTitle"
        placeholder="New task..."
        @keyup.enter="add"
      />
      <Button variant="success" size="sm" @click="add">
        <Plus class="h-3 w-3" />
      </Button>
    </div>

    <ScrollArea class="flex-1 min-h-0">
      <draggable
        v-model="pendingList"
        item-key="id"
        handle=".drag-handle"
        :animation="150"
        ghost-class="opacity-30"
      >
        <template #item="{ element }: { element: TaskItem }">
          <div
            class="group flex items-center gap-2 border-b border-border-subtle px-2 py-1.5 hover:bg-panel-hover transition-colors"
          >
            <GripVertical class="drag-handle h-3 w-3 shrink-0 cursor-grab text-muted opacity-0 group-hover:opacity-100" />
            <button
              class="h-3.5 w-3.5 shrink-0 border border-border hover:border-success transition-colors"
              @click="tasksStore.toggleTask(element.id)"
            />
            <span class="flex-1 text-xs">{{ element.title }}</span>
            <button
              class="opacity-0 group-hover:opacity-100 text-muted hover:text-danger transition-opacity"
              @click="tasksStore.removeTask(element.id)"
            >
              <Trash2 class="h-3 w-3" />
            </button>
          </div>
        </template>
      </draggable>

      <div v-if="tasksStore.completed.length" class="border-t border-border">
        <div class="px-3 py-1.5 text-[10px] uppercase tracking-wider text-muted">Completed</div>
        <div
          v-for="task in tasksStore.completed"
          :key="task.id"
          class="flex items-center gap-2 px-2 py-1.5 text-muted line-through opacity-60"
        >
          <button
            class="h-3.5 w-3.5 shrink-0 border border-success bg-success/20"
            @click="tasksStore.toggleTask(task.id)"
          />
          <span class="text-xs">{{ task.title }}</span>
        </div>
      </div>

      <div v-if="!tasksStore.tasks.length && !tasksStore.loading" class="p-6 text-center text-xs text-muted">
        No tasks. Press <Kbd class="mx-1">N</Kbd> to add.
      </div>
    </ScrollArea>
  </section>
</template>
