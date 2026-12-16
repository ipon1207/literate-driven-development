import type { Preview } from '@storybook/react-vite'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import '../src/app/style.css'

export default {
  // 全部品の Docs ページを、コメントと型から自動で作る
  tags: ['autodocs'],
  decorators: [
    // API を呼ばずに表示できるよう、ストーリーが渡した内容を読み込み済みにしておく
    (Story, { parameters }) => {
      const client = new QueryClient({ defaultOptions: { queries: { staleTime: Infinity, retry: false } } })
      for (const [key, data] of Object.entries(parameters.queries ?? {})) client.setQueryData([key], data)
      return (
        <QueryClientProvider client={client}>
          <Story />
        </QueryClientProvider>
      )
    },
  ],
} satisfies Preview
