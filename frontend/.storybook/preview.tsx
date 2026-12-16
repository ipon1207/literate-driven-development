import type { Preview } from '@storybook/react-vite'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import '../src/app/style.css'
import { installFakeApi } from './fake-api.ts'

export default {
  // 全部品の Docs ページを、コメントと型から自動で作る
  tags: ['autodocs'],
  beforeEach: ({ parameters }) => installFakeApi(parameters.api ?? {}),
  decorators: [
    // API を呼ばずに表示できるよう、ストーリーが渡した内容を読み込み済みにしておく
    (Story, { parameters }) => {
      const client = new QueryClient({ defaultOptions: { queries: { staleTime: Infinity, retry: false } } })
      for (const [key, data] of Object.entries(parameters.queries ?? {})) {
        // null は「まだ読み込めていない」ことを表す
        if (data !== null) client.setQueryData([key], data)
      }
      return (
        <QueryClientProvider client={client}>
          <Story />
        </QueryClientProvider>
      )
    },
  ],
} satisfies Preview
