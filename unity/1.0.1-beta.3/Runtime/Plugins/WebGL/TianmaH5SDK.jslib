mergeInto(LibraryManager.library, {
  /** 内部就绪判断：宿主桥与 SDK 都必须存在 */
  $isReady: function () {
    return (
      typeof window !== 'undefined' &&
      Boolean(window.H5NativeBridge) &&
      Boolean(window.TianmaH5SDK)
    );
  },

  /** C 字符串指针转 JS 字符串；空指针或越界返回空串，交给 SDK 按非法路径 / 参数拒绝 */
  $cString: function (ptr) {
    if (!ptr || !Number.isInteger(ptr) || ptr < 0 || ptr >= HEAPU8.length) {
      return '';
    }
    return UTF8ToString(ptr, HEAPU8.length - ptr);
  },

  /** 取 WASM 内存区间；非整数或越界直接抛错，由调用方的 try / Promise 兜住 */
  $heapView: function (ptr, length) {
    if (
      !Number.isInteger(ptr) ||
      !Number.isInteger(length) ||
      ptr < 0 ||
      length < 0 ||
      ptr + length > HEAPU8.length
    ) {
      throw new Error('WASM 内存地址非法');
    }
    return HEAPU8.subarray(ptr, ptr + length);
  },

  // 同步 getter：直接返回值，不经过 requestId

  /** 返回宿主注入的 gameId；未就绪或异常返回 -1 */
  getGameId: function () {
    return syncCall(-1, function (sdk) {
      var result = sdk.getGameId();
      return result && result.ok ? result.data : -1;
    });
  },

  getUid: function () {
    return syncCall(-1, function (sdk) {
      var result = sdk.getUid();
      return result && result.ok ? result.data : -1;
    });
  },

  isOnlyBuyOnce: function (productJson) {
    return syncCall(0, function (sdk) {
      var result = sdk.isOnlyBuyOnce(JSON.parse(cString(productJson)));
      return result && result.ok && result.data ? 1 : 0;
    });
  },

  /** C# 复制完下载缓冲后释放 H5 堆内存 */
  freeDownloadBuffer: function (ptr) {
    try {
      if (!Number.isInteger(ptr) || ptr <= 0 || ptr >= HEAPU8.length) return;
      _free(ptr);
    } catch (error) {
      console.warn('[TianmaH5SDK] freeDownloadBuffer failed:', error);
    }
  },

  // 异步接口：结果通过 requestId 回传给 C#

  init: function (requestId) {
    tianmaPromise(requestId, function (sdk) {
      return new Promise(function (resolve) {
        sdk.init(resolve);
      });
    });
  },

  recordPlay: function (procedureId, procedureName, requestId) {
    tianmaPromise(requestId, function (sdk) {
      return new Promise(function (resolve) {
        sdk.recordPlay(procedureId, cString(procedureName), resolve);
      });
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
        cString(image),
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

  downloadToMemory: function (relativePath, requestId) {
    tianmaBlobPromise(requestId, function (sdk) {
      return sdk.downloadToMemory(cString(relativePath));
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

  readLocal: function (relativePath, requestId) {
    tianmaBlobPromise(requestId, function (sdk) {
      return sdk.readLocal(cString(relativePath));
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

  /** 字节接口（结果 Blob）：就绪检查、异常与 Promise 结果都走字节通道 */
  $tianmaBlobPromise: function (requestId, task) {
    if (!envReady(requestId, sendBlobError)) return;
    try {
      Promise.resolve(task(window.TianmaH5SDK))
        .then(function (result) {
          sendBlobResult(requestId, result);
        })
        .catch(function (error) {
          sendBlobError(requestId, error);
        });
    } catch (error) {
      failAsync(sendBlobError, requestId, error);
    }
  },

  /** 环境就绪门禁：未就绪时异步回错误并返回 false */
  $envReady: function (requestId, sendError) {
    if (isReady()) return true;
    failAsync(sendError, requestId, undefined);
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
   * 由 C# 触发 `OnSDKBridgeError`。
   */
  $sendBridgeError: function (requestId, error) {
    sendResult(requestId, {
      ok: false,
      code: -101,
      message: bridgeErrorMessage(error),
    });
  },

  /** 字节接口错误：`e|-101|message` 紧凑文本，C# 不解析 JSON */
  $sendBlobError: function (requestId, error) {
    sendMemoryError(requestId, -101, bridgeErrorMessage(error));
  },

  /** 字节通道错误：`e|code|message` 紧凑文本，C# 不解析 JSON */
  $sendMemoryError: function (requestId, code, message) {
    sendResultText(requestId, 'e|' + code + '|' + message);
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
   * 打 warn 并返回 false，由调用方决定是否回收资源。
   */
  $sendResultText: function (requestId, text) {
    if (!window.unityInstance) {
      console.warn('[TianmaH5SDK] window.unityInstance 缺失，结果丢弃');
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
      console.warn('[TianmaH5SDK] SendMessage failed:', error);
      return false;
    }
  },

  /** 同步 getter：未就绪或异常时异步回全局错误并返回 fallback */
  $syncCall: function (fallback, task) {
    if (!envReady(0, sendBridgeError)) return fallback;
    try {
      return task(window.TianmaH5SDK);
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
        HEAPU8.set(new Uint8Array(buffer), ptr);
      });
    }
    var reader = blob.stream().getReader();
    var offset = ptr;
    function pump() {
      return reader.read().then(function (chunk) {
        if (chunk.done) return;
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

  /** 字节结果：Blob 写入 WASM 堆并回传 `ptr|length`，内部失败转 `e|code|message` */
  $sendBlobResult: function (requestId, result) {
    if (!result || !result.ok) {
      sendMemoryError(
        requestId,
        result && typeof result.code === 'number' ? result.code : -999,
        result && result.message ? result.message : '下载失败',
      );
      return;
    }
    var blob = result.data;
    if (!blob || typeof blob.arrayBuffer !== 'function') {
      sendMemoryError(requestId, -999, '文件数据非法');
      return;
    }
    var ptr = 0;
    try {
      if (blob.size > 0) {
        // `_malloc` / `_free` 由 __deps 的 'malloc' / 'free' 链接，直接引用
        if (typeof _malloc !== 'function' || typeof _free !== 'function') {
          throw new Error('WASM 堆分配不可用');
        }
        ptr = _malloc(blob.size);
        if (!ptr) throw new Error('WASM malloc 失败');
      }
    } catch (error) {
      if (ptr) _free(ptr);
      sendMemoryError(requestId, -101, bridgeErrorMessage(error));
      return;
    }
    try {
      writeBlobToHeap(blob, ptr)
        .then(function () {
          // 结果没能交给 C#（unityInstance 缺失 / SendMessage 失败）时回收堆
          if (!sendResultText(requestId, ptr + '|' + blob.size) && ptr) {
            _free(ptr);
          }
        })
        .catch(function (error) {
          if (ptr) _free(ptr);
          sendMemoryError(requestId, -101, bridgeErrorMessage(error));
        });
    } catch (error) {
      // writeBlobToHeap 同步抛错（如 blob.stream() 不可用）也要释放已分配的堆
      if (ptr) _free(ptr);
      sendMemoryError(requestId, -101, bridgeErrorMessage(error));
    }
  },

  getGameId__deps: ['$syncCall'],
  getUid__deps: ['$syncCall'],
  init__deps: ['$sendBridgeError', '$tianmaPromise'],
  recordPlay__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  getProducts__deps: ['$sendBridgeError', '$tianmaPromise'],
  getExchangeCoins__deps: ['$sendBridgeError', '$tianmaPromise'],
  getBalance__deps: ['$sendBridgeError', '$tianmaPromise'],
  getPurchaseCounts__deps: ['$sendBridgeError', '$tianmaPromise'],
  isAlreadyBought__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  isOnlyBuyOnce__deps: ['$cString', '$syncCall'],
  exchangeCoin__deps: ['$sendBridgeError', '$tianmaPromise'],
  buyGoods__deps: ['$sendBridgeError', '$tianmaPromise'],
  getPayOrderStatus__deps: ['$sendBridgeError', '$tianmaPromise'],
  openCharge__deps: ['$sendBridgeError', '$tianmaPromise'],
  payProduct__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  uploadFromMemory__deps: ['$cString', '$heapView', '$sendBridgeError', '$tianmaPromise'],
  uploadFromLocal__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  downloadToMemory__deps: ['$cString', '$sendBlobError', '$tianmaBlobPromise'],
  downloadToLocal__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  hasUploaded__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  removeUploadedFile__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  removeLocal__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  writeLocal__deps: ['$cString', '$heapView', '$sendBridgeError', '$tianmaPromise'],
  readLocal__deps: ['$cString', '$sendBlobError', '$tianmaBlobPromise'],
  hasLocal__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  createFolder__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  removeFolder__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  getFolder__deps: ['$cString', '$sendBridgeError', '$tianmaPromise'],
  freeDownloadBuffer__deps: ['free'],
  $sendResult__deps: ['$sendResultText'],
  $sendBridgeError__deps: ['$sendResult', '$bridgeErrorMessage'],
  $sendMemoryError__deps: ['$sendResultText'],
  $sendBlobError__deps: ['$sendMemoryError', '$bridgeErrorMessage'],
  $envReady__deps: ['$isReady', '$failAsync'],
  $failAsync__deps: [],
  $syncCall__deps: ['$envReady', '$failAsync', '$sendBridgeError'],
  $sendBlobResult__deps: ['$sendMemoryError', '$sendResultText', '$bridgeErrorMessage', '$writeBlobToHeap', 'malloc', 'free'],
  $tianmaPromise__deps: ['$envReady', '$failAsync', '$sendResult', '$sendBridgeError'],
  $tianmaBlobPromise__deps: ['$envReady', '$failAsync', '$sendBlobResult', '$sendBlobError'],

});
