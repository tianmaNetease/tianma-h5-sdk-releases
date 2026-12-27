# 更新记录

## v1.0.3-beta.7

- 补充商城接入提示：一次性限购单品与复合礼包（整体限购一次）购买后不可重复购买，上层需通过 `isOnlyBuyOnce`、`isAlreadyBought` / `getPurchaseCounts` 判断并展示已购状态、避免再次发起购买；作品币不足时由 App 自动使用金马尼 1:1 兑换补足，仍不足会提示玩家充值
- 补充启动加载提示：10 秒内未收到 `updateSplashProgress` 上报将触发卡死兜底逻辑，强制解除上层 loading 遮罩
- 详见 `SDK.md`「初始化」与「商城」章节

## v1.0.3-beta.6

- **[API 变动] 支付链路下沉至宿主原生实现**：`payProduct(productId, overrideProductName?, image?)` 改为直接拉起宿主原生支付页，返回本次购买的商品及已购买个数（`MallPurchaseCounts`），`overrideProductName` 与 `image` 支持可选传参；需配套新版 App 使用
- **[API 变动] 精简商城接口与数据结构**：移除 `getExchangeCoins`、`exchangeCoin`、`buyGoods`、`getPayOrderStatus`、`openCharge` 接口，以及 `ExchangeCoinConfig`、`MallExchangeResult`、`MallPayOrderStatus` 类型，保留 `getProducts`、`getBalance`、`getPurchaseCounts`、`isAlreadyBought`、`isOnlyBuyOnce`、`payProduct`
- 移除 SDK 内置购买页与购买执行遮罩；用户主动关闭支付页（`-314`）不弹出购买失败提示，买断试玩期（`-311`）与扫码预览模式（`-315`）按失败码透传返回
- Unity 胶水层（`.jslib` / C# 门面 / `MallModels.cs`）同步精简商城接口与模型
- 详见 `SDK.md`「商城」章节

## v1.0.3-beta.5

- 补充视频资源的vid参数错误提示, vid资源需要用64位整形来储存
- 优化播放器动效

## v1.0.3-beta.4

- 播放库引入方式兼容AMD / CommonJS 环境的工程

## v1.0.3-beta.3

- 扫码试玩校验优化
- 修复iOS端视频播放1x速切换时的卡帧问题

## v1.0.3-beta.2

- 修复Andoird侧视频前后台切换时画面未刷新的问题

## v1.0.3-beta.1

- 播放器布局与Icon调整
- **[API 变动] 优化播放器清晰度无缝切换**：**同视频切清晰度**无需再手动 `reset()` 与恢复进度/播放态，直接调用 `player.setDataSource(vid, quality)` 即可自动同步播放进度、播放状态与倍速；**切换新视频**使用 `reset()` + `player.setDataSource(newVid, quality)`；**从头播放**请用 `seekTo(0)`，详见 `SDK.md`「切换清晰度」章节

## v1.0.2-beta.3

- 修复了音量条控制在ios侧无效的问题

## v1.0.2-beta.2

- 新增天马播放器：播放器模块、横竖屏UI+动效
- 支持多码率在线视频，转码后提供流畅 / 标清 / 高清 / 超清四档清晰度
- 新增玩法场景埋点上报
- 新增启动页进度更新
- 新增局后推荐与宿主事件监听（重玩 / 故事树 / 试玩暂停与恢复）
- 购买流程优化，减少一次请求往返
- 统一使用系统字体
- Unity 胶水层同步新增接口

## v1.0.2-beta.1

- 新增扫码预览模式

## v1.0.1-beta.1

- 正式发布

## v1.0.0-beta.1

- 初始发布
