<script setup lang="ts">
import { NTag, NSpace } from 'naive-ui'
import { useRouter } from 'vue-router'
import type { Tag } from '../types'

defineProps<{
  tags: Tag[]
  counts?: Record<string, number>
}>()

const router = useRouter()

function goToTag(tagId: string) {
  router.push({ name: 'TagArticles', params: { id: tagId } })
}
</script>

<template>
  <NSpace wrap :size="[8, 12]" justify="center">
    <NTag
      v-for="tag in tags"
      :key="tag.id"
      :bordered="false"
      size="large"
      style="cursor:pointer; padding: 4px 14px; font-size: 14px;"
      @click="goToTag(tag.id)"
    >
      {{ tag.name }}
      <template v-if="counts && counts[tag.id] !== undefined">
        ({{ counts[tag.id] }})
      </template>
    </NTag>
  </NSpace>
</template>
