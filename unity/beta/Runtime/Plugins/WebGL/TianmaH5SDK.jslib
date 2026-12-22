mergeInto(LibraryManager.library, {
  /**
   * 契约头：C# 与 jslib 共享的显式约定，改动需同步 C# 与规格。
   *
   * 入口模板（每个入口只属于一类，函数体内只调用一个通道 helper）：
   * - sync           H5 侧同步接口，`return syncCall(fallback, task)`；task 返回完整 SDKResult，
   *                  胶水层按 ok 取 data（boolean→0/1、null→void、number/string 原样），
   *                  失败返回 fallback 并经 requestId=0 的统一错误出口上报（老接口兼容）
   *                  void 接口用单参 `syncCall(task)`
   * - control        控制类，`freeDownloadBuffer` 是唯一 `_free` 调用点
   * - async-json     H5 侧返回 Promise 的接口，结果为 SDKResult JSON，`tianmaPromise(requestId, function (sdk) {...})`
   * - async-callback 回调式（init），`tianmaCallback(requestId, task)`
   * - async-bytes    结果 Blob，`tianmaBlobPromise(requestId, function (sdk) {...})`
   * 入口体内不得出现 envReady / try / catch / new Promise；async 入口顶层不 return。
   *
   * 三态载荷（统一 `requestId|结果`）：
   * - 普通结果：SDKResult JSON
   * - 字节成功：`ptr|length`
   * - 字节失败：`e|code|ptr|message`
   *
   * 所有权不变量：
   * - 分配者 jslib：只在 `$sendBlobResult` 内 `_malloc`，且只有 blob.size > 0 才分配（空文件 ptr=0 不分配）
   * - 释放者 C#：`FreeDownloadBuffer` 决定何时释放；jslib `freeDownloadBuffer` 是唯一 `_free` 调用点，只由 C# 调用
   * - 投递失败（unityInstance 缺失 / SendMessage 抛错）：只 console.error，不释放，泄漏按协议接受
   */

  // ===== 1. 环境与指针 helper =====

  /** 环境门禁：逐项检查运行环境，返回缺失项描述；空串表示就绪 */
  $missingEnv: function () {
    if (typeof window === 'undefined') return 'window 缺失';
    if (!window.H5NativeBridge) return 'window.H5NativeBridge 缺失';
    if (!window.TianmaH5SDK) return 'window.TianmaH5SDK 缺失';
    if (!window.unityInstance) return 'window.unityInstance 缺失';
    if (typeof window.unityInstance.SendMessage !== 'function') {
      return 'window.unityInstance.SendMessage 不可用';
    }
    return '';
  },

  /** C 字符串指针转 JS 字符串；空指针或越界返回空串，交给 SDK 按非法路径 / 参数拒绝 */
  $cString: function (ptr) {
    if (!ptr || ptr < 0 || ptr >= HEAPU8.length) return '';
    return UTF8ToString(ptr, HEAPU8.length - ptr);
  },

  /** 取 WASM 内存区间；空文件只允许 0/0，其余只做地址边界校验 */
  $heapView: function (ptr, length) {
    // ptr/length 必须同时为 0 或同时非 0，避免把 0 当合法地址或漏判长度
    if (
      ptr < 0 ||
      length < 0 ||
      (ptr === 0) !== (length === 0) ||
      ptr + length > HEAPU8.length
    ) {
      throw new Error('WASM 内存地址非法');
    }
    return HEAPU8.subarray(ptr, ptr + length);
  },

  // ===== 2. sync 入口 =====

  /** 返回宿主注入的 gameId；未就绪或异常返回 -1 */
  getGameId: function () {
    return syncCall(-1, function (sdk) {
      return sdk.getGameId();
    });
  },

  getUid: function () {
    return syncCall(-1, function (sdk) {
      return sdk.getUid();
    });
  },

  isOnlyBuyOnce: function (productJson) {
    return syncCall(0, function (sdk) {
      return sdk.isOnlyBuyOnce(JSON.parse(cString(productJson)));
    });
  },

  // SDKResult<null>：C# 返回 void，单参 syncCall 没有 fallback 返回值
  updateSplashProgress: function (progress) {
    return syncCall(function (sdk) {
      return sdk.updateSplashProgress(progress);
    });
  },

  trackEvent: function (eventName, paramsJson) {
    return syncCall(function (sdk) {
      return sdk.trackEvent(cString(eventName), JSON.parse(cString(paramsJson)));
    });
  },

  openPostGameRecommend: function () {
    return syncCall(function (sdk) {
      return sdk.openPostGameRecommend();
    });
  },

  onPostGameReplayListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.onPostGameReplayListener(forwarder('postGameReplay'));
    });
  },

  offPostGameReplayListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.offPostGameReplayListener(forwarder('postGameReplay'));
    });
  },

  onPostGameStoryTreeListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.onPostGameStoryTreeListener(forwarder('postGameStoryTree'));
    });
  },

  offPostGameStoryTreeListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.offPostGameStoryTreeListener(forwarder('postGameStoryTree'));
    });
  },

  onTrialPausedListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.onTrialPausedListener(forwarder('trialPaused'));
    });
  },

  offTrialPausedListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.offTrialPausedListener(forwarder('trialPaused'));
    });
  },

  onTrialResumedListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.onTrialResumedListener(forwarder('trialResumed'));
    });
  },

  offTrialResumedListener: function () {
    return syncCall(function (sdk, forwarder) {
      return sdk.offTrialResumedListener(forwarder('trialResumed'));
    });
  },

  // ===== 3. control 入口 =====

  /** C# 调用：释放下载缓冲。ptr 的归属与生命周期由 C# 决定 */
  freeDownloadBuffer: function (ptr) {
    if (ptr <= 0 || ptr >= HEAPU8.length) return;
    try {
      _free(ptr);
    } catch (error) {
      console.error('[TianmaH5SDK] freeDownloadBuffer failed:', error);
    }
  },

  // ===== 4. async-json 入口 =====

  initPlayerResources: function (vidsJson, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.initPlayerResources(JSON.parse(cString(vidsJson) || '[]'));
    });
  },

  getProducts: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getProducts();
    });
  },

  getExchangeCoins: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getExchangeCoins();
    });
  },

  getBalance: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getBalance();
    });
  },

  getPurchaseCounts: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getPurchaseCounts();
    });
  },

  isAlreadyBought: function (productId, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.isAlreadyBought(cString(productId));
    });
  },

  exchangeCoin: function (coinId, count, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.exchangeCoin(coinId, count);
    });
  },

  buyGoods: function (goodsId, count, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.buyGoods(goodsId, count);
    });
  },

  getPayOrderStatus: function (orderId, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getPayOrderStatus(orderId);
    });
  },

  // H5 对外 openCharge 无参数；金额由 H5 桥内部固定传 0
  openCharge: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.openCharge();
    });
  },

  payProduct: function (productId, name, image, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.payProduct(
        cString(productId),
        cString(name),
        cString(image)
      );
    });
  },

  uploadFromMemory: function (content, length, relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      var blob = new Blob([heapView(content, length)]);
      return sdk.uploadFromMemory(blob, cString(relativePath));
    });
  },

  uploadFromLocal: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.uploadFromLocal(cString(relativePath));
    });
  },

  downloadToLocal: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.downloadToLocal(cString(relativePath));
    });
  },

  hasUploaded: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.hasUploaded(cString(relativePath));
    });
  },

  removeUploadedFile: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.removeUploadedFile(cString(relativePath));
    });
  },

  removeLocal: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.removeLocal(cString(relativePath));
    });
  },

  writeLocal: function (content, length, relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      var blob = new Blob([heapView(content, length)]);
      return sdk.writeLocal(cString(relativePath), blob);
    });
  },

  hasLocal: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.hasLocal(cString(relativePath));
    });
  },

  createFolder: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.createFolder(cString(relativePath));
    });
  },

  removeFolder: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.removeFolder(cString(relativePath));
    });
  },

  getFolder: function (relativePath, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return sdk.getFolder(cString(relativePath));
    });
  },

  // ===== 5. async-callback 入口 =====

  init: function (requestId) {
    tianmaCallback(requestId, function (sdk, resolve) {
      sdk.init(resolve);
    });
  },

  // ===== 6. async-bytes 入口 =====

  downloadToMemory: function (relativePath, requestId) {
    tianmaBlobPromise(requestId, function (sdk) {
      return sdk.downloadToMemory(cString(relativePath));
    });
  },

  readLocal: function (relativePath, requestId) {
    tianmaBlobPromise(requestId, function (sdk) {
      return sdk.readLocal(cString(relativePath));
    });
  },

  // ===== 7. 通道与回传 helper =====

  /** 异步接口（结果 JSON）：就绪检查、异常与 Promise 结果都在这里回传 */
  $tianmaPromise: function (requestId, task) {
    if (!envReady(requestId, sendBridgeError)) return;
    try {
      Promise.resolve(task(window.TianmaH5SDK))
        .then(function (result) {
          sendResult(requestId, result);
        })
        .catch(function (error) {
          sendBridgeError(requestId, error);
        });
    } catch (error) {
      failAsync(sendBridgeError, requestId, error);
    }
  },

  /** 回调式接口（init）：把 callback 包成 Promise 后走 JSON 通道 */
  $tianmaCallback: function (requestId, task) {
    tianmaPromise(requestId, function (sdk) {
      return new Promise(function (resolve) {
        task(sdk, resolve);
      });
    });
  },

  /** 字节接口（结果 Blob）：就绪检查、异常与 Promise 结果都走字节通道 */
  $tianmaBlobPromise: function (requestId, task) {
    if (!envReady(requestId, sendBlobFailure)) return;
    try {
      Promise.resolve(task(window.TianmaH5SDK))
        .then(function (result) {
          sendBlobResult(requestId, result);
        })
        .catch(function (error) {
          sendBlobFailure(requestId, error);
        });
    } catch (error) {
      failAsync(sendBlobFailure, requestId, error);
    }
  },

  /** 环境就绪门禁：未就绪时异步回具体缺失项并返回 false */
  $envReady: function (requestId, sendError) {
    var missing = missingEnv();
    if (!missing) return true;
    failAsync(sendError, requestId, new Error(missing));
    return false;
  },

  /** 异步派发错误，保证回调不在 native 调用栈内执行 */
  $failAsync: function (sendError, requestId, error) {
    Promise.resolve().then(function () {
      sendError(requestId, error);
    });
  },

  /** 桥 / SDK 未就绪或调用异常时的统一文案 */
  $bridgeErrorMessage: function (error) {
    return error && error.message ? String(error.message) : 'SDK 桥不可用';
  },

  /**
   * 普通接口错误：`{ ok: false, code: -101, message }` 回给该次调用。
   *
   * `error` 可为 undefined；同步 getter 等没有归属的调用 `requestId` 传 `0`，
   * 由 C# 交给 `Init` 注册的全局错误回调。
   */
  $sendBridgeError: function (requestId, error) {
    sendResult(requestId, {
      ok: false,
      code: -101,
      message: bridgeErrorMessage(error),
    });
  },

  /** 字节接口异常：统一转 -101、ptr=0 的紧凑错误 */
  $sendBlobFailure: function (requestId, error) {
    sendBlobError(requestId, -101, 0, bridgeErrorMessage(error));
  },

  /** 字节通道错误编码：`e|code|ptr|message`；ptr 交回 C# 统一释放 */
  $sendBlobError: function (requestId, code, ptr, message) {
    sendResultText(requestId, 'e|' + code + '|' + ptr + '|' + message);
  },

  /** 对象结果：JSON 化后回传 */
  $sendResult: function (requestId, result) {
    sendResultText(requestId, JSON.stringify(result));
  },

  /**
   * JS → C# 的唯一回传出口：`requestId|结果` 交给接收器的 `OnResult`。
   *
   * requestId 是纯数字，C# 按第一个 `|` 切分，结果里出现 `|` 不受影响；
   * 依赖 Unity 模板暴露的 `window.unityInstance`，缺失或 SendMessage 失败时
   * 记录 console.error 并返回 false，由调用方决定是否回收资源。
   */
  $sendResultText: function (requestId, text) {
    if (!window.unityInstance) {
      console.error(
        '[TianmaH5SDK] window.unityInstance 缺失，结果丢弃 requestId=' +
          requestId,
      );
      return false;
    }
    try {
      window.unityInstance.SendMessage(
        'TianmaH5SDKReceiver',
        'OnResult',
        requestId + '|' + text,
      );
      return true;
    } catch (error) {
      console.error(
        '[TianmaH5SDK] SendMessage failed requestId=' + requestId + ':',
        error,
      );
      return false;
    }
  },

  /**
   * 同步接口：task 返回完整 SDKResult，这里解析 ok 并映射 C# 返回类型。
   *
   * fallback 与 C# 返回类型一致（int / bool 的 0/1 / string / undefined）；
   * void 接口用单参形式 `syncCall(task)`，兼容旧的 `syncCall(fallback, task)`。
   * 失败时同步返回 fallback，并经 requestId=0 的统一错误出口异步上报完整 SDKResult。
   */
  $syncCall: function (fallback, task) {
    if (typeof fallback === 'function') {
      task = fallback;
      fallback = undefined;
    }
    if (!envReady(0, sendBridgeError)) return fallback;
    try {
      var forwarder =
        syncCall._fn ||
        (syncCall._fn = function (eventName) {
          var forwarders = syncCall._f || (syncCall._f = {});
          return (
            forwarders[eventName] ||
            (forwarders[eventName] = function () {
              sendResultText(0, 'event:' + eventName);
            })
          );
        });
      var result = task(window.TianmaH5SDK, forwarder);
      if (!result || typeof result.ok !== 'boolean') {
        failAsync(sendBridgeError, 0, new Error('同步接口返回非法结果'));
        return fallback;
      }
      if (!result.ok) {
        failAsync(sendResult, 0, result);
        return fallback;
      }
      if (fallback === undefined) return undefined;
      if (typeof result.data === 'boolean') return result.data ? 1 : 0;
      return result.data === null || result.data === undefined
        ? fallback
        : result.data;
    } catch (error) {
      failAsync(sendBridgeError, 0, error);
      return fallback;
    }
  },

  /** 分块把 Blob 写进 WASM 堆，避免整块 ArrayBuffer 拷贝 */
  $writeBlobToHeap: function (blob, ptr) {
    var size = blob.size;
    if (size === 0) return Promise.resolve();
    if (ptr < 0 || ptr + size > HEAPU8.length) {
      return Promise.reject(new Error('WASM 堆空间不足'));
    }
    if (typeof blob.stream !== 'function') {
      return blob.arrayBuffer().then(function (buffer) {
        // 回退路径同样校验实际长度，避免偏短时按声明大小回传
        if (buffer.byteLength !== size) {
          throw new Error('Blob 数据长度与声明大小不一致');
        }
        HEAPU8.set(new Uint8Array(buffer), ptr);
      });
    }
    var reader = blob.stream().getReader();
    var offset = ptr;
    function pump() {
      return reader.read().then(function (chunk) {
        if (chunk.done) {
          // 流提前结束：按声明大小回传会让 C# 读到未初始化内存
          if (offset !== ptr + size) {
            throw new Error('Blob 数据不足声明大小');
          }
          return;
        }
        if (offset + chunk.value.length > ptr + size) {
          throw new Error('Blob 数据超出声明大小');
        }
        HEAPU8.set(chunk.value, offset);
        offset += chunk.value.length;
        return pump();
      });
    }
    return pump();
  },

  /** 字节结果：Blob 写入 WASM 堆并回传 `ptr|length`，内部失败转 `e|code|ptr|message` */
  $sendBlobResult: function (requestId, result) {
    if (!result || !result.ok) {
      sendBlobError(
        requestId,
        result && typeof result.code === 'number' ? result.code : -999,
        0,
        result && result.message ? result.message : '下载失败',
      );
      return;
    }
    var blob = result.data;
    if (!blob || typeof blob.arrayBuffer !== 'function') {
      sendBlobError(requestId, -999, 0, '文件数据非法');
      return;
    }
    var ptr = 0;
    try {
      if (blob.size > 0) {
        // `_malloc` 由 __deps 的 'malloc' 链接，契约保证可用
        ptr = _malloc(blob.size);
        if (!ptr) throw new Error('WASM malloc 失败');
      }
    } catch (error) {
      sendBlobError(requestId, -101, ptr, bridgeErrorMessage(error));
      return;
    }
    // 堆只由 C# 释放：写堆失败时把 ptr 放进错误载荷交回 C# 统一处理
    try {
      writeBlobToHeap(blob, ptr).then(
        function () {
          // 投递失败只记录错误；堆地址仍归 C#，泄漏按协议接受
          if (!sendResultText(requestId, ptr + '|' + blob.size)) {
            console.error(
              '[TianmaH5SDK] 字节结果投递失败，堆地址未回收:',
              ptr,
            );
          }
        },
        function (error) {
          sendBlobError(requestId, -101, ptr, bridgeErrorMessage(error));
        },
      );
    } catch (error) {
      // writeBlobToHeap 同步抛错（如 blob.stream() 不可用）也把 ptr 交回 C#
      sendBlobError(requestId, -101, ptr, bridgeErrorMessage(error));
    }
  },

  getGameId__deps: ['$syncCall'],
  getUid__deps: ['$syncCall'],
  isOnlyBuyOnce__deps: ['$cString', '$syncCall'],
  updateSplashProgress__deps: ['$syncCall'],
  trackEvent__deps: ['$cString', '$syncCall'],
  openPostGameRecommend__deps: ['$syncCall'],
  onPostGameReplayListener__deps: ['$syncCall'],
  offPostGameReplayListener__deps: ['$syncCall'],
  onPostGameStoryTreeListener__deps: ['$syncCall'],
  offPostGameStoryTreeListener__deps: ['$syncCall'],
  onTrialPausedListener__deps: ['$syncCall'],
  offTrialPausedListener__deps: ['$syncCall'],
  onTrialResumedListener__deps: ['$syncCall'],
  offTrialResumedListener__deps: ['$syncCall'],
  freeDownloadBuffer__deps: ['free'],
  initPlayerResources__deps: ['$cString', '$tianmaPromise'],
  getProducts__deps: ['$tianmaPromise'],
  getExchangeCoins__deps: ['$tianmaPromise'],
  getBalance__deps: ['$tianmaPromise'],
  getPurchaseCounts__deps: ['$tianmaPromise'],
  isAlreadyBought__deps: ['$cString', '$tianmaPromise'],
  exchangeCoin__deps: ['$tianmaPromise'],
  buyGoods__deps: ['$tianmaPromise'],
  getPayOrderStatus__deps: ['$tianmaPromise'],
  openCharge__deps: ['$tianmaPromise'],
  payProduct__deps: ['$cString', '$tianmaPromise'],
  uploadFromMemory__deps: ['$cString', '$heapView', '$tianmaPromise'],
  uploadFromLocal__deps: ['$cString', '$tianmaPromise'],
  downloadToLocal__deps: ['$cString', '$tianmaPromise'],
  hasUploaded__deps: ['$cString', '$tianmaPromise'],
  removeUploadedFile__deps: ['$cString', '$tianmaPromise'],
  removeLocal__deps: ['$cString', '$tianmaPromise'],
  writeLocal__deps: ['$cString', '$heapView', '$tianmaPromise'],
  hasLocal__deps: ['$cString', '$tianmaPromise'],
  createFolder__deps: ['$cString', '$tianmaPromise'],
  removeFolder__deps: ['$cString', '$tianmaPromise'],
  getFolder__deps: ['$cString', '$tianmaPromise'],
  init__deps: ['$tianmaCallback'],
  downloadToMemory__deps: ['$cString', '$tianmaBlobPromise'],
  readLocal__deps: ['$cString', '$tianmaBlobPromise'],
  $sendResult__deps: ['$sendResultText'],
  $sendBridgeError__deps: ['$sendResult', '$bridgeErrorMessage'],
  $sendBlobFailure__deps: ['$sendBlobError', '$bridgeErrorMessage'],
  $sendBlobError__deps: ['$sendResultText'],
  $envReady__deps: ['$missingEnv', '$failAsync'],
  $syncCall__deps: ['$envReady', '$failAsync', '$sendBridgeError', '$sendResult', '$sendResultText'],
  $sendBlobResult__deps: ['$sendBlobError', '$sendResultText', '$bridgeErrorMessage', '$writeBlobToHeap', 'malloc'],
  $tianmaPromise__deps: ['$envReady', '$failAsync', '$sendResult', '$sendBridgeError'],
  $tianmaCallback__deps: ['$tianmaPromise'],
  $tianmaBlobPromise__deps: ['$envReady', '$failAsync', '$sendBlobResult', '$sendBlobFailure'],

});
