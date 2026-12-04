# 天马 H5 SDK

正式版：`1.0.0`
测试版：`1.0.1-beta.11`

这是一个私有产物仓库。本文说明如何获取访问权限、在线 / 离线安装对应平台产物；
SDK 能力、接口、流程与错误码见每个包内的 `README.md` 与 `SDK.md`。

## 1. 获取仓库访问

仓库是私有的，下载 zip 或在线安装前需要：

- 让仓库管理员把你加为 collaborator（`Read` 权限即可下载）
- Unity 在线安装还需要本机 Git 能访问私有仓库：
  - 推荐 SSH：把公钥加到 GitHub，`ssh -T git@github.com` 能看到账号名
  - 或 HTTPS：用 Git Credential Manager 保存 GitHub 凭据
- 终端能成功 `git clone` 本仓库后，Unity Package Manager 才能读取

## 2. 在线安装（推荐）

### Unity WebGL（UPM Git URL）

正式版（release，自动跟随最新 release）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/release
```

测试版（beta，自动跟随最新 beta）：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/beta
```

锁死具体版本（不自动升级）改用版本目录，如 `?path=/unity/1.0.0`（正式）或 `?path=/unity/1.0.1-beta.11`（beta）。

### npm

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

## 3. 离线安装

每个版本对应一个 `v<version>` tag，三个平台的离线包在 GitHub Releases：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases/releases
```

- 正式版（release）：`v1.0.0`
- 测试版（beta）：`v1.0.1-beta.11`

| 平台 | 资产 | 用途 |
|---|---|---|
| H5 页面 | `h5.zip` | 无构建静态页面 |
| npm | `tianmanetease-tianma-h5-sdk-release-1.0.1-beta.11.tgz` | Vite / webpack / Rollup 工程 |
| Unity WebGL | `unity.zip` | UPM 离线安装 |

### H5 页面

1. 下载并解压 `h5.zip`
2. 把 `index.iife.js` 放到页面可访问的静态目录
3. 按包内 `README.md` 引入并初始化

### npm

1. 下载 `tianmanetease-tianma-h5-sdk-release-1.0.1-beta.11.tgz`，放到任意目录
2. 在业务工程安装（把 `<tgz 所在目录>` 换成实际路径）：

   ```bash
   npm install <tgz 所在目录>/tianmanetease-tianma-h5-sdk-release-1.0.1-beta.11.tgz
   ```

3. 从包根导入：

   ```js
   import { init } from '@tianmanetease/tianma-h5-sdk-release'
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

## 4. 包内文档

每个平台包内都有：

- `README.md`：该平台的产物结构、安装、启动与特殊处理
- `SDK.md`：初始化、文件服务、商城、错误码等完整能力说明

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
