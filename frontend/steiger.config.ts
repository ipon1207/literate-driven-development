import fsd from '@feature-sliced/steiger-plugin'
import { defineConfig } from 'steiger'

export default defineConfig([
  ...fsd.configs.recommended,
  // 生成物と、部品の見本は層のルールの対象にしない
  { ignores: ['**/*.gen.ts', '**/*.stories.tsx'] },
  // equipment は単複同形なので、単数形に揃えていても揃っていないと判定される
  { files: ['./src/entities/**'], rules: { 'fsd/inconsistent-naming': 'off' } },
  // 1か所からしか使われない操作でも、1操作＝1スライスを保つ。API 側のスライスと対応させるため
  { files: ['./src/{entities,features,widgets}/**'], rules: { 'fsd/insignificant-slice': 'off' } },
])
