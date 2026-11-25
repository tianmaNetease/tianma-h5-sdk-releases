# 天马 H5 SDK（Unity WebGL）

版本：`1.0.0`

这个包是 H5 SDK 的 Unity WebGL 适配层。  
能力、参数、返回结构和业务流程以 [`SDK.md`](SDK.md) 为准；本文只说明 Unity 侧产物、启动方式和桥接的特殊处理。

## 产物

这是一个标准 Unity UPM 包：

```text
unity/
├─ package.json
├─ README.md
├─ SDK.md
├─ LICENSE
└─ Runtime/
   ├─ TianmaH5SDK.asmdef
   ├─ TianmaH5SDK.cs               C# 门面
   ├─ TianmaH5SDKReceiver.cs       JS → C# 回调入口
   └─ Plugins/WebGL/
      ├─ TianmaH5SDK.jslib         C# ↔ H5 桥
      └─ index.iife.js             H5 SDK 本体
```

- `package.json`：UPM 包名、版本、Unity 最低版本
- `index.iife.js`：H5 SDK，加载后挂 `window.TianmaH5SDK`
- `TianmaH5SDK.jslib`：把 C# 的 `DllImport` 转成 JS 调用，并把结果通过 `SendMessage` 回传
- `TianmaH5SDK.cs`：对外 C# API，方法名与 `index.ts` 同名、首字母大写
- `TianmaH5SDKReceiver.cs`：接收 jslib 结果，按方法名分发回业务回调
- `SDK.md`：H5 接口、参数、返回对象、文件服务、商城和错误码

## 接入

### 方式一：UPM 离线包

1. 解压 `unity.zip` 到任意目录
2. Unity 打开 `Window → Package Manager`
3. 点 `+` → `Add package from disk...`
4. 选择解压目录里的 `package.json`
5. 把 `Runtime/Plugins/WebGL/index.iife.js` 复制到 WebGL 模板目录，例如：

   ```text
   WebGLTemplates/YourTemplate/
   └─ TianmaH5SDK/
      └─ index.iife.js
   ```

### 方式二：UPM 在线安装（Git URL）

产物仓库按版本存档 UPM 包（`unity/<version>/`），Unity `Window → Package Manager →
+ → Add package from git URL...` 填入：

```text
https://github.com/tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/1.0.0
```

安装其他版本时把 URL 里的版本号换成对应目录名。

私有仓库需要先配置 Git 凭据，推荐 SSH（本机已把 key 加到 GitHub）：

```text
git@github.com:tianmaNetease/tianma-h5-sdk-releases.git?path=/unity/1.0.0
```

使用 HTTPS 时由 Git Credential Manager 提供凭据；UPM 不会弹登录框。
安装后同样要把 `Runtime/Plugins/WebGL/index.iife.js` 复制到 WebGL 模板。

### 模板页面

在模板页面里先加载 SDK，再创建 Unity：

```html
<script src="TianmaH5SDK/index.iife.js"></script>
<script src="Build/YourProject.loader.js"></script>
<script>
  var canvas = document.querySelector('#unity-canvas')
  var config = {
    dataUrl: 'Build/YourProject.data',
    frameworkUrl: 'Build/YourProject.framework.js',
    codeUrl: 'Build/YourProject.wasm',
    streamingAssetsUrl: 'StreamingAssets',
  }

  function startUnity() {
    createUnityInstance(canvas, config, function (progress) {
      // 自己的加载进度处理
    }).then(function (instance) {
      // 必须保存实例；jslib 通过它回传 C# 回调
      window.unityInstance = instance
    })
  }

  // init 成功后才创建 Unity；失败时 SDK 自己弹窗
  window.TianmaH5SDK.init(function (result) {
    if (result.ok) startUnity()
  })
</script>
```

`createUnityInstance` 成功后必须执行：

```js
window.unityInstance = instance
```

jslib 回传结果时会执行：

```js
window.unityInstance.SendMessage('TianmaH5SDKReceiver', 'OnXxx', json)
```

没有 `window.unityInstance`，C# 收不到回调。

## 工作流程

```text
C# 业务
  → TianmaH5SDK.GetProducts(onResult)
  → DllImport("__Internal") getProducts
  → TianmaH5SDK.jslib getProducts()
  → window.TianmaH5SDK.getProducts()
  → 结果 Send2Unity("OnGetProducts", json)
  → window.unityInstance.SendMessage(
       "TianmaH5SDKReceiver",
       "OnGetProducts",
       json
     )
  → TianmaH5SDKReceiver.OnGetProducts
  → TianmaH5SDK.Dispatch("getProducts", json)
  → 业务 onResult(SDKResult)
```

约束：

- 异步接口同一方法只有一个回调槽
- 不要并发调用同一个接口
- `SDKResult` 是 JSON 字符串，业务自行反序列化

## C# 启动

`TianmaH5SDK` 包含：

- `Init(Action<string> onResult)`：由业务手动调用，内部创建 `TianmaH5SDKReceiver` 并触发 SDK 启动校验
- `GetGameId()` / `GetUid()`：同步返回数字，未就绪或失败返回 `-1`
- `IsOnlyBuyOnce(productJson)`：同步返回 `bool`
- 其余接口：与 `index.ts` 同名、首字母大写，通过 `Action<string> onResult` 返回 `SDKResult` JSON

页面已经完成 `init` 时，C# 仍需要调用一次 `TianmaH5SDK.Init(...)` 来创建 Receiver，或者由业务自行保证 `TianmaH5SDKReceiver` 已存在。  
不需要重新登录时，不要重复调用页面级 `init`。

## Unity 特殊处理

### 文件路径

`ReadLocal`、`UploadFromLocal`、`DownloadToLocal` 只接受 SDK OPFS 沙箱内的相对路径：

```text
tianma/{gameId}/AssetCache
```

不是 `Application.persistentDataPath`。Unity 自己的文件请读写字节后走内存接口：

| Unity 文件来源 | 方案 |
|---|---|
| Unity 持久化目录文件上传 | `File.ReadAllBytes` → `UploadFromMemory` |
| 下载后写入 Unity 文件 | `DownloadToMemory` / `ReadLocal` → `byte[]` → `File.WriteAllBytes` |
| 已写入 SDK OPFS 的文件 | `UploadFromLocal` / `ReadLocal` |

原因：

- SDK OPFS 按浏览器 origin 隔离，Unity 的持久化目录是 Emscripten FS / IDBFS，两者不互通
- SDK 不把绝对路径暴露给 H5，避免平台差异、路径穿越和权限问题
- 内存字节接口是唯一同时适用于 Unity 与 H5 的通道，文件会整体进入内存，不支持流式传输

`ReadLocal`、`UploadFromLocal`、`DownloadToLocal` 只能传 SDK 沙箱内的相对路径；  
`Application.persistentDataPath` 或其他绝对路径必须先由 C# 读成 `byte[]`，再走 `UploadFromMemory` / `DownloadToMemory`，不要把路径直接传给 jslib。

### 字节数组与指针

上传 / 写入：

- C# 用 `GCHandle.Pinned` 固定 `byte[]`
- 把 `IntPtr + length` 传给 jslib
- jslib 用 `HEAPU8.slice` 复制字节
- C# 在 `finally` 释放 pin

下载 / 读取：

- jslib 从 WASM 堆 `malloc`
- 把 `{ ptr, length }` 回传 C#
- C# `Marshal.Copy` 复制成 `byte[]`
- C# 在 `finally` 调用 `freeDownloadBuffer(ptr)`

特殊接口：

```csharp
TianmaH5SDK.UploadFromMemory(
    byte[] content,
    string relativePath,
    Action<string> onResult
)

TianmaH5SDK.DownloadToMemory(
    string relativePath,
    TianmaH5SDK.DownloadMemoryHandler onResult
)

TianmaH5SDK.ReadLocal(
    string relativePath,
    TianmaH5SDK.DownloadMemoryHandler onResult
)

// DownloadMemoryHandler(byte[] data, int code, string message)
// 成功 code = 0；失败 data = null
```

- 空文件使用 `ptr = 0` / `length = 0`
- 不读取地址 0
- 所有指针只在复制完成后释放一次
- 不使用 base64

### 异常处理

桥或 SDK 未就绪、参数转换失败、SDK 抛异常时，jslib 统一回传：

```csharp
TianmaH5SDK.OnSDKBridgeError += result => { ... }
```

```json
{ "ok": false, "code": -101, "message": "..." }
```

触发时会清空未完成的回调槽，避免旧回调阻塞后续调用。

本地 C# 侧也会捕获：

- `GCHandle` pin 失败
- native 调用异常
- `Marshal.Copy` 异常

失败通过对应回调返回，指针在 `finally` 释放，不抛到 Unity。

### 编辑器

这些接口只支持：

```text
UNITY_WEBGL && !UNITY_EDITOR
```

编辑器里不要依赖 native 接口：非 WebGL / 编辑器下所有 Native 方法都是空实现，
只保证编译通过，不会触发 C# 回调。  
`DllImport` 已经用条件编译包裹，非 WebGL 分支提供同签名空实现。

## 边界

- Unity 侧只负责启动、指针封装和回调分发
- 业务语义、参数、返回结构、错误码都在 [`SDK.md`](SDK.md)
- 文件系统边界：`local` 仅是 SDK OPFS，Unity 文件通过内存字节交换
- 不新增 Unity 专属业务接口；新接口按 `index.ts` 同名映射
