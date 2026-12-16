<script setup lang="ts">
import { useData } from 'vitepress'
import { onMounted, ref, useId, watch } from 'vue'

const props = defineProps<{ code: string }>()
const { isDark } = useData()
const id = `mermaid-${useId()}`
const svg = ref('')

async function draw() {
  // 図のないページに mermaid を読み込ませない
  const [{ default: mermaid }, { default: elk }] = await Promise.all([
    import('mermaid'),
    import('@mermaid-js/layout-elk'),
  ])
  // 標準の配置は曲線が重なりやすいので、線を直角に通し、接続点も分ける ELK を使う
  mermaid.registerLayoutLoaders(elk)
  mermaid.initialize({
    startOnLoad: false,
    layout: 'elk',
    theme: isDark.value ? 'dark' : 'neutral',
  })
  svg.value = (await mermaid.render(id, decodeURIComponent(props.code))).svg
}

onMounted(draw)
watch(isDark, draw)
</script>

<template>
  <div class="mermaid-diagram" v-html="svg" />
</template>

<style scoped>
.mermaid-diagram {
  margin: 1.5rem 0;
  text-align: center;
}

/* 線がラベルの文字に透けないようにする */
.mermaid-diagram :deep(.labelBkg),
.mermaid-diagram :deep(.edgeLabel),
.mermaid-diagram :deep(.edgeLabel p) {
  background-color: var(--vp-c-bg) !important;
}
</style>
