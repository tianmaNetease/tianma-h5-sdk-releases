# 天马 H5 SDK

正式版：`1.0.1`
测试版：`1.0.2-beta.2`

这是一个公开产物仓库。本文说明在线 / 离线安装对应平台产物；
SDK 能力、接口、流程与错误码见每个包内的 `README.md` 与 `SDK.md`。

## 1. 在线安装（推荐）

### Unity WebGL（UPM Git URL）

正式版（release，自动跟随最新 release）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/release
```

测试版（beta，自动跟随最新 beta）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/beta
```

锁死具体版本（不自动升级）改用版本目录，如 `?path=/unity/1.0.1`（正式）或 `?path=/unity/1.0.2-beta.2`（beta）。

### npm

npm 包公开发布在 GitHub Packages。

正式版（latest）：

```bash
npm install @tianmanetease/tianma-h5-sdk-release
```

测试版（beta）：

```bash
npm install @tianmanetease/tianma-h5-sdk-release@beta
```

指定版本：

```bash
npm install @tianmanetease/tianma-h5-sdk-release@<版本号>
```

GitHub Packages 安装前需在 `~/.npmrc` 或项目 `.npmrc` 配置 GitHub token（即使包公开）：

```text
//npm.pkg.github.com/:_authToken=<你的 GitHub token>
@tianmanetease:registry=https://npm.pkg.github.com
```

## 2. 离线安装

每个版本对应一个 `v<version>` tag，三个平台的离线包在 GitHub Releases：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases/releases
```

- 正式版（release）：tag `v1.0.1`（版本号 `1.0.1`）
- 测试版（beta）：tag `v1.0.2-beta.2`（版本号 `1.0.2-beta.2`）

GitHub Release 的 tag 统一带 `v` 前缀（如 `v1.0.0`）；版本号、`unity/<version>` 目录和 npm 包版本本身不带 `v`。

| 平台        | 资产           | 用途                         |
| ----------- | -------------- | ---------------------------- |
| H5 页面     | `h5.zip`       | 无构建静态页面               |
| npm         | `tianmanetease-tianma-h5-sdk-release-1.0.2-beta.2.tgz` | Vite / webpack / Rollup 工程 |
| Unity WebGL | `unity.zip`    | UPM 离线安装                 |

npm 建议直接用上面的在线指定版本命令；tgz 仅用于完全离线环境。

### H5 页面

1. 下载并解压 `h5.zip`
2. 把 `index.iife.js` 放到页面可访问的静态目录
3. 按包内 `README.md` 引入并初始化

### npm

完全离线环境下载 `tianmanetease-tianma-h5-sdk-release-1.0.2-beta.2.tgz` 后本地安装：

```bash
npm install <tgz 所在目录>/tianmanetease-tianma-h5-sdk-release-1.0.2-beta.2.tgz
```

### Unity WebGL

1. 下载 `unity.zip`，解压得到含 `package.json` 的目录
2. 把整个目录放进工程的 `Packages/` 下，改名为 `com.netease.tianma.h5sdk`：

    ```text
    YourProject/Packages/com.netease.tianma.h5sdk/
    ├─ package.json
    ├─ Runtime/
    └─ ...
    ```

3. Unity 会自动识别为 UPM 包（embedded package），无需在 `manifest.json` 里写依赖，也不要放进 `Assets/`

其他格式说明：

- Release 里的 tgz 是给 npm 工程用的，不是 Unity 包。
- Unity 侧是 UPM 包，用上面的离线包（`unity.zip`）或在线 GitHub URL 安装。

安装后还需要把包内 `Runtime/Plugins/WebGL/index.iife.js` 复制到 WebGL 模板，并在模板页面加载 SDK；具体步骤见包内 `README.md`。

## 3. 包内文档

每个平台包内都有：

- `README.md`：该平台的产物结构、安装、启动与特殊处理
- `SDK.md`：初始化、文件服务、商城、错误码等完整能力说明

## 相关工具

### Video Transfer Tool v1.0.0

Windows 视频转码工具，自动优化视频格式与文件体积，提升客户端播放流畅度。

下载：[video-transfer-tool-v1.0.0](https://github.com/tianmaNetease/tianma-h5-sdk-releases/releases/tag/video-transfer-tool-v1.0.0)

## 目录

```text
docs/                  平台接入说明与 SDK.md
unity/beta/            最新 beta 版 UPM 包（在线安装自动升级）
unity/release/         最新 release 版 UPM 包（在线安装自动升级）
unity/<版本>/          按版本存档的 UPM 包（锁死版本用）
CHANGELOG.md           版本更新记录
LICENSE                使用许可
```

离线 zip 只作为 GitHub Release 资产上传，不进入仓库目录。
