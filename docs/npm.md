# 天马 H5 SDK（npm）

版本：`1.0.0`

这个包是给 Vite / webpack / Rollup 工程使用的 ESM 产物。  
能力、参数、返回结构、业务流程与错误码以 [`SDK.md`](SDK.md) 为准；本文只说明产物、安装与启动方式。

## 产物

```text
npm/
├─ package.json
├─ index.js         ESM 产物
├─ index.d.ts       TypeScript 声明
├─ README.md        平台接入说明
├─ SDK.md           SDK 功能说明
├─ LICENSE
├─ tianmanetease-tianma-h5-sdk-1.0.0.tgz
└─ sample/
   ├─ main.js       有构建工程的接入示例
   └─ README.md
```

- 包名：`@tianmanetease/tianma-h5-sdk`
- 只开包根入口，不支持深导入；用不到的导出由 bundler 裁掉（`sideEffects: false`）

## 安装

包随构建产物分发，使用本地 tgz 安装：

```bash
npm install ./tianmanetease-tianma-h5-sdk-1.0.0.tgz
```

也可以直接安装目录：

```bash
npm install ./npm
```

## 使用

```js
import { init, getGameId, getUid } from '@tianmanetease/tianma-h5-sdk'

init((result) => {
  if (result.ok) startGame()
  else reportInitFailed(result.code)
})

const gameId = getGameId()
const uid = getUid()
```

要求：

- 只能在 App 内 WebView 运行；普通浏览器没有宿主桥，`init` 会失败并弹窗
- **成功与失败都会回调**：必须判断 `result.ok === true` 后再启动业务
- `init` 成功前不要加载游戏或调用业务接口
- 一个 WebView 生命周期只调用一次 `init`
- TypeScript 工程无需额外配置，`index.d.ts` 随包提供

## 特殊处理

- ESM only：`require()` 不可用，请使用 `import`
- 包只暴露 `@tianmanetease/tianma-h5-sdk` 根入口，不支持 `@tianmanetease/tianma-h5-sdk/xxx` 这类深导入
- Promise 型接口 resolve `SDKResult`，不 reject
- 充值、文件本地缓存等能力依赖宿主桥；仅能在 App 内使用
- 详细接口、文件服务、商城流程与错误码见 [`SDK.md`](SDK.md)

## 边界

- 只负责页面内的 SDK 能力；WebView 生命周期、登录状态失效处理与关闭由宿主负责
- 不引入第三方运行时，产物由同一份源码构建
- 不新增 npm 专属业务接口，能力以 `SDK.md` 为准
