# 天马 H5 SDK 功能接入说明

版本：`1.0.3-beta.5`

本文件按 `src/scripts/index.ts` 的对外导出顺序组织，描述所有接入方式共用的能力。  
各平台的文件位置、引入方式和启动流程见包内 `README.md` 或产物仓库 `docs/<platform>.md`。

## 运行环境

- 只能在 App 内 WebView 运行
- 宿主必须注入 `window.H5NativeBridge` 与事件垫片 `window.PegasusJSBridge`（已在天马 App 中注入，用户无需关心），缺任一即报 `-101`
- 页面加载业务前必须先调用 `init(onResult)`

### 兼容性

| 平台            | 最低版本 |
| --------------- | -------- |
| JavaScript      | ES2019   |
| Android WebView | 76       |
| iOS             | 14       |
| Chrome          | 76       |
| Edge            | 79       |
| Safari          | 14       |
| Firefox         | 78       |

## 对外契约

所有对外结果统一为：

<!-- prettier-ignore -->
```ts
type SDKResult<T> = { ok: true; data: T } | { ok: false; code: number; message: string }
```

- 回调型接口只有单个 `onResult`
- Promise 型接口 resolve 结果对象，不 reject
- `code` 为数字：负数本地错误，正数服务端业务码原样透传

## 初始化

| API                                                                    | 说明                                                                                                                  |
| ---------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- |
| `updateSplashProgress(progress)`                                       | 可在 `init` 之前随时调用，回传加载进度（`0~100`）；当用户加载完成直接进行游戏时传入 `100`，同步返回 `SDKResult<null>` |
| `init(onResult)`                                                       | 启动校验，只回调一次，必须传回调                                                                                      |
| `getGameId()`                                                          | 同步返回 `SDKResult<number>`（作品 id）                                                                               |
| `getUid()`                                                             | 同步返回 `SDKResult<number>`（用户 uid）                                                                              |
| `openPostGameRecommend()`                                              | 打开局后推荐页，同步返回 `SDKResult<null>`                                                                            |
| `onPostGameReplayListener(cb)` / `offPostGameReplayListener(cb)`       | 订阅 / 按引用取消局后推荐「重玩」事件，同步返回 `SDKResult<null>`；入参非函数返回 `-113`                              |
| `onPostGameStoryTreeListener(cb)` / `offPostGameStoryTreeListener(cb)` | 订阅 / 按引用取消局后推荐「故事树」事件，同步返回 `SDKResult<null>`；入参非函数返回 `-113`                            |
| `onTrialPausedListener(cb)` / `offTrialPausedListener(cb)`             | 试玩时间耗尽时触发，SDK 会在上层弹出引导购买页，业务需暂停游戏表现；同步返回 `SDKResult<null>`，入参非函数返回 `-113` |
| `onTrialResumedListener(cb)` / `offTrialResumedListener(cb)`           | 对偶恢复事件：完成购买后触发，业务据此恢复游戏表现；同步返回 `SDKResult<null>`，入参非函数返回 `-113`                 |

`updateSplashProgress(progress)` 可在 `init` 之前随时调用，用于回传加载进度：App 会在上层覆盖一张 loading 图，回传进度用于更新它；当用户加载完成、可以直接进行游戏时传入 `100`，上层 loading 解除。  
进度必须是 `0~100` 的数字，非法返回 `-112`；桥缺失返回 `-101`，调用抛错时返回失败结果，不向上抛出。  
除 `updateSplashProgress` 外，`init` 成功前不要加载游戏或调用其他业务接口。  
**成功与失败都会回调**：必须判断 `result.ok === true` 后再启动业务，禁止把回调直接接到 `startGame` 之类的启动函数。

## 扫码预览模式

扫码预览模式下 `openCharge` 不可用，调用时按充值页关闭返回成功。

## 埋点

调用 `trackEvent(eventName, params)` 上报玩法场景事件，同步返回 `SDKResult<null>`。`eventName` 不在下表、`params` 不是对象或无法序列化为 JSON 时返回 `{ ok: false, code: -111, message }`；调用抛错时返回失败结果，不向上抛出。业务只传下表业务字段，公共字段（如 `game_id`、`game_source` 等）由宿主容器自动注入；SDK 只校验事件名与 `params` 为可序列化对象，字段类型与枚举按下表约定填写。

| 事件名                 | 触发时机                             | 字段                                                                                                                                                                                                                                                  |
| ---------------------- | ------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `tianma_chapter_play`  | 玩家进入章节 / 退出章节时            | `chapter_id: string` 章节 ID（无章节固定 `"1"`）；`status: 'enter' \| 'exit'`（`enter` 进入、`exit` 退出）                                                                                                                                            |
| `tianma_video_play`    | 每个视频片段开始播放 / 播放结束时    | `chapter_id: string` 所属章节 ID；`video_id: string` 视频唯一 ID；`status: 'start' \| 'end'`（`start` 开始、`end` 结束）                                                                                                                              |
| `tianma_option_click`  | 玩家点击选定某个分支选项瞬间         | `chapter_id: string` 所属章节 ID；`video_id: string` 所属视频 ID；`option_index: number` 选项序号（整数 `1 / 2 / 3...`）                                                                                                                              |
| `tianma_qte_play`      | QTE 触发开始 / 操作成功 / 操作失败时 | `chapter_id: string` 所属章节 ID；`video_id: string` 所属视频 ID；`qte_index: number` QTE 序号（整数 `1 / 2 / 3...`）；`status: 'start' \| 'success' \| 'fail'`（`start` 开始、`success` 成功、`fail` 失败）                                          |
| `tianma_minigame_play` | 小游戏开始 / 通关成功 / 失败或放弃时 | `chapter_id: string` 所属章节 ID；`video_id?: string` 关联视频 ID（选填，独立关卡可空）；`minigame_id: string` 小游戏 ID / 序号（如 `1_minigame_1`）；`status: 'start' \| 'success' \| 'fail'`（`start` 开始、`success` 通关成功、`fail` 失败或放弃） |
| `tianma_ending_reach`  | 玩家达成某个真 / 假结局时            | `ending_id: string` 结局唯一 ID；`chapter_id: string` 所属章节 ID；`video_id: string` 结局视频 ID；`is_true_ending: 0 \| 1`（整数，`1` 真结局、`0` 假结局）                                                                                           |

```ts
trackEvent('tianma_chapter_play', { chapter_id: '1', status: 'enter' })
trackEvent('tianma_video_play', {
    chapter_id: '1',
    video_id: '1_video_1',
    status: 'start',
})
trackEvent('tianma_option_click', {
    chapter_id: '1',
    video_id: '1_video_1',
    option_index: 2,
})
trackEvent('tianma_qte_play', {
    chapter_id: '1',
    video_id: '1_video_2',
    qte_index: 1,
    status: 'start',
})
trackEvent('tianma_minigame_play', {
    chapter_id: '1',
    video_id: '1_video_2',
    minigame_id: '1_minigame_1',
    status: 'success',
})
trackEvent('tianma_ending_reach', {
    ending_id: '1_end_false_1',
    chapter_id: '1',
    video_id: '1_video_3',
    is_true_ending: 0,
})
```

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
    coin: number // 作品币
    tianma: number // 金马尼
}
```

- 商品分两类：
    - **一次性商品**：`payType === 1`，固定数量 `1`，购买过不能再买
    - **无限次数商品**：`payType === 2`，允许重复购买，数量 `1~99`
- 商品有两种 id：

| 场景                                    | 使用哪个 id                          |
| --------------------------------------- | ------------------------------------ |
| 查找商品 / 展示 / `payProduct`          | `product.productId`                  |
| `isAlreadyBought` / `getPurchaseCounts` | `product.productId`                  |
| `buyGoods(goodsId, count)`              | `product.id`                         |
| 从 `childrenList` 找子商品              | `child.id` 匹配子商品的 `product.id` |
| `exchangeCoin(coinId, count)`           | 档位 `coin.id`                       |

> **复合礼包规则（重点）**
>
> - 复合礼包整体只能购买一次；购买前只需校验复合礼包自身已购，子商品已购不拦截。
> - 复合礼包购买成功时，返回结果与购买次数查询都会同时包含复合礼包和子商品。
> - **如果复合礼包里包含玩家此前已购买过的一次性限购子商品，服务端本次不会重复下发该子商品。**
> - 因此本次购买返回（`payProduct` / `buyGoods`）不会包含该子商品；复合礼包自身与其余子商品正常返回。
> - `getPurchaseCounts()` 查询历史总量时，该子商品次数保持原有的 1 次不变，不会累加为 2。

- `getExchangeCoins()` 是兑换档位查询接口；`exchangeCoin()` 才是执行兑换

### 数据结构

#### MallProduct

`getProducts()` 返回的数组元素。

| 字段           | 类型                 | 说明                                             |
| -------------- | -------------------- | ------------------------------------------------ |
| `id`           | `number`             | 商品数字主键，`buyGoods` 用                      |
| `productId`    | `string`             | 商品业务编号                                     |
| `name`         | `string`             | 商品名                                           |
| `type`         | `number`             | 商品类型；业务固定 `4`，SDK 不消费，缺失时为 `0` |
| `payType`      | `number`             | `1` 一次性，`2` 可重复购买                       |
| `price`        | `number`             | 单价                                             |
| `childrenList` | `MallProductChild[]` | 子商品，未配置时为 `[]`                          |

#### MallProductChild

| 字段    | 类型     | 说明                                         |
| ------- | -------- | -------------------------------------------- |
| `id`    | `number` | 子商品数字 id，对应子商品的 `MallProduct.id` |
| `total` | `number` | 金额                                         |

#### ExchangeCoinConfig

`getExchangeCoins()` 返回的兑换档位。

| 字段             | 类型     | 说明                         |
| ---------------- | -------- | ---------------------------- |
| `id`             | `number` | 档位 id，`exchangeCoin` 用   |
| `name`           | `string` | 档位名                       |
| `price`          | `number` | 价格，单位金马尼             |
| `coin`           | `number` | 每档兑换的作品币数量         |
| `canBuyMultiple` | `number` | `1` 可按数量兑换，`0` 固定档 |
| `coinAlias`      | `string` | 作品币别名                   |
| `gameId`         | `number` | 作品 id                      |

#### MallExchangeResult

`exchangeCoin()` 成功时 `data`。

| 字段         | 类型     | 说明                |
| ------------ | -------- | ------------------- |
| `payOrderId` | `number` | 待轮询的支付订单 id |

#### MallPayOrderStatus

`getPayOrderStatus()` 成功时 `data`。

| 字段     | 类型     | 说明         |
| -------- | -------- | ------------ |
| `status` | `number` | `1` 支付成功 |

#### MallPurchaseCounts

```ts
type MallPurchaseCounts = Record<string, number>
```

| 字段 | 类型     | 说明                     |
| ---- | -------- | ------------------------ |
| 键   | `string` | 商品业务编号 `productId` |
| 值   | `number` | 该商品的购买次数         |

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

- `getProducts()` 返回 `MallProduct[]`；业务侧请先确认 `products.ok === true` 且目标商品真实存在，再进入后续查询与购买流程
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

- `isOnlyBuyOnce(product)`：同步返回 `SDKResult<boolean>`，按商品对象的 `payType === 1` 或复合礼包（`childrenList` 非空）判断是否为一次性限购商品；
  复合礼包「只能买一次」由 `payProduct` 判断，单独接入时通过 `isAlreadyBought(product.productId)` 校验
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

- 复合礼包整体只允许购买一次；子商品已购、返回次数与 `getPurchaseCounts()` 的规则见上文「复合礼包规则（重点）」。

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
- 示例中的 `delay(ms)` 由业务侧自行实现（例如 `new Promise((resolve) => setTimeout(resolve, ms))`）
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

| API                          | 返回 `data`            | 说明                                                                                           |
| ---------------------------- | ---------------------- | ---------------------------------------------------------------------------------------------- |
| `getProducts()`              | `MallProduct[]`        | 商品列表                                                                                       |
| `getExchangeCoins()`         | `ExchangeCoinConfig[]` | 作品币兑换档位                                                                                 |
| `getBalance()`               | `{ coin, tianma }`     | 作品币 + 金马尼余额                                                                            |
| `getPurchaseCounts()`        | `MallPurchaseCounts`   | 按 `productId` 统计购买次数                                                                    |
| `isAlreadyBought(productId)` | `boolean`              | 是否购买过                                                                                     |
| `isOnlyBuyOnce(product)`     | `boolean`              | 同步返回，是否一次性限购商品（`payType === 1` 或复合礼包 `childrenList` 非空），入参是商品对象 |

#### 动作

| API                                        | 返回 `data`          | 说明                               |
| ------------------------------------------ | -------------------- | ---------------------------------- |
| `exchangeCoin(coinId, count)`              | `{ payOrderId }`     | 金马尼兑换作品币                   |
| `buyGoods(goodsId: number, count: number)` | `MallPurchaseCounts` | 用作品币直接下单，返回本次购买次数 |
| `getPayOrderStatus(orderId)`               | `{ status }`         | `status === 1` 为支付成功          |
| `openCharge()`                             | `null`               | 拉起充值页，等待关闭               |
| `payProduct(productId, name, image)`       | `MallPurchaseCounts` | 完整购买流程，返回本次购买次数     |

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

| 位置          | 谁管理     | 说明                                                                                               |
| ------------- | ---------- | -------------------------------------------------------------------------------------------------- |
| 本地 / 内存   | 业务 + SDK | 内存是业务持有的 `Blob`；本地是 SDK 管理的 IndexedDB 空间，前缀 `tianma/{uid}/{gameId}/AssetCache` |
| 远端 CDN      | SDK 内部   | 保存文件本体，地址不对外                                                                           |
| Server 映射表 | SDK 内部   | `file-server/<相对路径>` → CDN 地址，登录后同步到内存                                              |

### 传输接口（成对）

| 方向            | API                                    | 结果   |
| --------------- | -------------------------------------- | ------ |
| 内存 → 远端 CDN | `uploadFromMemory(blob, relativePath)` | `null` |
| 远端 CDN → 内存 | `downloadToMemory(relativePath)`       | `Blob` |
| 本地 → 远端 CDN | `uploadFromLocal(relativePath)`        | `null` |
| 远端 CDN → 本地 | `downloadToLocal(relativePath)`        | `null` |
| 本地 → 内存     | `readLocal(relativePath)`              | `Blob` |
| 内存 → 本地     | `writeLocal(relativePath, blob)`       | `null` |

### 查询与删除

| 范围                 | 查询                                    | 删除                                        |
| -------------------- | --------------------------------------- | ------------------------------------------- |
| 本地                 | `hasLocal(relativePath)` → `boolean`    | `removeLocal(relativePath)` → `null`        |
| 远端（CDN + 映射表） | `hasUploaded(relativePath)` → `boolean` | `removeUploadedFile(relativePath)` → `null` |

### 本地目录

| 操作                       | API                                           | 结果                        |
| -------------------------- | --------------------------------------------- | --------------------------- |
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

| 后缀                                    | 资源类型   | 服务端上限 |
| --------------------------------------- | ---------- | ---------- |
| `png` / `jpg` / `jpeg` / `webp` / `gif` | 图片资源   | 15 MB      |
| `mp3` / `wav`                           | 音频资源   | 10 MB      |
| `mp4` / `mov` / `m4v` / `mpg` / `mpeg`  | 视频资源   | 500 MB     |
| `txt` / `json` / `log`                  | 文本资源   | 30 MB      |
| `ttf`                                   | 字体资源   | 50 MB      |
| `dat` / `bin`                           | 二进制资源 | 50 MB      |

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

## 视频资源

获取作品中视频播放地址的通用能力，**不依赖天马播放器**，h5 / npm / Unity 三端均可使用。

调用 `initPlayerResources(vids)` 按正安全整数 `vid` 数组拉取并缓存四档视频地址（**必须在 `init` 成功之后调用**）。
返回 `Promise<SDKResult<CloudVideoPlayInfo[]>>`，不会 reject：

- 成功返回 `{ ok: true, data: CloudVideoPlayInfo[] }`，每条记录包含 `vid` 与四档清晰度地址及大小（`sdUrl` / `hdUrl` / `shdUrl` / `uhdUrl` 及对应 `*Size`）；
- **64 位整型约定**：`vid` 数值超过 32 位 `int` 上限，强类型端（如 Unity C#）传参与反序列化 `CloudVideoPlayInfo.vid` 均需使用 64 位 `long` 类型，JS 侧需使用安全正整数（`1 ~ 9007199254740991`）；参数非法时记录错误日志并返回 `-405`；
- 失败返回 `{ ok: false, code, message }` 且不写缓存。

- **自行播放（Unity 或自定义播放器）**：从 `data` 的 `CloudVideoPlayInfo` 按 `vid` 取出所需档位地址直接播放。地址带有效期，每次启动时调用 `initPlayerResources` 实时获取。
- **配合天马播放器**：`init` 成功后提前调用即可，**不需要阻塞式 `await`**，只要在播放对应 `vid`（调用 `setDataSource(vid, quality)`）时已完成返回即可。
- **本地缓存命中**：传入的所有 `vid` 已在本地缓存时直接返回缓存结果，不再发起网络请求；部分未命中时仅对未命中的差集请求服务端、更新缓存后返回本次请求的全部播放信息（缓存随 WebView 销毁）。

```js
// 可提前发起，不强求 await；只要播放对应 vid 时已返回即可
TianmaH5SDK.initPlayerResources([vid, nextVid]).then((prepared) => {
    if (!prepared.ok) return console.error(prepared.code, prepared.message)
    // 不接入天马播放器时，从 prepared.data 按 vid 取各档地址
})
```

## 播放器

**播放器是可选功能**：不需要天马播放器的作品可以完全忽略本章，SDK 的其他功能（含上一章的 `initPlayerResources`）不受影响。
只在 h5 / npm 渠道提供；Unity 渠道不提供播放器（可通过上一章 `InitPlayerResources` 获取视频地址自行播放）。

```text
业务页面 → playerCreate → 句柄 → on 订阅 → onResult → setDataSource / play → 天马播放器 → 视频
```

### 引入

播放器是**可选的独立模块**，需要时由接入方引入，引入后才能创建播放器。

| 接入方式                | 引入方法                                                                                          |
| ----------------------- | ------------------------------------------------------------------------------------------------- |
| h5（直接引入 SDK 脚本） | 在 SDK 脚本**之后**再加一个 `<script src="tianma-player.js"></script>`，与 SDK 脚本放在同一个目录 |
| npm（用打包工具）       | `import '@tianmanetease/tianma-h5-sdk-release/tianma-player'`                                     |

播放内核由播放器模块提供，皮肤样式由 SDK 注入，不需要另外引入 CSS 文件。不引入它时，SDK 的其他功能不受影响，也不会加载任何播放器代码。

引入之后就完成了，接入方不需要再做任何初始化：播放器模块会自动向 SDK 登记（内部调用 `registerPlayer`），重复引入也只有第一次生效。
`registerPlayer` 是给播放器模块用的，**接入方不需要、也不应该自己调用**。

包的根目录下与播放器有关的文件：

| 文件                      | 作用                                                         |
| ------------------------- | ------------------------------------------------------------ |
| `tianma-player.js`        | 播放器模块，接入方需要时引入                                 |
| `THIRD-PARTY-NOTICES.txt` | 播放器模块里包含的第三方开源组件的许可声明，需要随包一起分发 |

- **引入顺序**：h5 渠道必须先引入 SDK 脚本，再引入 `tianma-player.js`；顺序反了会报错「请先引入天马 H5 SDK 脚本」。
- **环境兼容**：h5 与 npm 渠道均兼容存在 AMD / CommonJS 模块环境的页面与工程，保持上述引入方式即可直接生效。
- **按需加载**：npm 渠道如果希望用到播放器时才下载，可以写 `await import('@tianmanetease/tianma-h5-sdk-release/tianma-player')`。
- **请勿修改** `tianma-player.js`；升级 SDK 时一并替换。

### 清晰度与数据源

使用前需先按「视频资源」一章调用 `initPlayerResources(vids)` 缓存对应 `vid` 的地址。
`setDataSource(vid, quality)` 只从缓存读取；`vid` 需使用 64 位正安全整数（`1 ~ 9007199254740991`，强类型端使用 `long`），`vid` 非法或未缓存、清晰度不在 1~4 或对应档位没有地址时会记录错误日志并返回 `-405`。
第二个参数 `quality` 可以不传：不传时用这个播放器当前的清晰度，新播放器的默认清晰度是高清（720p）。
传入的清晰度会作为该播放器的当前清晰度，之后再设置地址（包括换一个 `vid`）不传 `quality` 时沿用当前清晰度。

清晰度使用 `PLAYER_QUALITY`：

| 值  | 常量                             | 名称 | 使用地址字段 |
| --- | -------------------------------- | ---- | ------------ |
| `1` | `TianmaH5SDK.PLAYER_QUALITY.SD`  | 流畅 | `sdUrl`      |
| `2` | `TianmaH5SDK.PLAYER_QUALITY.HD`  | 标清 | `hdUrl`      |
| `3` | `TianmaH5SDK.PLAYER_QUALITY.SHD` | 高清 | `shdUrl`     |
| `4` | `TianmaH5SDK.PLAYER_QUALITY.UHD` | 超清 | `uhdUrl`     |

### 创建播放器

`playerCreate(container, options, onResult)` 一共 3 个参数，同步返回 `SDKResult<PlayerHandle>`。

| 参数        | 必填 | 类型                                | 说明                                                                                                                      |
| ----------- | ---- | ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| `container` | 是   | `HTMLElement`                       | 播放器创建在这个元素里；传元素对象，不接受选择器字符串                                                                    |
| `options`   | 否   | `PlayerOptions`                     | 创建参数，见下表；不传时全部取默认值                                                                                      |
| `onResult`  | 是   | `(result: SDKResult<null>) => void` | **播放器实例创建完成**时回调一次 `{ ok: true, data: null }`（此时尚未加载任何视频）；创建失败只通过同步返回值返回，不回调 |

接口风格是「同步返回 + 回调」：`playerCreate` 返回时就已经拿到句柄，不用等待初始化，
句柄的所有接口都同步返回 `SDKResult`。同步返回失败有两种情况：没有引入播放器模块或创建过程出错（`-402`）、`container` 不存在（`-404`）。
拿到句柄后可以**立即**调用 `on` / `off` / `onError` 订阅事件，首次 `loadstart` 等事件不会漏；
**设置地址、播放等接口要写在 `onResult` 回调里**（需等播放器实例创建完成后才能调用；区分于 `loadeddata` 事件，后者表示视频首帧加载完成）。
创建过程出错时会销毁已创建的实例并移除视频标签，不返回句柄，也不再异步回调 `onResult`。

`options` 的字段（全部可选，创建时一次性生效）：

| 字段       | 类型                               | 默认值   | 说明                                   |
| ---------- | ---------------------------------- | -------- | -------------------------------------- |
| `autoplay` | `boolean`                          | `false`  | 设置地址后自动播放；iOS 不支持自动播放 |
| `loop`     | `boolean`                          | `false`  | 循环播放                               |
| `muted`    | `boolean`                          | `false`  | 静音起播                               |
| `preload`  | `'auto'` / `'metadata'` / `'none'` | `'auto'` | 预加载策略，见「预加载」               |
| `ui`       | `boolean`                          | `true`   | 是否显示自有 UI；传 `false` 隐藏       |

创建时固定传 `controls: false`，不显示播放器自带的控件（包括它自带的倍速菜单）；播放器自带样式不打包，基础样式由 SDK 提供。
`ui` 不传给播放器创建函数；`ui` 默认为 `true`（显示自有 UI），传 `false` 时只显示视频画面。
自带 UI 的返回、故事线与下一章按钮点击统一通过 `player.on('backclick' | 'storylineclick' | 'nextclick', fn)` 订阅（不订阅不报错，`ui: false` 时不会触发）。

```js
const box = document.getElementById('player-box')
let player = null
const created = TianmaH5SDK.playerCreate(box, { autoplay: false }, (result) => {
    if (!result.ok) return console.error(result.code, result.message)
    // 播放器实例创建完成后再设置地址并播放（vid 为 64 位正安全整数）
    player.setDataSource(vid, TianmaH5SDK.PLAYER_QUALITY.SD)
    player.play()
})
if (!created.ok) return console.error(created.code, created.message)
player = created.data

// 拿到句柄后立刻订阅事件（早于 onResult 回调）
player.on('loadeddata', () => console.log('视频首帧加载完成'))
player.onError((failure) => console.error(failure.code, failure.message))
```

### 自有 UI 与手势

`ui` 默认开启时，播放器自带横竖屏自适应 UI（播放 / 暂停、进度条拖拽、清晰度与倍速选择抽屉、返回 / 故事线 / 下一章按钮）及画面手势，鼠标与触摸操作一致：

| 操作         | 效果                                    |
| ------------ | --------------------------------------- |
| 单击画面     | 显示或隐藏控件（无操作后自动隐藏）      |
| 双击画面     | 切换播放与暂停                          |
| 长按画面     | 播放中长按以 2 倍速播放，松手恢复原倍速 |
| 左右拖动     | 预览并跳转播放进度                      |
| 左侧上下拖动 | 调节屏幕亮度                            |
| 右侧上下拖动 | 调节系统音量                            |

- **音量与亮度**：所有播放器共用（`0~100`），通过 `setVolume` / `getVolume`、`setBrightness` / `getBrightness` 读写，变化时分别触发 `volumechange` / `brightnesschange`；`reset()` 不影响音量与亮度。单个播放器静音请用 `setMute()`。

### 自定义 UI 皮肤

要自行绑定交互，**必须先**用 `{ ui: false }` 调用 `playerCreate(container, { ui: false }, onResult)` 创建播放器，**再**调用
`createPlayerUi(container)`（确保 `.video-js` 根节点已创建，皮肤能挂到视频上方）。它只创建 DOM 与样式、做横竖屏锚点缩放，**不会订阅事件，也不会调用播放器接口**，
也不提供 `show` / `hide` / `destroy`（接入方要么全用自带 UI，要么用皮肤节点 + CSS class + `PlayerHandle` 自行编写全部逻辑）。

```js
const created = TianmaH5SDK.createPlayerUi(
    document.getElementById('player-box'),
)
if (!created.ok) return console.error(created.code, created.message) // 容器不存在时返回 -404
const elements = created.data
// elements：root / gesture / controls / back / centerPlay / centerPlayIcon / storyline /
//           progress / track / fill / thumb / previewTime / previewTimeCurrent / previewTimeTotal /
//           play / playIcon / next / time / timeCurrent / timeTotal /
//           quality / qualityLabel / speed / speedLabel /
//           volumeHint / volumeFill / brightnessHint / brightnessFill / speedHint /
//           speedDrawer / speedDrawerBackdrop / speedDrawerPanel / speedDrawerList / speedDrawerOptions /
//           qualityDrawer / qualityDrawerBackdrop / qualityDrawerPanel / qualityDrawerList / qualityDrawerOptions
// gesture 是铺满画面的手势检测层，controls 是控件层，三个 *Hint 提示条直挂 root（独立于控件层显隐），speedDrawer / qualityDrawer 分别是独立的倍速与清晰度选择抽屉
elements.centerPlay.onclick = () => {
    // 自行读取播放器状态并切换 is-playing class 与图标
}
elements.progress.onpointerdown = (event) => {
    // 自行实现拖拽逻辑：
    // elements.fill.style.width = `${percent}%`
    // elements.thumb.style.left = `calc(${percent}% - var(--tm-thumb-half))`
    // elements.progress.setAttribute('aria-valuenow', String(Math.round(percent)))
}
// 音量 / 亮度提示条填充：elements.volumeFill.style.width = `${level}%`（brightnessFill 同理）
// 自制控件可以放进 elements.controls 与自带控件一起显隐（需自行加 pointer-events: auto，因根层默认为 none）
// 不再需要时自行移除根节点，尺寸监听会在节点脱离文档后自动断开
elements.root.remove()
```

创建后控件隐藏、`gesture` 接收事件。默认的 `playerCreate`（`ui !== false`）内部使用同一套界面并自动接入 SDK 自带的交互、手势与独立的倍速／清晰度抽屉。横屏抽屉从右侧滑入，竖屏从底部滑入，关闭后控件保持隐藏；横竖屏共用同一套交互。

对外提供的是界面与动效，不包括逻辑：播放切换、跳转、音量、亮度、倍速、清晰度的设置都用 `PlayerHandle` 的接口完成，
在手势检测层 `elements.gesture` 上自行绑定指针事件，就能写出与自带界面相同的效果。
界面的样式与显隐过渡都写在 SDK 注入的样式表里，用 class 表示状态，使用皮肤节点配合以下 class 就能得到同样的表现：

| class         | 加在哪个元素上                                                        | 含义                                                                                                     |
| ------------- | --------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| `is-hidden`   | 控件层 `elements.controls`                                            | 控件隐藏（创建后默认带）；打开抽屉时需由逻辑同步给 `controls` 加上 `is-hidden`（CSS 不会自动隐藏控件层） |
| `is-seeking`  | 控件层 `elements.controls`                                            | 拖拽跳转状态：保留暗色遮罩、渐变遮罩、加粗进度条与滑块上方合并预览时间，隐藏左下角时间与其余控件         |
| `is-visible`  | 提示条（`volumeHint` / `brightnessHint` / `speedHint`）、`centerPlay` | 这个浮层显示中（创建后默认都不带）                                                                       |
| `is-open`     | 倍速或清晰度抽屉 `speedDrawer` / `qualityDrawer`                      | 对应选择抽屉展开中（滑入 + 淡入过渡；关闭后控件保持隐藏）                                                |
| `is-active`   | 抽屉内的当前选项（`speedDrawerOptions` / `qualityDrawerOptions`）     | 当前选中的倍速或清晰度档位                                                                               |
| `is-disabled` | 清晰度抽屉内无地址的档位按钮（同时设 `option.disabled = true`）       | 不可用清晰度置灰禁用（结合 `player.getQualities()` 判定）                                                |
| `is-playing`  | 播放/暂停按钮 `elements.play` 与 `elements.centerPlay`                | 切换预挂的播放 / 暂停双态 SVG 图标（带 `is-playing` 显示暂停图标，不带显示播放图标）                     |

显示时加上对应的 class，隐藏时去掉，淡入淡出与抽屉滑动过渡由样式表完成；
过渡途中反向切换不需要额外处理，界面会从当前位置与透明度接着走向目标值。

### 最小接入与调用顺序

播放器接入遵循固定 4 步顺序：

1. `init(onResult)` 成功（登录校验完成）；
2. `initPlayerResources([vid, ...])` 提前拉取并缓存视频四档播放地址（`vid` 为 64 位正安全整数，强类型端使用 `long`；不强制 `await`，确保调用 `setDataSource(vid)` 时对应 `vid` 已完成缓存即可）；
3. `playerCreate(box, options, onResult)` 同步拿到句柄后**立即** `on()` / `onError()` 订阅事件（不会漏掉首次 `loadstart`）；
4. **必须等到 `onResult` 回调成功（播放器实例创建完成）之后**，才调用 `setDataSource` / `play` / `seekTo` 等动作接口；
5. **视频是否加载完成**通过 `player.on('loadeddata', cb)`（首帧画面已加载完成）获知，与 `onResult` 职责分开：
    - `onResult`：**播放器实例**创建完成（此时可调用 `setDataSource` / `play` 等接口，尚未加载视频）；
    - `loadeddata`：**视频内容**首帧加载完成（此时画面已就绪，可直接播放或暂停定格在首帧）。

```js
// 0. 提前初始化视频资源（登录完成后调用；失败不写缓存，在 setDataSource 之前完成即可）
TianmaH5SDK.initPlayerResources([vid]).then((prepared) => {
    if (!prepared.ok) console.error(prepared.code, prepared.message)
})

// 1. 创建播放器并立刻订阅事件；设置地址、播放在初始化完成回调里
let player = null
const created = TianmaH5SDK.playerCreate(box, {}, (result) => {
    if (!result.ok) return console.error(result.code, result.message)
    player.setDataSource(vid, TianmaH5SDK.PLAYER_QUALITY.SD)
    player.play()
})
if (!created.ok) return console.error(created.code, created.message)
player = created.data

player.on('ended', (name, container) => {
    // 回调收到两个参数：事件名，以及创建播放器时传入的容器元素
})
player.onError((failure) => {
    // failure: { ok: false, code: -414, message: '...' }
})

// 2. 不再使用时销毁；之后调用任何接口都返回 -403
player.dispose()
```

- `initPlayerResources` 只需在对应 `vid` 调用 `setDataSource` 之前完成缓存即可，可在登录完成后提前发起，无需在创建播放器前阻塞 `await`。

想在播放器继续使用期间不再收某个回调时，调用 `off`，传入事件名和订阅时的**同一个回调函数**；
传入另一个函数取消不了，所以订阅时要把回调函数另外保存一份：

```js
const onEnded = () => console.log('播放结束')
player.on('ended', onEnded)
player.off('ended', onEnded)
```

`off(name, listener)` 必传回调，按函数引用卸载对应订阅；`onError` 的订阅随 `dispose()` 销毁播放器时自动清空。

### 接口清单

句柄的所有接口都同步返回 `SDKResult`，不会抛异常：动作接口返回 `SDKResult<null>`，读取接口返回 `SDKResult<T>`。
动作的结果通过事件回调拿到（如 `on('seeked', ...)`、`on('playing', ...)`），没有单独的结果回调。
**所有时间都是整数毫秒**。

| 分类 | 接口                                                                           | 说明                                                                                                                                                                                                                                                                                                                                                                |
| ---- | ------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 播放 | `play()` / `pause()` / `reset()`                                               | `reset` 清空当前视频源（`getVid()` 归 `0`），保留当前倍速、清晰度以及所有播放器共用的音量与亮度                                                                                                                                                                                                                                                                     |
| 地址 | `setDataSource(vid, quality)` / `getVid()` / `getQuality()` / `getQualities()` | 按 64 位正安全整数 `vid`（`1 ~ 9007199254740991`，强类型端使用 `long`）从缓存设置视频，`vid` 需先由 `initPlayerResources` 缓存，非法时记录错误日志并返回 `-405`；`quality` 可不传，用播放器当前的清晰度（默认高清）；`getVid()` 读取当前视频 `vid`（未设置或 `reset` 后为 `0`）；`getQuality()` 读取当前清晰度；`getQualities()` 返回当前视频有可用地址的清晰度列表 |
| 进度 | `seekTo(positionMs)`                                                           | 跳转，如 `seekTo(30000)` 跳到第 30 秒                                                                                                                                                                                                                                                                                                                               |
| 进度 | `getCurrentPosition()`                                                         | 当前进度，毫秒                                                                                                                                                                                                                                                                                                                                                      |
| 进度 | `getDuration()`                                                                | 总时长，毫秒；未加载时为 `0`                                                                                                                                                                                                                                                                                                                                        |
| 进度 | `getPlayableDuration()`                                                        | 已缓冲到的位置，毫秒                                                                                                                                                                                                                                                                                                                                                |
| 状态 | `getPlayState()`                                                               | `1` 播放、`2` 暂停、`3` 结束                                                                                                                                                                                                                                                                                                                                        |
| 信息 | `getVideoWidth()` / `getVideoHeight()`                                         | 视频宽高（像素）                                                                                                                                                                                                                                                                                                                                                    |
| 信息 | `getBrightness()` / `setBrightness(brightness)`                                | 所有播放器共用的屏幕亮度，`0~100`（按 1 取整）；变化时每个播放器都派发 `brightnesschange` 事件                                                                                                                                                                                                                                                                      |
| 声音 | `getVolume()` / `setVolume(volume)`                                            | 所有播放器共用的系统音量，`0~100`（按 1 取整）；变化时每个播放器都派发 `volumechange` 事件                                                                                                                                                                                                                                                                          |
| 声音 | `setMute(muted)`                                                               | 静音开关；如需读取静音状态，由接入方自行记录                                                                                                                                                                                                                                                                                                                        |
| 倍速 | `setPlaybackRate(rate)` / `getPlaybackRate()`                                  | 设置 / 读取当前倍速，只接受 `PLAYER_PLAYBACK_RATE` 的六档                                                                                                                                                                                                                                                                                                           |
| 尺寸 | `resize(width, height)`                                                        | 播放器宽高，像素                                                                                                                                                                                                                                                                                                                                                    |
| 事件 | `on(name, listener)`                                                           | 订阅播放事件；事件名必须是「事件」一节列出的名字                                                                                                                                                                                                                                                                                                                    |
| 事件 | `off(name, listener)`                                                          | 取消订阅；必传订阅时的同一个回调函数，不传返回 `-405`                                                                                                                                                                                                                                                                                                               |
| 事件 | `onError(listener)`                                                            | 订阅播放出错；回调收到 `{ ok: false, code, message }`                                                                                                                                                                                                                                                                                                               |
| 销毁 | `dispose()`                                                                    | 销毁播放器并释放资源                                                                                                                                                                                                                                                                                                                                                |

> 音量与亮度在所有播放器实例间共用；清晰度与倍速按播放器实例独立维护。

### 倍速

倍速只接受 `PLAYER_PLAYBACK_RATE` 的六档，值就是倍速数值：

| 常量                                     | 倍速         |
| ---------------------------------------- | ------------ |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X2`    | 2 倍         |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X1_5`  | 1.5 倍       |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X1_25` | 1.25 倍      |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X1`    | 1 倍（默认） |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X0_75` | 0.75 倍      |
| `TianmaH5SDK.PLAYER_PLAYBACK_RATE.X0_5`  | 0.5 倍       |

```js
// setPlaybackRate 会同步派发 ratechange，请先订阅事件再调用
player.on('ratechange', () => {
    const current = player.getPlaybackRate()
    if (current.ok) console.log('倍速变为', current.data)
})
player.setPlaybackRate(TianmaH5SDK.PLAYER_PLAYBACK_RATE.X1_5)
player.getPlaybackRate() // { ok: true, data: 1.5 }
```

- 新播放器的倍速是 1 倍速；`setPlaybackRate` 传入六档之外的值返回 `-405`，与当前倍速相同时直接返回成功。
- 倍速变化时立刻派发 `ratechange`，在回调里用 `getPlaybackRate()` 读取新倍速。
- `reset()` 与更换数据源都会保留当前倍速；需要恢复 1 倍速时调用 `setPlaybackRate(PLAYER_PLAYBACK_RATE.X1)`。

### 切换清晰度

切换**同一个视频**的清晰度时，直接调用 `setDataSource(vid, quality)` 即可，当前播放进度、播放状态与倍速会自动保持，新清晰度就绪后平滑切换并派发 `qualitychange`：

```js
// 例：播放中或暂停中直接切到超清（无需调用 reset）
player.setDataSource(vid, TianmaH5SDK.PLAYER_QUALITY.UHD)
```

备注：

- 切换清晰度或切换为**另一个视频**时，传入的 `vid` / `newVid` 均需为 64 位正安全整数（强类型端使用 `long`）且已由 `initPlayerResources` 缓存；参数非法时记录错误日志并返回 `-405`，不影响当前播放。
- 切换为**另一个视频**时，调用 `setDataSource(newVid, quality)` 直接替换数据源并从头加载。
- 需要让**当前视频**从头重新加载时，先调用 `reset()` 再调用 `setDataSource(vid, quality)`。
- 切换清晰度期间若网络异常导致新清晰度加载失败，当前播放会继续保持原清晰度不受中断。

### 预加载与首帧就绪

预加载由创建参数 `preload` 控制；只调用 `setDataSource` 时播放器按 `preload` 加载数据：

| `preload`        | 表现（设置地址后未调用 `play`）  |
| ---------------- | -------------------------------- |
| `'auto'`（默认） | 持续缓冲整段视频数据             |
| `'metadata'`     | 加载元数据与开头少量数据         |
| `'none'`         | 延迟到调用 `play()` 时再开始加载 |

**推荐的预加载首帧写法**：提前隐藏容器（如 `opacity: 0; pointer-events: none`），创建播放器时使用 `{ preload: 'auto' }`，在 `onResult` 回调（播放器实例创建完成）里调用 `setDataSource(vid)`，监听 `loadeddata`（视频首帧加载完成）确认首帧已解码就绪；需要展示播放时显示容器并调用 `play()` 即可直接出画：

```js
// 1. 提前缓存下一段视频的 vid，创建播放器后在 onResult 里只 setDataSource
//    注：调用 nextPlayer.setDataSource 之前，必须确保 TianmaH5SDK.initPlayerResources([nextVid]) 已成功完成
TianmaH5SDK.initPlayerResources([nextVid])

let nextPlayer = null
let firstFrameReady = false
const created = TianmaH5SDK.playerCreate(
    nextBox,
    { preload: 'auto' },
    (result) => {
        if (!result.ok) return
        nextPlayer.setDataSource(nextVid, TianmaH5SDK.PLAYER_QUALITY.SHD)
    },
)
if (created.ok) {
    nextPlayer = created.data
    const onFirstFrame = () => {
        nextPlayer.off('loadeddata', onFirstFrame)
        firstFrameReady = true
    }
    nextPlayer.on('loadeddata', onFirstFrame)
}

// 2. 需要切到下一段视频时，显示容器并调用 nextPlayer.play()
```

- `setDataSource` 需在 `playerCreate` 的 `onResult` 成功回调（播放器实例创建完成）之后调用，且调用前必须确保对应 `vid` 的 `initPlayerResources` 已成功返回。

### 事件

**回调收到两个参数：事件名、创建播放器时传入的容器元素。** 两者都是已有的值，事件触发时不会新建对象。
需要当前进度、时长、音量等数值时，在回调里调用句柄的读取接口，例如 `player.getCurrentPosition()`。
同一段处理逻辑订阅了多个事件或多个播放器时，靠这两个参数区分来源：

```js
const onState = (name, container) => {
    console.log(container.id, name)
}
player.on('play', onState)
player.on('pause', onState)
```

`on(name, listener)` 可以订阅以下事件，分两类：

- **播放与加载类**（19 个）：`loadstart`、`loadedmetadata`、`loadeddata`、`canplay`、`canplaythrough`、
  `play`、`playing`、`pause`、`ended`、`timeupdate`、`progress`、`seeking`、`seeked`、`waiting`、`stalled`、`durationchange`、
  `suspend`、`abort`、`emptied`。
- **设置、UI 与生命周期类**（8 个）：

| 事件               | 何时触发                                               | 读取数值            |
| ------------------ | ------------------------------------------------------ | ------------------- |
| `volumechange`     | 系统音量变化；每个播放器各收到一次                     | `getVolume()`       |
| `ratechange`       | 该播放器的倍速变化                                     | `getPlaybackRate()` |
| `qualitychange`    | 该播放器的清晰度变化（`setDataSource` 传入不同清晰度） | `getQuality()`      |
| `brightnesschange` | 屏幕亮度变化；每个播放器各收到一次                     | `getBrightness()`   |
| `backclick`        | 自有 UI「返回」按钮被点击                              | —                   |
| `storylineclick`   | 自有 UI「故事线」按钮被点击                            | —                   |
| `nextclick`        | 自有 UI「下一章」按钮被点击                            | —                   |
| `dispose`          | 调用 `dispose()` 开始销毁时同步触发                    | —                   |

同一次设置变化只会收到一次通知。播放器的播放状态通过 `play`、`pause`、`ended` 三个事件获知。

- 注册和取消的写法：`on(name, listener)` 订阅，`off(name, listener)` 取消，取消时要传入订阅时的同一个回调函数。
- 三个订阅接口（`on` / `off` / `onError`）都同步返回 `SDKResult<null>`：事件名不在列表里、回调不是函数时返回 `-405`；
  播放器已销毁时返回 `-403`。订阅成功时回调才会在事件触发时被调用。
- 同一个回调对同一个事件重复订阅只生效一次。
- 多个播放器时，在哪个播放器上订阅就只收到那个播放器的事件。
- 播放出错通过 `onError` 通知：回调收到 `{ ok: false, code, message }`，`code` 见错误码表的 `-411` ~ `-417`（未映射归 `-410`）。
  出错时 SDK 自动写错误日志，并按订阅顺序分发给已注册的 `onError` 回调。
- `dispose` 事件在调用 `dispose()` 时同步触发，表示开始销毁；回调执行期间句柄已进入销毁态，之后接口返回 `-403`。

### 使用限制

- 播放器使用浏览器原生的播放能力，视频格式需为 H.264 编码的 MP4。
- 视频资源先通过 `initPlayerResources(vids)` 缓存，`setDataSource(vid, quality?)` 接受正安全整数 `vid`（64 位整型，`1 ~ 9007199254740991`）与 `PLAYER_QUALITY` 清晰度枚举。
- 需要单次监听时，在回调里调用 `off(name, listener)` 取消订阅。

## 错误码

| code                      | 含义                                                                                                                   |
| ------------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| `-1` / `-2` / `-3` / `-4` | 网络错误 / 超时 / HTTP 错误 / 协议错误                                                                                 |
| `-101` / `-102`           | 宿主桥不可用 / 桥返回非法（含启动参数缺 token）                                                                        |
| `-111`                    | 玩法场景事件名非法、`params` 不是对象或无法序列化为 JSON                                                               |
| `-112`                    | `updateSplashProgress` 的 `progress` 不是 `0~100` 的数字                                                               |
| `-113`                    | 宿主事件监听 `on*Listener` / `off*Listener` 传入了非函数的 `callback`                                                  |
| `-201`                    | 文件路径非法                                                                                                           |
| `-202`                    | 云端文件不存在或尚未通过 SDK 上传                                                                                      |
| `-203`                    | 文件服务未就绪                                                                                                         |
| `-204`                    | 上传未知错误                                                                                                           |
| `-205`                    | 文件服务响应异常                                                                                                       |
| `-206`                    | 文件上传凭证缺失                                                                                                       |
| `-207`                    | 文件上传失败（含服务端拒绝：大小、MIME 等，错误信息带服务端返回内容）                                                  |
| `-209`                    | 文件后缀不支持（没有后缀或不在上传白名单）                                                                             |
| `-210`                    | 本地路径非法                                                                                                           |
| `-211`                    | 本地文件/目录不存在                                                                                                    |
| `-212`                    | 本地写入失败                                                                                                           |
| `-213`                    | 本地存储不可用（IndexedDB 不存在、被拒绝或打开失败，具体见 message）                                                   |
| `-214`                    | 文件内容为空（上传或本地写入）                                                                                         |
| `-301`                    | 商品不存在                                                                                                             |
| `-302`                    | 已有购买或充值流程进行中                                                                                               |
| `-304`                    | 用户取消                                                                                                               |
| `-305`                    | 一次性商品或复合礼包已购                                                                                               |
| `-306`                    | 档位未就绪                                                                                                             |
| `-307`                    | 兑换未知异常                                                                                                           |
| `-308`                    | 订单校验失败                                                                                                           |
| `-309`                    | 下单未知异常                                                                                                           |
| `-310`                    | 购买未知异常                                                                                                           |
| `-402`                    | 没有引入播放器模块 `tianma-player.js`，或创建时工厂未返回实例                                                          |
| `-403`                    | 播放器已销毁                                                                                                           |
| `-404`                    | 播放器容器不存在                                                                                                       |
| `-405`                    | 播放器数据源或参数非法（`vid` 非正安全整数或未初始化缓存、清晰度不在 1~4、对应清晰度无视频地址、跳转位置或倍速不合法） |
| `-410`                    | 播放器返回了未归类的播放错误码                                                                                         |
| `-411` ~ `-417`           | 播放出错：播放被中止 / 网络错误 / 解码失败或格式不支持 / 无法加载 / 视频已加密 / 其他播放错误                          |
| `-999`                    | 未分类错误                                                                                                             |
| 正数                      | 服务端业务码，原样透传                                                                                                 |

服务端返回的 `code` + `message` 优先原样透出；只有无法分类的异常才使用本地兜底码。
