# 天马 H5 SDK

App 内 WebView 使用的 H5 SDK，面向 Unity WebGL 与 H5 页面接入。

## 最新版本

1.0.0

## 接入方式

下载对应平台的 zip 或 tgz，放到自己的工程 / 静态资源目录使用。

### H5 页面

1. 解压 `h5.zip`
2. 把 `index.iife.js` 放到页面可访问的静态目录
3. 页面加载后调用：

```html
<script src="./index.iife.js"></script>
<script>
  window.TianmaH5SDK.init(function (result) {
    if (result.ok) startGame()
  })
</script>
```

### npm

1. 解压 `npm.zip`，得到 `tianma-h5-sdk-1.0.0.tgz`
2. 在业务工程里本地安装：

```bash
npm install ./tianma-h5-sdk-1.0.0.tgz
```

3. 从包根入口导入：

```js
import { init, getProducts, payProduct } from 'tianma-h5-sdk'
```


## npm 版本控制

- npm 包的版本取 `package.json` 的 `version`，使用标准三段 semver，例如 `1.0.0`、`1.0.1`
- 构建产物目录 / zip 版本使用手动维护的 semver，例如 `1.0.0`；npm 版本单独维护
- 只有 semver 变化才发布新 npm 版本
- 预发布可用 `1.1.0-beta.1`，正式版去掉预发布标记

构建时让 npm 版本和发布版本解耦：

```bash
TIANMA_VERSION=1.0.0 TIANMA_NPM_VERSION=1.0.0 npm run build:publish -- <产物目录>
```

- `TIANMA_VERSION` 用于产物目录 / zip 命名
- `TIANMA_NPM_VERSION` 用于 npm `package.json` 和 tgz 文件名，必须是三段 semver
- 不传 `TIANMA_NPM_VERSION` 时使用根 `package.json` 的基版本

发布前确认：

- `name` 已确定；公共 registry 使用未占用名称或 `@scope/tianma-h5-sdk`
- 已配置 registry 和登录：

```bash
npm login --registry <registry>
```

发布：

```bash
npm publish build/sdk/<version>/npm --registry <registry> --access public
```

安装：

```bash
npm install <npm-name>
```

## Unity 包（UPM）

`unity.zip` 本身就是标准 UPM 包目录：

```text
unity/
├─ package.json
├─ README.md
├─ SDK.md
├─ LICENSE
└─ Runtime/
   ├─ TianmaH5SDK.asmdef
   ├─ TianmaH5SDK.cs
   ├─ TianmaH5SDKReceiver.cs
   └─ Plugins/WebGL/
      ├─ TianmaH5SDK.jslib
      └─ index.iife.js
```

离线安装：

1. 解压 `unity.zip`
2. Unity `Window → Package Manager → + → Add package from disk...`
3. 选择解压目录里的 `package.json`

在线安装（UPM Git URL）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity
```

私有仓库需先配置 Git 凭据；推荐 SSH：

```text
git@github.com:tianmaNetease/tianma-h5-sdk-releases.git?path=/unity
```

需要固定版本时在 URL 后加提交 SHA：`?path=/unity#<commit-sha>`。

安装后把包内 `Runtime/Plugins/WebGL/index.iife.js` 复制到 WebGL 模板，并在页面创建 Unity 前加载 SDK：

```html
<script src="TianmaH5SDK/index.iife.js"></script>
<script>
  window.TianmaH5SDK.init(function (result) {
    if (result.ok) startUnity()
  })
</script>
```

`createUnityInstance` 成功后要保存 `window.unityInstance = instance`，jslib 通过它回传 C# 回调。  
UPM 不会自动安装 `index.iife.js` 到模板，也不会自动修改模板页面。

## 下载

| 平台 | 产物 | 包内文档 |
|---|---|---|
| H5 页面 | `releases/1.0.0/h5.zip` | `README.md` 平台接入 / `SDK.md` 功能接入 |
| npm | `releases/1.0.0/npm.zip` | `README.md` 平台接入 / `SDK.md` 功能接入 |
| Unity WebGL | `releases/1.0.0/unity.zip` | `README.md` 平台接入 / `SDK.md` 功能接入 |

每个平台包内都有两份文档：

- `README.md`：该平台的打包、引入、目录要求
- `SDK.md`：SDK 初始化、文件服务、商城服务、Block、错误码

## 版本列表

| 版本 | 内容 | 产物 |
|---|---|---|
| 1.0.0 | 初始发布 | `releases/1.0.0/` |

## 目录

```text
releases/<版本>/       h5.zip / npm.zip / unity.zip
docs/                  各渠道 README + SDK.md（与 zip 内同源）
unity/                 最新 UPM 包（Git URL 在线安装用）
CHANGELOG.md           版本更新记录
LICENSE                使用许可
```
