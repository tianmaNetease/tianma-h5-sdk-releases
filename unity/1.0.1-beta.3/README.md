# 天马 H5 SDK（Unity WebGL）

版本：`1.0.1-beta.3`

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
- `TianmaH5SDK.jslib`：把 C# 的 `DllImport` 转成 JS 调用，结果按 `requestId` 回传给接收器
- `TianmaH5SDK.cs`：对外 C# API，方法名与 `index.ts` 同名、首字母大写
- `TianmaH5SDKReceiver.cs`：接收 jslib 的 `OnResult` 回调，转交 C# 门面按 `requestId` 分发
- `SDK.md`：H5 接口、参数、返回对象、文件服务、商城和错误码

## 入口

Unity 侧只通过 `TianmaH5SDK` 静态门面接入；不要直接调用 `TianmaH5SDKReceiver`、jslib 内部函数或 `window.TianmaH5SDK` 的内部接口。

## 接入

安装见发行仓库根 `README.md`（离线 `unity.zip` 或 UPM Git URL）。  
安装后把 `Runtime/Plugins/WebGL/index.iife.js` 复制到 WebGL 模板目录，例如：

```text
WebGLTemplates/YourTemplate/
└─ TianmaH5SDK/
   └─ index.iife.js
```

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
    })
  }

  // init 成功后才创建 Unity；失败时 SDK 自己弹窗
  window.TianmaH5SDK.init(function (result) {
    if (result.ok) startUnity()
  })
</script>
```

页面必须有全局 `window.unityInstance`（Unity 默认 WebGL 模板会把 `createUnityInstance` 的结果赋给全局 `unityInstance`）；自定义模板若用 `const` / 模块作用域，需要自行挂到 `window` 上，否则结果无法回传。

## 工作流程

```text
C# 业务
  → TianmaH5SDK.GetProducts(onResult)
  → DllImport("__Internal") getProducts(requestId)
  → TianmaH5SDK.jslib getProducts(requestId)
  → window.TianmaH5SDK.getProducts()
  → 结果 SendMessage('TianmaH5SDKReceiver', 'OnResult', `${requestId}|payload`)
  → TianmaH5SDKReceiver.OnResult → DispatchPayload
  → 按 requestId 分发 → 业务 onResult(SDKResult)
```

约束：

- 结果通过 `window.unityInstance.SendMessage` 回传；页面必须暴露全局 `window.unityInstance`
- 每次调用都有唯一 `requestId`；同一个接口可以并发调用，结果按 `requestId` 精确回到各自的回调
- 回传载荷固定 `requestId|结果`：`requestId` 是纯数字，C# 按第一个 `|` 切分；
  普通结果是 `SDKResult` JSON，字节结果是 `ptr|length` 或 `e|code|message`
- 普通结果 C# 不做解析，原样交给业务；字节结果只按整数解析，不解析 JSON
- 没有归属的全局错误 `requestId = 0`，触发 `OnSDKBridgeError`
- `Init` 会自动创建 `TianmaH5SDKReceiver`；页面自己 `init` 时手动挂组件，否则 SendMessage 找不到接收器，结果被丢弃

## C# 启动

`TianmaH5SDK` 包含：

- `Init(Action<string> onResult)`：页面未提前初始化时调用，内部创建 `TianmaH5SDKReceiver` 并触发页面级 `init`；页面已经 `init` 时不要调用
- `Clean()`：清空所有未完成回调与下载 / 读取句柄；`Init` 会自动调用，重新初始化前也可手动调用
- `GetGameId()` / `GetUid()`：同步返回数字，未就绪或失败返回 `-1`
- `IsOnlyBuyOnce(productJson)`：同步返回 `bool`
- 其余接口：与 `index.ts` 同名、首字母大写，通过 `Action<string> onResult` 返回 `SDKResult` JSON；文件服务包含 `HasUploaded`
- 同名接口可以并发调用；需要 `await` 时业务自行用 `UniTaskCompletionSource` 包装回调，SDK 不依赖 UniTask

Native 返回值约定：

| 类型 | DllImport 签名 | 说明 |
|---|---|---|
| 同步 getter / 纯计算 | 返回 `int`，jslib 直接给结果 | `GetGameId` / `GetUid`（失败 `-1`）、`IsOnlyBuyOnce`（`0/1`） |
| 异步接口 | `void` + 最后一个参数 `uint requestId`；结果经 `SendMessage` 回传后回调 | 登录、商城、文件、充值等所有需要等待结果的接口 |

`IsAlreadyBought` 需要网络查询，因此是异步 `void` + 回调。

模板页面已经调用 `window.TianmaH5SDK.init(...)` 时，不要再调用 C# 的 `TianmaH5SDK.Init(...)`，否则会重复触发页面级 `init`。  
此时需要自行创建名字精确为 `TianmaH5SDKReceiver` 的常驻 GameObject 并挂上 `TianmaH5SDKReceiver` 组件；jslib 按这个名字回传结果，名字不一致会打 warn 并丢弃结果（字节结果会回收 WASM 堆内存）。

页面没有提前初始化时，才调用 `TianmaH5SDK.Init(...)`：它会创建 `TianmaH5SDKReceiver` 并触发页面级 `init`。

## Unity 特殊处理

### 文件路径

`ReadLocal`、`UploadFromLocal`、`DownloadToLocal` 只接受 SDK 本地存储（IndexedDB）内的相对路径：

```text
tianma/{gameId}/AssetCache
```

不是 `Application.persistentDataPath`，也不要把绝对路径传给 jslib。Unity 自己的文件请读写字节后走内存接口：

| Unity 文件来源 | 方案 |
|---|---|
| Unity 持久化目录文件上传 | `File.ReadAllBytes` → `UploadFromMemory` |
| 云端文件下载到 Unity | `DownloadToMemory` → `byte[]` → `File.WriteAllBytes` |
| SDK 本地存储读取到 Unity | `ReadLocal` → `byte[]` → `File.WriteAllBytes` |
| 已写入 SDK 本地存储的文件 | `UploadFromLocal` / `ReadLocal` |

原因：

- SDK 本地存储（IndexedDB）按浏览器 origin 隔离，Unity 的持久化目录是 Emscripten FS / IDBFS，两者不互通
- SDK 不把绝对路径暴露给 H5，避免平台差异、路径穿越和权限问题
- 内存字节接口是唯一同时适用于 Unity 与 H5 的通道，文件会整体进入内存，不支持流式传输

### 字节数组与指针

上传 / 写入：

- C# 用 `GCHandle.Pinned` 固定 `byte[]`
- 把 `IntPtr + length` 传给 jslib
- jslib 用 `HEAPU8.subarray` 构造 Blob（Blob 构造时同步复制），省掉一次全量拷贝
- C# 在 `finally` 释放 pin

下载 / 读取：

- jslib 按 `blob.size` 从 WASM 堆 `malloc`，用 `blob.stream()` 分块写入（不支持时回退 `arrayBuffer()`）
- 把 `ptr|length` 回传 C#
- C# 按整数解析后 `Marshal.Copy` 复制成 `byte[]`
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

桥或 SDK 未就绪、参数转换失败、SDK 抛异常时，jslib 把失败结果带回**该次调用的 `requestId`**：

```json
{ "ok": false, "code": -101, "message": "..." }
```

对应回调收到 `code = -101`，不会悬挂；其他在途调用继续等待各自结果。

只有当载荷无法解析、或 `requestId` 找不到挂起回调时，才会走全局事件：

```csharp
TianmaH5SDK.OnSDKBridgeError += result => { ... }
```

全局事件只记日志，不清空其他未完成回调。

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

编辑器下异步接口不会回调，调试时跳过；同步接口返回默认值（`-1` / `false`）。

## 边界

- Unity 侧只负责启动、指针封装和回调分发
- 业务语义、参数、返回结构、错误码都在 [`SDK.md`](SDK.md)
- 文件系统边界：`local` 仅是 SDK 本地存储（IndexedDB），Unity 文件通过内存字节交换
- 不新增 Unity 专属业务接口；新接口按 `index.ts` 同名映射
