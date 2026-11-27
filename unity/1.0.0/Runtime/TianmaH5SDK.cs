using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 天马 H5 SDK 的 Unity WebGL 壳。
/// 方法名与 `index.ts` 导出同名、首字母大写。
/// </summary>
public static partial class TianmaH5SDK
{
    // -----------------------------------------------------------------------
    // Core
    // -----------------------------------------------------------------------

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "init")]
    private static extern void NativeInit();
#else
    private static void NativeInit() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getGameId")]
    private static extern int NativeGetGameId();
#else
    private static int NativeGetGameId() { return -1; }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getUid")]
    private static extern int NativeGetUid();
#else
    private static int NativeGetUid() { return -1; }
#endif

    /// <summary>桥 / SDK 未就绪统一错误；参数为 SDKResult JSON</summary>
    public static event Action<string> OnSDKBridgeError;

    private static readonly Dictionary<string, Action<string>> Callbacks =
        new Dictionary<string, Action<string>>();

    /// <summary>初始化桥环境；游戏启动时调用一次</summary>
    private static void Setup()
    {
        var target = GameObject.Find("TianmaH5SDKReceiver");
        if (target == null) target = new GameObject("TianmaH5SDKReceiver");
        if (target.GetComponent<TianmaH5SDKReceiver>() == null)
            target.AddComponent<TianmaH5SDKReceiver>();
        UnityEngine.Object.DontDestroyOnLoad(target);
    }

    /// <summary>清理未完成的回调和下载/读取句柄；Init 时自动调用，重新初始化前也可手动调用</summary>
    public static void Clean()
    {
        Callbacks.Clear();
        _downloadMemory = null;
        _readLocal = null;
    }

    /// <summary>启动校验；由业务按需手动调用，SDK 不会自动调用</summary>
    public static void Init(Action<string> onResult)
    {
        Clean();
        Setup();
        Set("init", onResult);
        NativeInit();
    }

    /// <summary>作品 id；未就绪或读取失败返回 -1</summary>
    public static int GetGameId() => NativeGetGameId();

    /// <summary>当前用户 uid；未就绪或读取失败返回 -1</summary>
    public static int GetUid() => NativeGetUid();

    private static void Set(string method, Action<string> onResult)
    {
        if (onResult != null) Callbacks[method] = onResult;
        else Callbacks.Remove(method);
    }

    internal static void Dispatch(string method, string result)
    {
        Action<string> callback;
        if (Callbacks.TryGetValue(method, out callback))
        {
            Callbacks.Remove(method);
            callback(result);
        }
    }

    // -----------------------------------------------------------------------
    // Play
    // -----------------------------------------------------------------------

    public const int PlayerProcedureMax = 999;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "recordPlay")]
    private static extern void NativeRecordPlay(int procedureId, string procedureName);
#else
    private static void NativeRecordPlay(int procedureId, string procedureName) { }
#endif

    public static void RecordPlay(int procedureId, string procedureName, Action<string> onResult)
    {
        Set("recordPlay", onResult);
        NativeRecordPlay(procedureId, procedureName);
    }

    // -----------------------------------------------------------------------
    // Mall
    // -----------------------------------------------------------------------

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getProducts")]
    private static extern void NativeGetProducts();
#else
    private static void NativeGetProducts() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getExchangeCoins")]
    private static extern void NativeGetExchangeCoins();
#else
    private static void NativeGetExchangeCoins() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getBalance")]
    private static extern void NativeGetBalance();
#else
    private static void NativeGetBalance() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getPurchaseCounts")]
    private static extern void NativeGetPurchaseCounts();
#else
    private static void NativeGetPurchaseCounts() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "isAlreadyBought")]
    private static extern void NativeIsAlreadyBought(string productId);
#else
    private static void NativeIsAlreadyBought(string productId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "isOnlyBuyOnce")]
    private static extern int NativeIsOnlyBuyOnce(string productJson);
#else
    private static int NativeIsOnlyBuyOnce(string productJson) { return 0; }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "exchangeCoin")]
    private static extern void NativeExchangeCoin(int coinId, int count);
#else
    private static void NativeExchangeCoin(int coinId, int count) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "buyGoods")]
    private static extern void NativeBuyGoods(int goodsId, int count);
#else
    private static void NativeBuyGoods(int goodsId, int count) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getPayOrderStatus")]
    private static extern void NativeGetPayOrderStatus(int orderId);
#else
    private static void NativeGetPayOrderStatus(int orderId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "openCharge")]
    private static extern void NativeOpenCharge();
#else
    private static void NativeOpenCharge() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "payProduct")]
    private static extern void NativePayProductWithDisplay(string productId, string name, string image);
#else
    private static void NativePayProductWithDisplay(string productId, string name, string image) { }
#endif

    public static void GetProducts(Action<string> onResult)
    {
        Set("getProducts", onResult);
        NativeGetProducts();
    }

    public static void GetExchangeCoins(Action<string> onResult)
    {
        Set("getExchangeCoins", onResult);
        NativeGetExchangeCoins();
    }

    public static void GetBalance(Action<string> onResult)
    {
        Set("getBalance", onResult);
        NativeGetBalance();
    }

    public static void GetPurchaseCounts(Action<string> onResult)
    {
        Set("getPurchaseCounts", onResult);
        NativeGetPurchaseCounts();
    }

    public static void IsAlreadyBought(string productId, Action<string> onResult)
    {
        Set("isAlreadyBought", onResult);
        NativeIsAlreadyBought(productId);
    }

    public static bool IsOnlyBuyOnce(string productJson) =>
        NativeIsOnlyBuyOnce(productJson) != 0;

    public static void ExchangeCoin(int coinId, int count, Action<string> onResult)
    {
        Set("exchangeCoin", onResult);
        NativeExchangeCoin(coinId, count);
    }

    public static void BuyGoods(int goodsId, int count, Action<string> onResult)
    {
        Set("buyGoods", onResult);
        NativeBuyGoods(goodsId, count);
    }

    public static void GetPayOrderStatus(int orderId, Action<string> onResult)
    {
        Set("getPayOrderStatus", onResult);
        NativeGetPayOrderStatus(orderId);
    }

    /// <summary>拉起充值页；H5 桥固定传 0，回调金额值不使用</summary>
    public static void OpenCharge(Action<string> onResult)
    {
        Set("openCharge", onResult);
        NativeOpenCharge();
    }

    public static void PayProduct(string productId, string name, string image, Action<string> onResult)
    {
        Set("payProduct", onResult);
        NativePayProductWithDisplay(productId, name, image);
    }

    // -----------------------------------------------------------------------
    // File
    // -----------------------------------------------------------------------

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "uploadFromMemory")]
    private static extern void NativeUploadFromMemory(IntPtr content, int length, string relativePath);
#else
    private static void NativeUploadFromMemory(IntPtr content, int length, string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "uploadFromLocal")]
    private static extern void NativeUploadFromLocal(string relativePath);
#else
    private static void NativeUploadFromLocal(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "downloadToMemory")]
    private static extern void NativeDownloadToMemory(string relativePath);
#else
    private static void NativeDownloadToMemory(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "freeDownloadBuffer")]
    private static extern void NativeFreeDownloadBuffer(IntPtr ptr);
#else
    private static void NativeFreeDownloadBuffer(IntPtr ptr) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "downloadToLocal")]
    private static extern void NativeDownloadToLocal(string relativePath);
#else
    private static void NativeDownloadToLocal(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeUploadedFile")]
    private static extern void NativeRemoveUploadedFile(string relativePath);
#else
    private static void NativeRemoveUploadedFile(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeLocal")]
    private static extern void NativeRemoveLocal(string relativePath);
#else
    private static void NativeRemoveLocal(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "writeLocal")]
    private static extern void NativeWriteLocal(IntPtr content, int length, string relativePath);
#else
    private static void NativeWriteLocal(IntPtr content, int length, string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "readLocal")]
    private static extern void NativeReadLocal(string relativePath);
#else
    private static void NativeReadLocal(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "hasLocal")]
    private static extern void NativeHasLocal(string relativePath);
#else
    private static void NativeHasLocal(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "createFolder")]
    private static extern void NativeCreateFolder(string relativePath);
#else
    private static void NativeCreateFolder(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeFolder")]
    private static extern void NativeRemoveFolder(string relativePath);
#else
    private static void NativeRemoveFolder(string relativePath) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getFolder")]
    private static extern void NativeGetFolder(string relativePath);
#else
    private static void NativeGetFolder(string relativePath) { }
#endif

    public static void UploadFromMemory(byte[] content, string relativePath, Action<string> onResult)
    {
        Set("uploadFromMemory", onResult);
        if (content == null)
        {
            Dispatch("uploadFromMemory", "{\"ok\":false,\"code\":-999,\"message\":\"content is null\"}");
            return;
        }
        GCHandle handle = default(GCHandle);
        try
        {
            handle = GCHandle.Alloc(content, GCHandleType.Pinned);
            NativeUploadFromMemory(handle.AddrOfPinnedObject(), content.Length, relativePath);
        }
        catch (Exception error)
        {
            Dispatch(
                "uploadFromMemory",
                JsonUtility.ToJson(new SdkFailureResult
                {
                    ok = false,
                    code = -999,
                    message = error.Message,
                })
            );
        }
        finally
        {
            if (handle.IsAllocated) handle.Free();
        }
    }

    public static void UploadFromLocal(string relativePath, Action<string> onResult)
    {
        Set("uploadFromLocal", onResult);
        NativeUploadFromLocal(relativePath);
    }

    public delegate void DownloadMemoryHandler(byte[] data, int code, string message);

    private static DownloadMemoryHandler _downloadMemory;
    private static DownloadMemoryHandler _readLocal;

    public static void DownloadToMemory(string relativePath, DownloadMemoryHandler onResult)
    {
        if (_downloadMemory != null)
        {
            onResult?.Invoke(null, -999, "已有下载进行中");
            return;
        }
        _downloadMemory = onResult;
        try
        {
            NativeDownloadToMemory(relativePath);
        }
        catch (Exception error)
        {
            _downloadMemory = null;
            onResult?.Invoke(null, -999, error.Message);
        }
    }

    public static void DownloadToLocal(string relativePath, Action<string> onResult)
    {
        Set("downloadToLocal", onResult);
        NativeDownloadToLocal(relativePath);
    }

    public static void RemoveUploadedFile(string relativePath, Action<string> onResult)
    {
        Set("removeUploadedFile", onResult);
        NativeRemoveUploadedFile(relativePath);
    }

    public static void RemoveLocal(string relativePath, Action<string> onResult)
    {
        Set("removeLocal", onResult);
        NativeRemoveLocal(relativePath);
    }

    public static void WriteLocal(string relativePath, byte[] content, Action<string> onResult)
    {
        Set("writeLocal", onResult);
        GCHandle handle = default(GCHandle);
        try
        {
            handle = GCHandle.Alloc(content, GCHandleType.Pinned);
            NativeWriteLocal(handle.AddrOfPinnedObject(), content.Length, relativePath);
        }
        catch (Exception error)
        {
            Dispatch(
                "writeLocal",
                JsonUtility.ToJson(new SdkFailureResult
                {
                    ok = false,
                    code = -999,
                    message = error.Message,
                })
            );
        }
        finally
        {
            if (handle.IsAllocated) handle.Free();
        }
    }

    public static void ReadLocal(string relativePath, DownloadMemoryHandler onResult)
    {
        if (_readLocal != null)
        {
            onResult?.Invoke(null, -999, "已有读取进行中");
            return;
        }
        _readLocal = onResult;
        try
        {
            NativeReadLocal(relativePath);
        }
        catch (Exception error)
        {
            _readLocal = null;
            onResult?.Invoke(null, -999, error.Message);
        }
    }

    public static void HasLocal(string relativePath, Action<string> onResult)
    {
        Set("hasLocal", onResult);
        NativeHasLocal(relativePath);
    }

    public static void CreateFolder(string relativePath, Action<string> onResult)
    {
        Set("createFolder", onResult);
        NativeCreateFolder(relativePath);
    }

    public static void RemoveFolder(string relativePath, Action<string> onResult)
    {
        Set("removeFolder", onResult);
        NativeRemoveFolder(relativePath);
    }

    public static void GetFolder(string relativePath, Action<string> onResult)
    {
        Set("getFolder", onResult);
        NativeGetFolder(relativePath);
    }

    internal static void DispatchBridgeError(string resultJson)
    {
        Debug.LogError($"[TianmaH5SDK] bridge error: {resultJson}");
        Clean();
        OnSDKBridgeError?.Invoke(resultJson);
    }

    internal static void DispatchDownloadMemory(string resultJson)
    {
        DispatchMemoryResult(resultJson, ref _downloadMemory);
    }

    internal static void DispatchReadLocal(string resultJson)
    {
        DispatchMemoryResult(resultJson, ref _readLocal);
    }

    private static void DispatchMemoryResult(
        string resultJson,
        ref DownloadMemoryHandler callback
    )
    {
        var result = JsonUtility.FromJson<DownloadMemoryResult>(resultJson);
        var handler = callback;
        callback = null;
        if (result == null)
        {
            handler?.Invoke(null, -999, "文件结果解析失败");
            return;
        }
        if (!result.ok || result.data == null)
        {
            handler?.Invoke(null, result.code, result.message);
            return;
        }
        var ptr = result.data.ptr;
        try
        {
            if (ptr < 0 || result.data.length < 0)
            {
                handler?.Invoke(null, -999, "文件结果非法");
                return;
            }
            var data = new byte[result.data.length];
            if (result.data.length > 0)
            {
                try
                {
                    Marshal.Copy(new IntPtr(ptr), data, 0, result.data.length);
                }
                catch (Exception error)
                {
                    handler?.Invoke(null, -999, error.Message);
                    return;
                }
            }
            handler?.Invoke(data, 0, string.Empty);
        }
        finally
        {
            if (ptr > 0) NativeFreeDownloadBuffer(new IntPtr(ptr));
        }
    }
}

[Serializable]
internal class DownloadMemoryData
{
    public long ptr;
    public int length;
}

[Serializable]
internal class DownloadMemoryResult
{
    public bool ok;
    public int code;
    public string message;
    public DownloadMemoryData data;
}

[Serializable]
internal class SdkFailureResult
{
    public bool ok;
    public int code;
    public string message;
}
