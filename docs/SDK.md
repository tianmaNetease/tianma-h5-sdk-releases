# 天马 H5 SDK 功能接入说明

版本：`1.0.0`

本文件按 `src/scripts/index.ts` 的对外导出顺序组织，描述所有接入方式共用的能力。  
各平台的文件位置、引入方式和启动流程见包内 `README.md` 或产物仓库 `docs/<platform>.md`。

## 运行环境

- 只能在 App 内 WebView 运行
- 宿主必须注入 `window.H5NativeBridge`
- 页面加载业务前必须先调用 `init(onResult)`

## 对外契约

所有对外结果统一为：

```ts
type SDKResult<T> =
    | { ok: true; data: T }
    | { ok: false; code: number; message: string }
```

- 回调型接口只有单个 `onResult`
- Promise 型接口 resolve 结果对象，不 reject
- `code` 为数字：负数本地错误，正数服务端业务码原样透传

## 初始化

| API | 说明 |
|---|---|
| `init(onResult)` | 启动校验，只回调一次，必须传回调 |
| `getGameId()` | 同步返回 `SDKResult<number>`（作品 id） |
| `getUid()` | 同步返回 `SDKResult<number>`（用户 uid） |

`init` 成功前不要加载游戏或调用业务接口。  
**成功与失败都会回调**：必须判断 `result.ok === true` 后再启动业务，禁止把回调直接接到 `startGame` 之类的启动函数。  
`init` 失败时先弹窗再回调，用户确认后由宿主关闭 webview；回调只用于埋点。

## 游玩阶段

| API | 说明 |
|---|---|
| `PLAYER_PROCEDURE_MAX` | 玩家阶段 id 上限 `999` |
| `recordPlay(procedureId, procedureName, onResult)` | 上报游玩阶段，必须传回调 |

- `procedureId` 只允许 `0~999`；`1000+` 预留给 Native
- `procedureName` 不能为空或纯空白

## 商城

商城有两套互相独立的接入方式：

1. **自己接入**：用查询和动作接口，自己画 UI、自己控制兑换 / 轮询 / 下单。
2. **一键购买**：直接调 `payProduct(productId, name, image)`，SDK 负责购买页、余额、限购、兑换、轮询、下单和充值。

### 商品与币种前提

- 作品币是**作品内货币**，服务端购买只扣作品币
- 金马尼是 **App 侧货币**，不能直接购买商品
- 金马尼与作品币 **1:1**，由玩家手动兑换成作品币；兑换不可逆
- 已兑换的作品币不可转换回金马尼
- `getBalance()` 返回：

```ts
{
    coin: number    // 作品币
    tianma: number  // 金马尼
}
```

- 商品分两类：
  - **一次性商品**：`payType === 1`，固定数量 `1`，购买过不能再买
  - **无限次数商品**：允许重复购买，数量 `1~99`
- 商品有两种 id：

| 场景 | 使用哪个 id |
|---|---|
| 查找商品 / 展示 / `payProduct` | `product.productId` |
| `isAlreadyBought` / `getPurchaseCounts` | `product.productId` |
| `buyGoods(goodsId, count)` | `product.id` |
| 从 `childrenList` 找子商品 | `child.id` 匹配子商品的 `product.id` |
| `exchangeCoin(coinId, count)` | 档位 `coin.id` |

> **复合礼包规则（重点）**
>
> - 复合礼包整体只能购买一次；购买前只需校验复合礼包自身已购，子商品已购不拦截。
> - 复合礼包购买成功时，返回结果与购买次数查询都会同时包含复合礼包和子商品。
> - **如果复合礼包里包含已经购买过的一次性限购子商品，服务端不会再次下发该子商品的购买记录**；
>   因此本次购买返回和 `getPurchaseCounts()` 都不会包含该子商品记录，但复合礼包自身记录仍会返回。
- `getExchangeCoins()` 是兑换档位查询接口；`exchangeCoin()` 才是执行兑换

### 数据结构

#### MallProduct

`getProducts()` 返回的数组元素。

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | `number` | 商品数字主键，`buyGoods` 用 |
| `productId` | `string` | 商品业务编号 |
| `name` | `string` | 商品名 |
| `type` | `number` | 商品类型；业务固定 `4`，SDK 不消费，缺失时为 `0` |
| `payType` | `number` | `1` 一次性，`2` 可重复购买 |
| `price` | `number` | 单价 |
| `childrenList` | `MallProductChild[]` | 子商品，未配置时为 `[]` |

#### MallProductChild

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | `number` | 子商品数字 id，对应子商品的 `MallProduct.id` |
| `total` | `number` | 数量 |

#### ExchangeCoinConfig

`getExchangeCoins()` 返回的兑换档位。

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | `number` | 档位 id，`exchangeCoin` 用 |
| `name` | `string` | 档位名 |
| `price` | `number` | 价格，单位金马尼 |
| `coin` | `number` | 每档兑换的作品币数量 |
| `canBuyMultiple` | `number` | `1` 可按数量兑换，`0` 固定档 |
| `coinAlias` | `string` | 作品币别名 |
| `gameId` | `number` | 作品 id |

#### MallExchangeResult

`exchangeCoin()` 成功时 `data`。

| 字段 | 类型 | 说明 |
|---|---|---|
| `payOrderId` | `number` | 待轮询的支付订单 id |

#### MallPayOrderStatus

`getPayOrderStatus()` 成功时 `data`。

| 字段 | 类型 | 说明 |
|---|---|---|
| `status` | `number` | `1` 支付成功 |

#### MallPurchaseCounts

以下接口成功时 `data` 为 `MallPurchaseCounts`：

```ts
getPurchaseCounts(): Promise<SDKResult<MallPurchaseCounts>>
buyGoods(goodsId: number, count: number): Promise<SDKResult<MallPurchaseCounts>>
payProduct(
    productId: string,
    name: string,
    image: string,
): Promise<SDKResult<MallPurchaseCounts>>
```

```ts
Record<string, number> // productId → 购买次数
```

- `payProduct` / `buyGoods`：复合礼包会同时返回复合礼包与命中子商品的次数
- `getPurchaseCounts()`：服务端会同时下发复合礼包与子商品验证码，两者都会返回

### 方式一：自己接入

#### 1. 查询商品

```js
const products = await getProducts()
const product = products.data.find((item) => item.productId === productId)
```

- `getProducts()` 返回 `MallProduct[]`
- `product.price` / `payType` / `childrenList` 按接口返回使用
- 商品 id 与数量规则见「商品与币种前提」

#### 2. 查询余额与档位

```js
const balance = await getBalance()
const coins = await getExchangeCoins()
```

- `getBalance()` 返回 `{ coin, tianma }`
- `getExchangeCoins()` 返回兑换档位；取第一个 `canBuyMultiple === 1` 的档位
- 兑换用档位的 `coin.id` 调 `exchangeCoin`

#### 3. 判断已购与限购

```js
const once = isOnlyBuyOnce(product)
const bought = await isAlreadyBought(product.productId)
const counts = await getPurchaseCounts()

if (once.ok && once.data) {
  // 一次性商品
}
```

- `isOnlyBuyOnce(product)`：`payType === 1` 为一次性商品，入参是商品对象
- `isAlreadyBought(productId)`：内部拉已购验证码并比对
- `getPurchaseCounts()`：返回 `{ [productId]: 购买次数 }`；复合礼包与子商品都会返回
- 一次性商品已购时不要再次购买

复合礼包整体只能购买一次，只需校验复合礼包自身：

```js
const bundleBought = await isAlreadyBought(product.productId)
if (bundleBought.ok && bundleBought.data) {
    // 复合礼包已购，整单不可购买
    return
}
```

- 复合礼包整体只允许购买一次
- **子商品是否已购不拦截本次购买**；复合礼包未买过就可以买
- **复合礼包里包含已购买过的一次性限购子商品时，服务端不会再次下发该子商品的购买记录**；购买返回和 `getPurchaseCounts()` 都不会包含该子商品，但购买仍然成功
- 购买结果与 `getPurchaseCounts()` 都同时包含复合礼包和命中的子商品次数

#### 4. 判断是否需要兑换或充值

- 作品币足够：直接购买
- 作品币不足：由业务决定兑换数量并手动兑换
- 金马尼不足：由业务决定充值金额，先购买金马尼

金额计算属于业务侧 UI 逻辑，SDK 不参与。

#### 5. 作品币不足

作品币不足时，先让玩家选择是否用金马尼兑换作品币。

**金马尼足够**：

```js
const exchangeCount = 10 // 业务按商品价格和余额自行决定
const exchange = await exchangeCoin(coinConfig.id, exchangeCount)
if (!exchange.ok) return

let paid = false
for (let i = 0; i < 5; i += 1) {
    const status = await getPayOrderStatus(exchange.data.payOrderId)
    if (status.ok && status.data.status === 1) {
        paid = true
        break
    }
    await delay(10000) // 业务自己的等待实现
}
if (!paid) return
```

- `exchangeCoin(coinId, count)`：金马尼兑换作品币，返回 `{ payOrderId }`
- 兑换份数由业务决定；金马尼与作品币 1:1
- `getPayOrderStatus(orderId)`：轮询 `{ status }`
- `status === 1` 才算支付成功
- 轮询固定最多 5 次、间隔 10 秒
- 兑换成功后进入第 6 步

**金马尼也不足**：

```js
const charged = await openCharge(amount) // 金额由业务决定
if (!charged.ok) return
if (charged.data === 0) return

const nextBalance = await getBalance()
if (!nextBalance.ok) return

// 金马尼到账后，再按上面的流程兑换作品币
```

- `openCharge(amount)` 拉起充值页，购买的是金马尼
- 返回 `data` 为实际充值金额，`0` 表示取消
- 充值成功后重新查余额
- 金马尼足够后，再调用 `exchangeCoin` 兑换作品币
- 兑换成功后进入第 6 步

#### 6. 调用 buyGoods 完成购买

作品币足够后，调用 `buyGoods`：

```js
const count = product.payType === 1 ? 1 : selectedCount // 1~99
const result = await buyGoods(product.id, count)
if (!result.ok) {
    // 作品币不足返回 520011，其余错误透传
    return
}

const counts = result.data // MallPurchaseCounts
```

- 入参是商品数字 `id` 和数量
- 一次性商品必须传 `1`
- 无限次数商品数量 `1~99`
- 作品币不足会返回 `520011`
- `result.ok === true` 表示本次 `count` 次全部成功；失败整体回滚
- 已兑换的作品币不可转换回金马尼
- 成功时直接返回购买详情 `MallPurchaseCounts`，不需要再查购买次数

### 方式二：一键购买

```js
const result = await payProduct(
    productId,
    '玩家自定义商品名',
    'https://example.com/icon.png',
)
```

`payProduct` 按以下流程执行：

1. 调用 `getProducts()`，按 `productId` 精确匹配商品；未命中返回 `-301`
2. 调用 `getBalance()` 查作品币 + 金马尼
3. 按 `orientationMode` 打开 SDK 购买页
4. 玩家确认后校验复合礼包整体是否已购
5. 作品币足够：直接 `buyGoods`
6. 作品币不足、玩家选择用金马尼兑换作品币：`getExchangeCoins` 取 `canBuyMultiple === 1` 档位 → `exchangeCoin` → `getPayOrderStatus` 轮询 → `buyGoods`
7. 金马尼也不足：`openCharge` 购买金马尼 → 刷新余额 → 保留购买页 → 玩家再次确认
8. 下单成功返回 `{ ok: true, data: MallPurchaseCounts }`，SDK 自动 toast「购买成功」

`payProduct` 展示覆盖：

- 图片加载失败回退默认图
- SDK 不自动读取玩家本地图片，需业务提供地址

### 两种方式的关系

- 两套方式互相独立，不要求同时使用
- `payProduct` 不要求业务先调用 `mall-service` 查询接口
- 自己接入时，购买页、兑换展示、充值后刷新都由业务自己处理
- 两种方式都统一返回 `SDKResult`，成功 / 失败处理方式一致

### 接口清单

#### 查询

| API | 返回 `data` | 说明 |
|---|---|---|
| `getProducts()` | `MallProduct[]` | 商品列表 |
| `getExchangeCoins()` | `ExchangeCoinConfig[]` | 作品币兑换档位 |
| `getBalance()` | `{ coin, tianma }` | 作品币 + 金马尼余额 |
| `getPurchaseCounts()` | `MallPurchaseCounts` | 按 `productId` 统计购买次数 |
| `isAlreadyBought(productId)` | `boolean` | 是否购买过 |
| `isOnlyBuyOnce(product)` | `SDKResult<boolean>` | 是否一次性商品，入参是商品对象 |

#### 动作

| API | 返回 `data` | 说明 |
|---|---|---|
| `exchangeCoin(coinId, count)` | `{ payOrderId }` | 金马尼兑换作品币 |
| `buyGoods(goodsId: number, count: number)` | `MallPurchaseCounts` | 用作品币直接下单，返回本次购买次数 |
| `getPayOrderStatus(orderId)` | `{ status }` | `status === 1` 为支付成功 |
| `openCharge(amount)` | `number` | 拉起充值页；`data` 为实际金额，`0` 表示取消 |
| `payProduct(productId, name, image)` | `MallPurchaseCounts` | 完整购买流程，返回本次购买次数 |

### 通用限制

- `buyGoods` 的 `result.ok === true` 表示本次全部次数成功；失败整体回滚
- 已兑换的作品币不可转换回金马尼

## 文件服务

文件服务以唯一相对路径为 key；同一个相对路径既用于上传，也用于下载。

```text
业务内存 bytes
       ↕
SDK 本地沙箱
（优先 OPFS，回退 IndexedDB）
       ↕
filepick 远端文件服务器
       ↕
SDK Server 文件映射
```

### SDK 沙箱

`local` 只指 SDK 自己管理的本地沙箱（优先 OPFS，不支持时回退 IndexedDB）：

```text
tianma/{gameId}/AssetCache
```

它不是操作系统目录，也不是宿主或引擎的持久化目录。

同一环境只会使用一种后端：有 OPFS 用 OPFS，没有则用 IndexedDB；两者都不可用时本地接口返回 `-213`。OPFS 与 IndexedDB 的数据不互通，OPFS 旧文件不会自动迁移到 IndexedDB；两者都可能被 WebView 清理，不能当作永久存储。

文件位置决定使用哪组接口：

| 文件位置 | 接口 |
|---|---|
| 已在 SDK 沙箱内（相对路径） | `uploadFromLocal` / `downloadToLocal` / `readLocal` / `writeLocal` / `hasLocal` / `removeLocal` / 目录接口 |
| 不在 SDK 沙箱内（内存 `Blob` / bytes） | `uploadFromMemory` / `downloadToMemory` |

- 沙箱内的文件直接用相对路径调用 local 相关 API
- 沙箱外的文件先读成内存 bytes / `Blob`，再走内存接口
- SDK 不接受沙箱外的绝对路径

### 沙箱外文件

沙箱外文件与 SDK 沙箱属于两套文件系统，统一通过内存字节交换：

```text
沙箱外文件 → 业务读成 bytes / Blob → uploadFromMemory → SDK 沙箱 / fp
fp / SDK 沙箱 → downloadToMemory / readLocal → bytes / Blob → 业务写入沙箱外文件
```

原因：

- 浏览器本地存储（OPFS / IndexedDB）按 origin 隔离，不同页面不共享
- 宿主 / 引擎的持久化目录与浏览器沙箱不互通
- SDK 不暴露绝对路径，避免平台差异、路径穿越和权限问题
- 内存接口是唯一通用的字节通道
- 代价是文件会整体进入内存；当前文件服务不支持流式传输

不要把沙箱外的绝对路径传给 `readLocal` / `uploadFromLocal` / `downloadToLocal`。

### 接口

| API | 返回 `data` | 说明 |
|---|---|---|
| `uploadFromMemory(blob, relativePath)` | `null` | 上传内存内容并保存映射 |
| `uploadFromLocal(relativePath)` | `null` | 上传 SDK 本地存储文件，类型按后缀推断 |
| `downloadToMemory(relativePath)` | `Blob` | 按相对路径下载到内存 |
| `downloadToLocal(relativePath)` | `null` | 按相对路径下载并写回 SDK 本地存储同一路径 |
| `removeLocal(relativePath)` | `null` | 删除 SDK 本地存储文件，不删映射或 fp 文件 |
| `removeUploadedFile(relativePath)` | `null` | 删除服务端映射与内存映射 |
| `writeLocal(relativePath, blob)` | `null` | 写入 SDK 本地存储 |
| `readLocal(relativePath)` | `Blob` | 读取 SDK 本地存储文件，不返回 `File` 句柄 |
| `hasLocal(relativePath)` | `boolean` | SDK 本地存储文件是否存在 |
| `createFolder(relativePath)` | `null` | 创建 SDK 本地存储目录 |
| `removeFolder(relativePath)` | `null` | 删除 SDK 本地存储目录 |
| `getFolder(relativePath)` | `boolean` | SDK 本地存储目录是否存在 |

路径示例：`/A/B/C.png`；上传和下载使用同一相对路径。

fp 上传结果用 fid 拼 CDN 前缀；fid 优先取响应头 `response-fid`，浏览器跨域读不到该头时从响应体 `url` 的 `/file/<fid>` 提取。两者都不存在时上传返回 `-207`。fp 请求使用 `credentials: 'omit'`，不依赖 Cookie。

## 错误码

| code | 含义 |
|---|---|
| `-1` / `-2` / `-3` / `-4` | 网络错误 / 超时 / HTTP 错误 / 协议错误 |
| `-5` | 主动中断 |
| `-101` / `-102` | 宿主桥不可用 / 桥返回非法（含启动参数缺 token） |
| `-110` | 阶段 id 非法或 `procedureName` 为空或纯空白 |
| `-201` | 文件路径非法 |
| `-202` | 文件映射不存在 |
| `-203` | 文件服务未就绪 |
| `-204` | 上传未知错误 |
| `-205` | 服务端映射响应非法 |
| `-206` | fp 上传凭证缺失 |
| `-207` | fp 上传失败 |
| `-208` | 文件超过类型大小上限 |
| `-209` | 文件类型不支持 |
| `-210` | 本地路径非法 |
| `-211` | 本地文件/目录不存在 |
| `-212` | 本地写入失败 |
| `-213` | 本地存储不可用（OPFS 与 IndexedDB 都不可用） |
| `-301` | 商品不存在 |
| `-302` | 已有购买或充值流程进行中 |
| `-304` | 用户取消 |
| `-305` | 一次性商品或复合礼包已购 |
| `-306` | 档位未就绪 |
| `-307` | 兑换未知异常 |
| `-308` | 订单校验失败 |
| `-309` | 下单未知异常 |
| `-310` | 购买未知异常 |
| `-999` | 未分类错误 |
| 正数 | 服务端业务码，原样透传 |

服务端返回的 `code` + `message` 优先原样透出；只有无法分类的异常才使用本地兜底码。
