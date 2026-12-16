import type { Theme } from 'vitepress'
import DefaultTheme from 'vitepress/theme'
import EmbeddedReference from './EmbeddedReference.vue'
import MermaidDiagram from './MermaidDiagram.vue'
import './style.css'

export default {
  extends: DefaultTheme,
  enhanceApp({ app }) {
    app.component('EmbeddedReference', EmbeddedReference)
    app.component('MermaidDiagram', MermaidDiagram)
  },
} satisfies Theme
