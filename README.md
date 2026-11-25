# 天马 H5 SDK

App 内 WebView 使用的 H5 SDK，面向 Unity WebGL 与 H5 页面接入。

## 最新版本

1.0.0

## H5 页面

1. 从 `v1.0.0` Release 下载并解压 `h5.zip`
2. 把 `index.iife.js` 放到页面可访问的静态目录
3. 按包内 `README.md` 引入并初始化

指定版本：下载对应版本 Release 里的 `h5.zip`。  
完整接入、页面模板与特殊处理见包内 `README.md`；接口、流程与错误码见 `SDK.md`。

## npm

从 Release 下载 `npm.zip`，解压得到 tgz 后本地安装：

```bash
npm install ./tianma-h5-sdk-1.0.0.tgz
```

已发布到 registry 时：

```bash
npm install <npm-name>            # 最新版本
npm install <npm-name>@<version>  # 指定版本
```

完整接入见包内 `README.md`；接口、流程与错误码见 `SDK.md`。

## Unity 包（UPM）

离线安装：

1. 从 `v1.0.0` Release 下载并解压 `unity.zip`
2. Unity `Window → Package Manager → + → Add package from disk...`
3. 选择解压目录里的 `package.json`

在线安装（Git URL，按版本目录）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/1.0.0
```

私有仓库需先配置 Git 凭据；推荐 SSH：

```text
git@github.com:tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/1.0.0
```

可叠加 release tag 固定提交（每次上传自动创建）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/1.0.0#v1.0.0
```

安装其他版本时替换 URL 里的版本目录。

完整接入、WebGL 模板与特殊处理见包内 `README.md`；接口、流程与错误码见 `SDK.md`。

## 下载

各版本的三个平台压缩包在 GitHub Releases：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases/releases/tag/v1.0.0
```

| 平台 | 资产 |
|---|---|
| H5 页面 | `h5.zip` |
| npm | `npm.zip` |
| Unity WebGL | `unity.zip` |

每个包内都带 `README.md`（平台接入）与 `SDK.md`（接口、流程与错误码）。

## 版本列表

| 版本 | 产物 |
|---|---|
| v1.0.0 | GitHub Release 资产 |

## 目录

```text
releases/<版本>/       h5.zip / npm.zip / unity.zip
unity/<版本>/          对应版本的 UPM 包（Git URL 在线安装）
docs/                  各渠道 README + SDK.md
CHANGELOG.md           版本更新记录
LICENSE                使用许可
```

同一版本压缩包也在 GitHub Releases 的 `v<version>` tag 下。
