# 天马 H5 SDK（npm）

版本：`1.0.0`

通用能力、返回契约、文件服务、商城服务与错误码见 [`SDK.md`](SDK.md)。

## 目录结构

```text
npm/
├─ package.json
├─ index.js         ESM 产物
├─ index.d.ts       TypeScript 声明
├─ README.md        平台接入说明
├─ SDK.md           SDK 功能说明
├─ LICENSE
├─ tianmanetease-tianma-h5-sdk-1.0.0.tgz
└─ sample/          有构建工程的接入示例
```

要求：

- 只开放包根入口，不支持深导入
- `index.d.ts` 由构建自动生成
- 只能在 App 内 WebView 运行

## 安装

包名：`@tianmanetease/tianma-h5-sdk`。产物仓库是私有的，暂不发布公共 npm。

本地 tgz 安装：

```bash
npm install ./tianmanetease-tianma-h5-sdk-1.0.0.tgz
```

发布到私有 registry（如 GitHub Packages）后，在业务工程配置 `.npmrc` 再在线安装：

```text
@tianmanetease:registry=https://npm.pkg.github.com
//npm.pkg.github.com/:_authToken=${NODE_AUTH_TOKEN}
```

```bash
npm install @tianmanetease/tianma-h5-sdk
npm install @tianmanetease/tianma-h5-sdk@1.0.0
```


## 使用流程

```js
import { init, getGameId, getUid, writeLocal, uploadFromLocal, getProducts, payProduct } from '@tianmanetease/tianma-h5-sdk'

await new Promise((resolve) => {
  init((result) => {
    if (!result.ok) console.error(result.code, result.message)
    resolve(result)
  })
})

const gameId = getGameId()
const uid = getUid()
await writeLocal('/A/B/save.png', blob)
const uploaded = await uploadFromLocal('/A/B/save.png')
const products = await getProducts()
const bought = await payProduct('productId', '', '')
```

- `init` 成功前不要加载业务
- Promise 型接口 resolve `SDKResult`，不 reject
- 完整接口、文件服务、商城流程和错误码见 [`SDK.md`](SDK.md)
