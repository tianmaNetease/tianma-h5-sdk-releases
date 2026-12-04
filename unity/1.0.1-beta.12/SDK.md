# 天马 H5 SDK 功能接入说明

版本：`1.0.1-beta.12`

本文件按 `src/scripts/index.ts` 的对外导出顺序组织，描述所有接入方式共用的能力。  
各平台的文件位置、引入方式和启动流程见包内 `README.md` 或产物仓库 `docs/<platform>.md`。

## 运行环境

- 只能在 App 内 WebView 运行
- 宿主必须注入 `window.H5NativeBridge`
- 页面加载业务前必须先调用 `init(onResult)`

### 兼容性

| 平台 | 最低版本 |
|---|---|
| JavaScript | ES2019 |
| Android WebView | 76 |
| iOS | 14 |
| Chrome | 76 |
| Edge | 79 |
| Safari | 14 |
| Firefox | 78 |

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
  - **无限次数商品**：`payType === 2`，允许重复购买，数量 `1~99`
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
| `total` | `number` | 金额 |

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

```ts
type MallPurchaseCounts = Record<string, number>
```

| 字段 | 类型 | 说明 |
|---|---|---|
| 键 | `string` | 商品业务编号 `productId` |
| 值 | `number` | 该商品的购买次数 |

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

- `isOnlyBuyOnce(product)`：`payType === 1` 为一次性商品，入参是商品对象（至少包含 `payType`）；
  非法 JSON 返回 `false` 并触发桥错误。复合礼包“只能买一次”由 `payProduct` 判断，不包含在这个接口里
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
- 金马尼不足：拉起充值页购买金马尼

金额计算属于业务侧 UI 逻辑，SDK 不参与。

#### 5. 作品币不足

作品币不足时，先让玩家选择是否用金马尼兑换作品币。

**金马尼足够**：

```js
const exchangeCount = 10 // 业务按商品价格和余额自行决定
const exchange = await exchangeCoin(coinConfig.id, exchangeCount)
if (!exchange.ok) return

let paid = false
await delay(1000) // 兑换后先等 1 秒
for (let i = 0; i < 15; i += 1) {
    const status = await getPayOrderStatus(exchange.data.payOrderId)
    if (status.ok && status.data.status === 1) {
        paid = true
        break
    }
    if (i < 14) await delay(2000) // 之后每 2 秒一次
}
if (!paid) return
```

- `exchangeCoin(coinId, count)`：金马尼兑换作品币，返回 `{ payOrderId }`
- 兑换份数由业务决定；金马尼与作品币 1:1
- `getPayOrderStatus(orderId)`：轮询 `{ status }`
- `status === 1` 才算支付成功
- 轮询：首次等待 1 秒，之后每 2 秒一次，共 15 次
- 兑换成功后进入第 6 步

**金马尼也不足**：

```js
const charged = await openCharge()
if (!charged.ok) return

const nextBalance = await getBalance()
if (!nextBalance.ok) return

// 金马尼到账后，再按上面的流程兑换作品币
```

- `openCharge()` 拉起充值页，购买的是金马尼；充值页关闭后 resolve
- 返回 `SDKResult`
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
7. 金马尼也不足：`openCharge()` 购买金马尼 → 刷新余额 → 保留购买页 → 玩家再次确认；充值失败同样刷新并提示，页面保留
8. 下单成功返回 `{ ok: true, data: MallPurchaseCounts }`，SDK 自动 toast「购买成功」

`openCharge` 与 `payProduct` 各自同时只允许一个。第 7 步若充值页已经打开，`payProduct` 不结束流程，提示失败并保留购买页，玩家可稍后重试或关闭，不会等待或重复拉起充值。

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
| `openCharge()` | — | 拉起充值页，等待关闭 |
| `payProduct(productId, name, image)` | `MallPurchaseCounts` | 完整购买流程，返回本次购买次数 |

### 通用限制

- `buyGoods` 的 `result.ok === true` 表示本次全部次数成功；失败整体回滚
- 已兑换的作品币不可转换回金马尼

## 文件服务

业务只接触两个位置：**内存**（自己持有的 `Blob`）和 **本地存储**（SDK 管理的 IndexedDB 空间）。
远端由 SDK 内部分两层处理：**远端 CDN** 保存文件本体，**Server 映射表**保存 `相对路径 → CDN 地址`。
业务始终只传相对路径，不需要感知 CDN 地址或映射表。

```text
上传：本地 / 内存 → 远端 CDN → Server 映射表
下载：Server 映射表 → 远端 CDN → 本地 / 内存
```

| 位置 | 谁管理 | 说明 |
|---|---|---|
| 本地 / 内存 | 业务 + SDK | 内存是业务持有的 `Blob`；本地是 SDK 管理的 IndexedDB 空间，前缀 `tianma/{uid}/{gameId}/AssetCache` |
| 远端 CDN | SDK 内部 | 保存文件本体，地址不对外 |
| Server 映射表 | SDK 内部 | `file-server/<相对路径>` → CDN 地址，登录后同步到内存 |

### 传输接口（成对）

| 方向 | API | 结果 |
|---|---|---|
| 内存 → 远端 CDN | `uploadFromMemory(blob, relativePath)` | `null` |
| 远端 CDN → 内存 | `downloadToMemory(relativePath)` | `Blob` |
| 本地 → 远端 CDN | `uploadFromLocal(relativePath)` | `null` |
| 远端 CDN → 本地 | `downloadToLocal(relativePath)` | `null` |
| 本地 → 内存 | `readLocal(relativePath)` | `Blob` |
| 内存 → 本地 | `writeLocal(relativePath, blob)` | `null` |

### 查询与删除

| 范围 | 查询 | 删除 |
|---|---|---|
| 本地 | `hasLocal(relativePath)` → `boolean` | `removeLocal(relativePath)` → `null` |
| 远端（CDN + 映射表） | `hasUploaded(relativePath)` → `boolean` | `removeUploadedFile(relativePath)` → `null` |

### 本地目录

| 操作 | API | 结果 |
|---|---|---|
| 创建 / 删除 / 查询本地目录 | `createFolder` / `removeFolder` / `getFolder` | `null` / `null` / `boolean` |

- 同一个相对路径既是上传 key，也是下载 key
- 接口不隐式跨层：`uploadFromMemory` 不写本地，`downloadToMemory` 不读本地，`writeLocal` / `readLocal` 不访问远端
- `uploadFromLocal` 先读本地再上传；本地没有该文件返回 `-211`
- 只有通过 SDK 上传过的文件才能下载；映射表里没有记录返回 `-202`
- `removeUploadedFile` 删除 Server 与本地映射；fp / CDN 文件删除当前为占位（缺少 DELETE 凭证），不会真正清理，失败不影响本次结果

### 路径规则

本地、远端与目录使用同一套相对路径规则：

- 业务只传相对路径，例如 `/A/B/C.png`；首尾 `/`、重复分隔符与反斜杠会被归一化（`a//b.png` 视为 `a/b.png`），`.` 与 `..` 段直接报错
- **本地路径**：SDK 管理的 IndexedDB 空间，固定前缀 `tianma/{uid}/{gameId}/AssetCache`，业务不传前缀
- **远端路径**：相对路径就是 CDN 的 key，也是映射表的 key；CDN 地址不对外
- **目录路径**：与文件路径同一套规则
- 允许的字符：字母（含中文）、数字、空格、`_ - . + ( ) [ ]`
- 其他字符（控制字符、`< > : " | ? *` 等）直接报错：远端返回 `-201`，本地返回 `-210`
- 不要传设备绝对路径或宿主持久化目录；本地存储外的文件先读成内存字节数组，再走内存接口

### 上传文件类型

上传时**只看相对路径的后缀**，必须以下表之一结尾，否则直接返回 `-209`，不发请求。单文件大小上限见下表，超出时返回 `-207`，`message` 里带失败原因。

| 后缀 | 资源类型 | 服务端上限 |
|---|---|---|
| `png` / `jpg` / `jpeg` / `webp` / `gif` | 图片资源 | 15 MB |
| `mp3` / `wav` | 音频资源 | 10 MB |
| `mp4` / `mov` / `m4v` / `mpg` / `mpeg` | 视频资源 | 500 MB |
| `txt` / `json` / `log` | 文本资源 | 30 MB |
| `ttf` | 字体资源 | 50 MB |
| `dat` / `bin` | 二进制资源 | 50 MB |

- 空内容（0 字节）直接返回 `-214`：上传不发请求，本地写入不落盘
- 本地上传（`uploadFromLocal`）与内存上传（`uploadFromMemory`）规则一致，都按路径后缀判断
- 本地写入（`writeLocal`）要求文件名带后缀（只要求存在，内容不限）；目录名不受后缀限制

### 并发、排队与读取

- 所有文件接口都是异步的，不同相对路径可以并发调用，各自返回独立结果
- 同一路径的上传 / 下载 / 本地写入 / 本地删除 / 删除上传记录由 SDK 内部按**发起顺序**排队，不需要业务额外串行
- `hasLocal` / `hasUploaded` 是实时状态查询，`readLocal` 读取当前快照，三者都立即返回、不排队
- 排队只保证操作不交叉，不保证后发起的操作读到最新结果；在途操作超时后会以超时错误结束并放行后续操作
- 文件夹操作（创建 / 删除 / 查询）没有锁，与文件操作、父子路径都不互斥，先后关系需要业务自行保证

### 写入语义

- 写文件是覆盖语义：写入过程中读取只会看到完整旧内容、完整新内容或「文件不存在」，不会读到半文件或 0 字节占位
- 写失败不会影响已存在的文件
- 文件与目录类型冲突：写 / 读 / 删除 / 建目录返回 `-212`；`hasLocal` / `getFolder` 是查询，冲突时返回 `false`
- 本地存储不是操作系统目录，也不是宿主或引擎的持久化目录

### 存储后端

- 本地文件存储使用 IndexedDB
- 本地存储不可用时返回 `-213`，具体原因见错误信息
- 本地存储不是永久存储，运行环境清理缓存时可能被删除

## 错误码

| code | 含义 |
|---|---|
| `-1` / `-2` / `-3` / `-4` | 网络错误 / 超时 / HTTP 错误 / 协议错误 |
| `-101` / `-102` | 宿主桥不可用 / 桥返回非法（含启动参数缺 token） |
| `-110` | 阶段 id 非法或 `procedureName` 为空或纯空白 |
| `-201` | 文件路径非法 |
| `-202` | 云端文件不存在或尚未通过 SDK 上传 |
| `-203` | 文件服务未就绪 |
| `-204` | 上传未知错误 |
| `-205` | 文件服务响应异常 |
| `-206` | 文件上传凭证缺失 |
| `-207` | 文件上传失败（含服务端拒绝：大小、MIME 等，错误信息带服务端返回内容） |
| `-209` | 文件后缀不支持（没有后缀或不在上传白名单） |
| `-210` | 本地路径非法 |
| `-211` | 本地文件/目录不存在 |
| `-212` | 本地写入失败 |
| `-213` | 本地存储不可用（IndexedDB 不存在、被拒绝或打开失败，具体见 message） |
| `-214` | 文件内容为空（上传或本地写入） |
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
