# 天马 H5 SDK（npm）

版本：`1.0.3-beta.6`

这个包是给 Vite / webpack / Rollup 工程使用的 ESM 产物。  
安装与包名见发行仓库根 `README.md`；SDK 详细功能参考 [`SDK.md`](SDK.md)。

## 引入与启动

```js
import { init } from '@tianmanetease/tianma-h5-sdk-release'

// 只有 App 内 WebView 才注入宿主桥；本地浏览器调试可直接跳过 init
const inTianmaApp = 'H5NativeBridge' in window

if (inTianmaApp) {
    // 成功与失败都会回调，必须判断 result.ok === true 后再启动业务
    init((result) => {
        if (result.ok) startGame()
        else reportInitFailed(result.code)
    })
} else {
    startGame()
}
```

约束：

- 只开包根 `.` 与可选播放器 `./tianma-player` 两个入口，不支持其他深导入
- ESM only：`require()` 不可用，请使用 `import`
- 只能在 App 内 WebView 运行；普通浏览器没有 `window.H5NativeBridge`，`init` 会失败（返回 `-101`）
- 成功与失败都会回调，必须判断 `result.ok === true` 后再启动业务
- 一个 WebView 生命周期只调用一次 `init`
- TypeScript 工程无需额外配置，`index.d.ts` 随包提供

## 播放器（可选）

播放器是可选的独立模块，不使用时不引入即可，SDK 不会加载任何播放器代码。使用时在引入 SDK 之外多引入一行，引入后自动生效：

```js
import '@tianmanetease/tianma-h5-sdk-release/tianma-player'
// 希望用到时才加载，也可以写：await import('@tianmanetease/tianma-h5-sdk-release/tianma-player')
```

兼容 Vite / webpack / Rollup 及存在 AMD / CommonJS 环境的工程，按上述方式直接引入即可生效。

`initPlayerResources(vids)` 需在 `init` 成功之后调用；接入流程、创建参数、事件与接口清单见 [`SDK.md`](SDK.md) 的「视频资源」与「播放器」。
