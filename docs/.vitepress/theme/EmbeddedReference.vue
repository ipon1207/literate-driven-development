<script setup lang="ts">
import { withBase } from 'vitepress'

defineProps<{ title: string; src: string }>()
</script>

<template>
  <iframe class="embedded-reference" :title="title" :src="withBase(src)" />
</template>

<style scoped>
.embedded-reference {
  display: block;
  width: 100%;
  height: calc(100vh - var(--vp-nav-height));
  border: 0;
}
</style>
