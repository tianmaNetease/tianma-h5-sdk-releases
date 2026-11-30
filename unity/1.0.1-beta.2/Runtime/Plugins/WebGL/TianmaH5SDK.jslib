mergeInto(LibraryManager.library, {
  /** 内部就绪判断：宿主桥与 SDK 都必须存在 */
  $isReady: function () {
    return (
      typeof window !== 'undefined' &&
      'H5NativeBridge' in window &&
      Boolean(window.H5NativeBridge) &&
      Boolean(window.TianmaH5SDK)
    );
  },

  /** 返回宿主注入的 gameId；未就绪或异常返回 -1 */
  getGameId: function () {
    if (!isReady()) {
      sendBridgeError();
      return -1;
    }
    try {
      var result = window.TianmaH5SDK.getGameId();
      return result && result.ok ? result.data : -1;
    } catch (error) {
      sendBridgeError(error);
      return -1;
    }
  },

  getUid: function () {
    if (!isReady()) {
      sendBridgeError();
      return -1;
    }
    try {
      var result = window.TianmaH5SDK.getUid();
      return result && result.ok ? result.data : -1;
    } catch (error) {
      sendBridgeError(error);
      return -1;
    }
  },

  init: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      window.TianmaH5SDK.init(function (result) {
        Send2Unity('OnInit', result);
      });
    } catch (error) {
      sendBridgeError(error);
    }
  },

  recordPlay: function (procedureId, procedureName) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      window.TianmaH5SDK.recordPlay(
        procedureId,
        UTF8ToString(procedureName),
        function (result) {
          Send2Unity('OnRecordPlay', result);
        },
      );
    } catch (error) {
      sendBridgeError(error);
    }
  },

  getProducts: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetProducts', function (sdk) {
      return sdk.getProducts();
    });
  },

  getExchangeCoins: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetExchangeCoins', function (sdk) {
      return sdk.getExchangeCoins();
    });
  },

  getBalance: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetBalance', function (sdk) {
      return sdk.getBalance();
    });
  },

  getPurchaseCounts: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetPurchaseCounts', function (sdk) {
      return sdk.getPurchaseCounts();
    });
  },

  isAlreadyBought: function (productId) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnIsAlreadyBought', function (sdk) {
      return sdk.isAlreadyBought(UTF8ToString(productId));
    });
  },

  isOnlyBuyOnce: function (productJson) {
    if (!isReady()) {
      sendBridgeError();
      return 0;
    }
    try {
      var product = JSON.parse(UTF8ToString(productJson));
      var result = window.TianmaH5SDK.isOnlyBuyOnce(product);
      return result && result.ok && result.data ? 1 : 0;
    } catch (error) {
      sendBridgeError(error);
      return 0;
    }
  },

  exchangeCoin: function (coinId, count) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnExchangeCoin', function (sdk) {
      return sdk.exchangeCoin(coinId, count);
    });
  },

  buyGoods: function (goodsId, count) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnBuyGoods', function (sdk) {
      return sdk.buyGoods(goodsId, count);
    });
  },

  getPayOrderStatus: function (orderId) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetPayOrderStatus', function (sdk) {
      return sdk.getPayOrderStatus(orderId);
    });
  },

  // H5 对外 openCharge 无参数；金额由 H5 桥内部固定传 0
  openCharge: function () {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnOpenCharge', function (sdk) {
      return sdk.openCharge();
    });
  },

  payProduct: function (productId, name, image) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnPayProduct', function (sdk) {
      return sdk.payProduct(
        UTF8ToString(productId),
        name ? UTF8ToString(name) : '',
        image ? UTF8ToString(image) : '',
      );
    });
  },

  uploadFromMemory: function (content, length, relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      var bytes = HEAPU8.slice(content, content + length);
      var blob = new Blob([bytes]);
      var path = UTF8ToString(relativePath);
      tianmaPromise('OnUploadFromMemory', function (sdk) {
        return sdk.uploadFromMemory(blob, path);
      });
    } catch (error) {
      sendBridgeError(error);
    }
  },

  uploadFromLocal: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnUploadFromLocal', function (sdk) {
      return sdk.uploadFromLocal(UTF8ToString(relativePath));
    });
  },

  downloadToMemory: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      var path = UTF8ToString(relativePath);
      sendBlobPointer('OnDownloadToMemory', window.TianmaH5SDK.downloadToMemory(path));
    } catch (error) {
      sendBridgeError(error);
    }
  },

  /** C# 复制完下载缓冲后释放 H5 堆内存 */
  freeDownloadBuffer: function (ptr) {
    try {
      var free = typeof _free === 'function' ? _free : Module._free;
      if (ptr && free) free(ptr);
    } catch (error) {
      console.warn('[TianmaH5SDK] freeDownloadBuffer failed:', error);
    }
  },

  downloadToLocal: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnDownloadToLocal', function (sdk) {
      return sdk.downloadToLocal(UTF8ToString(relativePath));
    });
  },

  removeUploadedFile: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnRemoveUploadedFile', function (sdk) {
      return sdk.removeUploadedFile(UTF8ToString(relativePath));
    });
  },

  removeLocal: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnRemoveLocal', function (sdk) {
      return sdk.removeLocal(UTF8ToString(relativePath));
    });
  },

  writeLocal: function (content, length, relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      var bytes = HEAPU8.slice(content, content + length);
      var blob = new Blob([bytes]);
      var path = UTF8ToString(relativePath);
      tianmaPromise('OnWriteLocal', function (sdk) {
        return sdk.writeLocal(path, blob);
      });
    } catch (error) {
      sendBridgeError(error);
    }
  },

  readLocal: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    try {
      var path = UTF8ToString(relativePath);
      sendBlobPointer('OnReadLocal', window.TianmaH5SDK.readLocal(path));
    } catch (error) {
      sendBridgeError(error);
    }
  },

  hasLocal: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnHasLocal', function (sdk) {
      return sdk.hasLocal(UTF8ToString(relativePath));
    });
  },

  createFolder: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnCreateFolder', function (sdk) {
      return sdk.createFolder(UTF8ToString(relativePath));
    });
  },

  removeFolder: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnRemoveFolder', function (sdk) {
      return sdk.removeFolder(UTF8ToString(relativePath));
    });
  },

  getFolder: function (relativePath) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    tianmaPromise('OnGetFolder', function (sdk) {
      return sdk.getFolder(UTF8ToString(relativePath));
    });
  },

  /** 只负责执行结果回传，具体 SDK 方法由每个接口自己调用 */
  $tianmaPromise: function (receiver, task) {
    if (!isReady()) {
      sendBridgeError();
      return;
    }
    var sdk = window.TianmaH5SDK;

    try {
      Promise.resolve(task(sdk))
        .then(function (result) {
          Send2Unity(receiver, result);
        })
        .catch(function (error) {
          sendBridgeError(error);
        });
    } catch (error) {
      sendBridgeError(error);
    }
  },

  /** 统一错误回传：桥 / SDK 未就绪、参数转换或 SDK 调用异常 */
  $sendBridgeError: function (error) {
    var message =
      error && error.message
        ? String(error.message)
        : 'SDK 桥不可用';
    Send2Unity('OnSDKBridgeError', {
      ok: false,
      code: -101,
      message: message,
    });
  },

  $Send2Unity: function (receiver, result) {
    if (!window.unityInstance) return false;
    try {
      window.unityInstance.SendMessage(
        'TianmaH5SDKReceiver',
        receiver,
        JSON.stringify(result),
      );
      return true;
    } catch (error) {
      console.warn('[TianmaH5SDK] SendMessage failed:', error);
      return false;
    }
  },

  /** Blob 写入 WASM 堆，把 ptr + length 回传 C# */
  $sendBlobPointer: function (receiver, promise) {
    Promise.resolve(promise)
      .then(function (result) {
        if (!result || !result.ok) {
          Send2Unity(receiver, result);
          return;
        }
        var blob = result.data;
        if (!blob || typeof blob.arrayBuffer !== 'function') {
          Send2Unity(receiver, {
            ok: false,
            code: -999,
            message: '文件数据非法',
          });
          return;
        }
        return blob.arrayBuffer().then(function (buffer) {
          var bytes = new Uint8Array(buffer);
          var ptr = 0;
          try {
            if (bytes.length > 0) {
              var malloc =
                typeof _malloc === 'function' ? _malloc : Module._malloc;
              var free =
                typeof _free === 'function' ? _free : Module._free;
              if (!malloc || !free) throw new Error('WASM 堆分配不可用');
              ptr = malloc(bytes.length);
              if (!ptr) throw new Error('WASM malloc 失败');
              HEAPU8.set(bytes, ptr);
            }
            var sent = Send2Unity(receiver, {
              ok: true,
              data: { ptr: ptr, length: bytes.length },
            });
            if (!sent) throw new Error('Unity 实例不可用');
          } catch (error) {
            var free =
              typeof _free === 'function' ? _free : Module._free;
            if (ptr && free) free(ptr);
            throw error;
          }
        });
      })
      .catch(function (error) {
        sendBridgeError(error);
      });
  },

  getGameId__deps: ['$isReady', '$sendBridgeError'],
  getUid__deps: ['$isReady', '$sendBridgeError'],
  init__deps: ['$isReady', '$Send2Unity', '$sendBridgeError'],
  recordPlay__deps: ['$isReady', '$Send2Unity', '$sendBridgeError'],
  getProducts__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  getExchangeCoins__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  getBalance__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  getPurchaseCounts__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  isAlreadyBought__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  isOnlyBuyOnce__deps: ['$isReady', '$sendBridgeError'],
  exchangeCoin__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  buyGoods__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  getPayOrderStatus__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  openCharge__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  payProduct__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  uploadFromMemory__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  uploadFromLocal__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  downloadToMemory__deps: ['$isReady', '$sendBridgeError', '$sendBlobPointer'],
  downloadToLocal__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  removeUploadedFile__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  removeLocal__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  writeLocal__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  readLocal__deps: ['$isReady', '$sendBridgeError', '$sendBlobPointer'],
  hasLocal__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  createFolder__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  removeFolder__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  getFolder__deps: ['$isReady', '$sendBridgeError', '$tianmaPromise'],
  freeDownloadBuffer__deps: ['free'],
  $sendBridgeError__deps: ['$Send2Unity'],
  $sendBlobPointer__deps: ['$Send2Unity', '$sendBridgeError', 'malloc', 'free'],
  $tianmaPromise__deps: ['$isReady', '$Send2Unity', '$sendBridgeError'],

});
