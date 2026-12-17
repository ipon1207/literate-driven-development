<script setup lang="ts">
import { useData } from 'vitepress'
import { nextTick, onMounted, ref, useId, watch } from 'vue'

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

// 図の分だけ下がった見出しへ、読者がまだ動かしていなければ戻す
async function drawKeepingPlace() {
  const heading = document.getElementById(decodeURIComponent(location.hash.slice(1)))
  let moved = false
  const stop = new AbortController()
  for (const event of ['wheel', 'touchmove', 'keydown', 'mousedown']) {
    addEventListener(event, () => (moved = true), { signal: stop.signal, passive: true })
  }
  await draw()
  await nextTick()
  stop.abort()
  if (heading && !moved) heading.scrollIntoView()
}

onMounted(drawKeepingPlace)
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

/* 本文用の行間が効くと、Mermaid が測った箱に文字が収まらない */
.mermaid-diagram :deep(p) {
  line-height: inherit;
}

/* 線がラベルの文字に透けないようにする */
.mermaid-diagram :deep(.labelBkg),
.mermaid-diagram :deep(.edgeLabel),
.mermaid-diagram :deep(.edgeLabel p) {
  background-color: var(--vp-c-bg) !important;
}
</style>
