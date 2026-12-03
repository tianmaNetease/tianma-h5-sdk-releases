# 天马 H5 SDK（npm）

版本：`1.0.1-beta.10`

这个包是给 Vite / webpack / Rollup 工程使用的 ESM 产物。  
安装与包名见发行仓库根 `README.md`；能力、参数、返回结构、业务流程与错误码见 [`SDK.md`](SDK.md)。

## 引入

```js
import { init } from '@tianmanetease/tianma-h5-sdk-release'

init((result) => {
  if (result.ok) startGame()
  else reportInitFailed(result.code)
})
```

约束：

- 只开包根入口，不支持 `@tianmanetease/tianma-h5-sdk-release/xxx` 深导入
- ESM only：`require()` 不可用，请使用 `import`
- 只能在 App 内 WebView 运行；普通浏览器没有宿主桥，`init` 会失败并弹窗
- 成功与失败都会回调，必须判断 `result.ok === true` 后再启动业务
- 一个 WebView 生命周期只调用一次 `init`
- TypeScript 工程无需额外配置，`index.d.ts` 随包提供
