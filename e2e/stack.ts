/**
 * 通しテスト用に、DB、API、画面を一式起動する。
 *
 * DB は毎回使い捨てにし、ポートも開発用と分ける。開発中のデータを壊さず、開発用のサーバーと同時に動かせる。
 */
import { type ChildProcess, execFileSync, spawn } from 'node:child_process'
import { join } from 'node:path'
import { PostgreSqlContainer } from '@testcontainers/postgresql'

const root = join(import.meta.dirname, '..')
const api = 'backend/src/Lending.Api'
const apiUrl = 'http://localhost:5081'

const db = await new PostgreSqlContainer('postgres:18').start()
const env = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: 'Development',
  ASPNETCORE_URLS: apiUrl,
  ConnectionStrings__Lending: `Host=${db.getHost()};Port=${db.getPort()};Database=${db.getDatabase()};Username=${db.getUsername()};Password=${db.getPassword()}`,
  API_URL: apiUrl,
}
const infrastructure = 'backend/src/Lending.Infrastructure'
execFileSync('dotnet', ['tool', 'restore'], { cwd: root, stdio: 'inherit' })
execFileSync('dotnet', ['build', api], { cwd: root, stdio: 'inherit' })
execFileSync('dotnet', ['ef', 'database', 'update', '-p', infrastructure, '-s', infrastructure], {
  cwd: root,
  env,
  stdio: 'inherit',
})

const servers: ChildProcess[] = [
  spawn('dotnet', ['bin/Debug/net10.0/Lending.Api.dll'], { cwd: join(root, api), env, stdio: 'inherit' }),
  spawn('node', [join(root, 'node_modules/vite/bin/vite.js'), '--port', '5174', '--strictPort'], {
    cwd: join(root, 'frontend'),
    env,
    stdio: 'inherit',
  }),
]

async function stop() {
  for (const server of servers) server.kill()
  await db.stop()
  process.exit()
}
process.on('SIGTERM', stop)
process.on('SIGINT', stop)
// 片方だけが動き続けて、原因の分からない失敗になるのを防ぐ
for (const server of servers) server.on('exit', stop)
