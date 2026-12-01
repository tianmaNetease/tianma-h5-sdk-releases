using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 天马 H5 SDK 的 Unity WebGL 壳。
/// 方法名与 `index.ts` 导出同名、首字母大写。
/// </summary>
public static partial class TianmaH5SDK
{

    #region Native Imports
    // 所有 DllImport 与编辑器空实现集中在这里，业务方法见下面的功能 region

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "init")]
    private static extern void NativeInit(uint requestId);
#else
    private static void NativeInit(uint requestId) { }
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

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "recordPlay")]
    private static extern void NativeRecordPlay(int procedureId, string procedureName, uint requestId);
#else
    private static void NativeRecordPlay(int procedureId, string procedureName, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getProducts")]
    private static extern void NativeGetProducts(uint requestId);
#else
    private static void NativeGetProducts(uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getExchangeCoins")]
    private static extern void NativeGetExchangeCoins(uint requestId);
#else
    private static void NativeGetExchangeCoins(uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getBalance")]
    private static extern void NativeGetBalance(uint requestId);
#else
    private static void NativeGetBalance(uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getPurchaseCounts")]
    private static extern void NativeGetPurchaseCounts(uint requestId);
#else
    private static void NativeGetPurchaseCounts(uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "isAlreadyBought")]
    private static extern void NativeIsAlreadyBought(string productId, uint requestId);
#else
    private static void NativeIsAlreadyBought(string productId, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "isOnlyBuyOnce")]
    private static extern int NativeIsOnlyBuyOnce(string productJson);
#else
    private static int NativeIsOnlyBuyOnce(string productJson) { return 0; }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "exchangeCoin")]
    private static extern void NativeExchangeCoin(int coinId, int count, uint requestId);
#else
    private static void NativeExchangeCoin(int coinId, int count, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "buyGoods")]
    private static extern void NativeBuyGoods(int goodsId, int count, uint requestId);
#else
    private static void NativeBuyGoods(int goodsId, int count, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getPayOrderStatus")]
    private static extern void NativeGetPayOrderStatus(int orderId, uint requestId);
#else
    private static void NativeGetPayOrderStatus(int orderId, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "openCharge")]
    private static extern void NativeOpenCharge(uint requestId);
#else
    private static void NativeOpenCharge(uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "payProduct")]
    private static extern void NativePayProductWithDisplay(string productId, string name, string image, uint requestId);
#else
    private static void NativePayProductWithDisplay(string productId, string name, string image, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "uploadFromMemory")]
    private static extern void NativeUploadFromMemory(IntPtr content, int length, string relativePath, uint requestId);
#else
    private static void NativeUploadFromMemory(IntPtr content, int length, string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "uploadFromLocal")]
    private static extern void NativeUploadFromLocal(string relativePath, uint requestId);
#else
    private static void NativeUploadFromLocal(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "downloadToMemory")]
    private static extern void NativeDownloadToMemory(string relativePath, uint requestId);
#else
    private static void NativeDownloadToMemory(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "freeDownloadBuffer")]
    private static extern void NativeFreeDownloadBuffer(IntPtr ptr);
#else
    private static void NativeFreeDownloadBuffer(IntPtr ptr) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "downloadToLocal")]
    private static extern void NativeDownloadToLocal(string relativePath, uint requestId);
#else
    private static void NativeDownloadToLocal(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "hasUploaded")]
    private static extern void NativeHasUploaded(string relativePath, uint requestId);
#else
    private static void NativeHasUploaded(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeUploadedFile")]
    private static extern void NativeRemoveUploadedFile(string relativePath, uint requestId);
#else
    private static void NativeRemoveUploadedFile(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeLocal")]
    private static extern void NativeRemoveLocal(string relativePath, uint requestId);
#else
    private static void NativeRemoveLocal(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "writeLocal")]
    private static extern void NativeWriteLocal(IntPtr content, int length, string relativePath, uint requestId);
#else
    private static void NativeWriteLocal(IntPtr content, int length, string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "readLocal")]
    private static extern void NativeReadLocal(string relativePath, uint requestId);
#else
    private static void NativeReadLocal(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "hasLocal")]
    private static extern void NativeHasLocal(string relativePath, uint requestId);
#else
    private static void NativeHasLocal(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "createFolder")]
    private static extern void NativeCreateFolder(string relativePath, uint requestId);
#else
    private static void NativeCreateFolder(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "removeFolder")]
    private static extern void NativeRemoveFolder(string relativePath, uint requestId);
#else
    private static void NativeRemoveFolder(string relativePath, uint requestId) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "getFolder")]
    private static extern void NativeGetFolder(string relativePath, uint requestId);
#else
    private static void NativeGetFolder(string relativePath, uint requestId) { }
#endif

    #endregion

    #region Core

    /// <summary>没有归属的桥 / SDK 错误；参数为 SDKResult JSON</summary>
    public static event Action<string> OnSDKBridgeError;

    // requestId 是唯一的归属标识；一个注册表同时承载字符串结果与字节结果
    private struct PendingCall
    {
        public Action<string> Result;
        public DownloadMemoryHandler Memory;
    }

    private static readonly Dictionary<uint, PendingCall> Pending =
        new Dictionary<uint, PendingCall>(64);
    private static uint _nextRequestId;

    // 回调为空时用于占位，保证结果仍有归属：字符串结果丢弃，字节结果照常释放堆
    private static readonly Action<string> DiscardResult = (result) => { };
    private static readonly DownloadMemoryHandler DiscardMemory =
        (data, code, message) => { };

    /// <summary>初始化桥环境；游戏启动时调用一次</summary>
    private static void Setup()
    {
        var target = GameObject.Find("TianmaH5SDKReceiver");
        if (target == null) target = new GameObject("TianmaH5SDKReceiver");
        if (target.GetComponent<TianmaH5SDKReceiver>() == null)
            target.AddComponent<TianmaH5SDKReceiver>();
        // DontDestroyOnLoad 只对根对象生效；接收器若挂在父节点下，先提到根上
        if (target.transform.parent != null) target.transform.SetParent(null);
        UnityEngine.Object.DontDestroyOnLoad(target);
    }

    /// <summary>清理未完成的回调和下载/读取句柄；Init 时自动调用，重新初始化前也可手动调用</summary>
    public static void Clean()
    {
        // 不重置 requestId 计数：Clean 后在途结果仍可能到达，
        // 复用 id 会让旧结果落到新调用上；计数只在回绕时自然跳过 0 与在途 id
        Pending.Clear();
    }

    /// <summary>生成单次调用 id；单调递增，回绕时跳过 0 与已挂起 id</summary>
    private static uint NextRequestId()
    {
        unchecked
        {
            if (++_nextRequestId != 0) return _nextRequestId;
            // 回绕：跳过 0 与仍挂起的 id
            do
            {
                _nextRequestId++;
            }
            while (_nextRequestId == 0 || Pending.ContainsKey(_nextRequestId));
            return _nextRequestId;
        }
    }

    /// <summary>登记普通结果回调并返回本次调用的 requestId；回调为空时结果直接丢弃</summary>
    private static uint Register(Action<string> onResult)
    {
        var requestId = NextRequestId();
        // 没有回调也登记，避免结果落到 ReportOrphanResult 触发误报
        Pending[requestId] = new PendingCall
        {
            Result = onResult ?? DiscardResult,
        };
        return requestId;
    }

    /// <summary>登记字节结果回调并返回本次调用的 requestId</summary>
    private static uint RegisterMemory(DownloadMemoryHandler onResult)
    {
        var requestId = NextRequestId();
        // 没有回调也要登记：字节结果必须走分发才能释放 WASM 堆
        Pending[requestId] = new PendingCall
        {
            Memory = onResult ?? DiscardMemory,
        };
        return requestId;
    }

    /// <summary>启动校验；由业务按需手动调用，SDK 不会自动调用</summary>
    public static void Init(Action<string> onResult)
    {
        Clean();
        Setup();
        var requestId = Register(onResult);
        NativeInit(requestId);
    }

    /// <summary>作品 id；未就绪或读取失败返回 -1</summary>
    public static int GetGameId() => NativeGetGameId();

    /// <summary>当前用户 uid；未就绪或读取失败返回 -1</summary>
    public static int GetUid() => NativeGetUid();

    /// <summary>解析 jslib 通过 SendMessage 回传的 `requestId|结果`</summary>
    internal static void DispatchPayload(string payload)
    {
        if (string.IsNullOrEmpty(payload))
        {
            ReportBridgeError("空结果");
            return;
        }
        var separator = payload.IndexOf('|');
        if (
            separator <= 0 ||
            !uint.TryParse(payload.Substring(0, separator), out var requestId)
        )
        {
            ReportBridgeError(payload);
            return;
        }
        var result = payload.Substring(separator + 1);
        if (requestId == 0) ReportBridgeError(result);
        else Complete(requestId, result);
    }

    /// <summary>按 requestId 完成调用：移除登记后按结果类型回调</summary>
    private static void Complete(uint requestId, string result)
    {
        PendingCall pending;
        if (!Pending.TryGetValue(requestId, out pending))
        {
            ReportOrphanResult(result);
            return;
        }
        Pending.Remove(requestId);
        if (pending.Result != null)
        {
            pending.Result(result);
            return;
        }
        if (pending.Memory != null) DispatchMemoryResult(result, pending.Memory);
    }

    /// <summary>
    /// Clean 之后才到达的孤立结果：字节结果里还带着 WASM 堆指针，先释放再报错
    /// </summary>
    private static void ReportOrphanResult(string result)
    {
        var split = result.IndexOf('|');
        int ptr;
        int length;
        if (
            split > 0 &&
            int.TryParse(
                result.Substring(0, split),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out ptr
            ) &&
            int.TryParse(
                result.Substring(split + 1),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out length
            ) &&
            ptr > 0 &&
            length >= 0
        )
        {
            NativeFreeDownloadBuffer(new IntPtr(ptr));
        }
        ReportBridgeError(result);
    }

    /// <summary>C# 本地失败的统一出口，按登记类型回调并清理</summary>
    private static void Fail(uint requestId, string message)
    {
        PendingCall pending;
        if (!Pending.TryGetValue(requestId, out pending)) return;
        Pending.Remove(requestId);
        if (pending.Result != null) pending.Result(FailureJson(message));
        else if (pending.Memory != null) pending.Memory(null, -999, message);
    }

    private static void ReportBridgeError(string resultJson)
    {
        Debug.LogError($"[TianmaH5SDK] bridge error: {resultJson}");
        OnSDKBridgeError?.Invoke(resultJson);
    }

    #endregion

    #region Play

    public const int PlayerProcedureMax = 999;

    public static void RecordPlay(int procedureId, string procedureName, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeRecordPlay(procedureId, procedureName, requestId);
    }

    #endregion

    #region Mall

    public static void GetProducts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetProducts(requestId);
    }

    public static void GetExchangeCoins(Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetExchangeCoins(requestId);
    }

    public static void GetBalance(Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetBalance(requestId);
    }

    public static void GetPurchaseCounts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetPurchaseCounts(requestId);
    }

    public static void IsAlreadyBought(string productId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeIsAlreadyBought(productId, requestId);
    }

    public static bool IsOnlyBuyOnce(string productJson) =>
        NativeIsOnlyBuyOnce(productJson) != 0;

    public static void ExchangeCoin(int coinId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeExchangeCoin(coinId, count, requestId);
    }

    public static void BuyGoods(int goodsId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeBuyGoods(goodsId, count, requestId);
    }

    public static void GetPayOrderStatus(int orderId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetPayOrderStatus(orderId, requestId);
    }

    /// <summary>拉起充值页；H5 桥固定传 0，回调金额值不使用</summary>
    public static void OpenCharge(Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeOpenCharge(requestId);
    }

    public static void PayProduct(string productId, string name, string image, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativePayProductWithDisplay(productId, name, image, requestId);
    }

    #endregion

    #region File

    private static string FailureJson(string message)
    {
        return JsonUtility.ToJson(new SdkFailureResult
        {
            ok = false,
            code = -999,
            message = message,
        });
    }

    public static void UploadFromMemory(byte[] content, string relativePath, Action<string> onResult)
    {
        if (content == null)
        {
            onResult?.Invoke(FailureJson("content is null"));
            return;
        }
        var requestId = Register(onResult);
        GCHandle handle = default(GCHandle);
        try
        {
            var address = IntPtr.Zero;
            if (content.Length > 0)
            {
                handle = GCHandle.Alloc(content, GCHandleType.Pinned);
                address = handle.AddrOfPinnedObject();
            }
            NativeUploadFromMemory(
                address,
                content.Length,
                relativePath,
                requestId
            );
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
        finally
        {
            if (handle.IsAllocated) handle.Free();
        }
    }

    public static void UploadFromLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeUploadFromLocal(relativePath, requestId);
    }

    public delegate void DownloadMemoryHandler(byte[] data, int code, string message);

    public static void DownloadToMemory(string relativePath, DownloadMemoryHandler onResult)
    {
        var requestId = RegisterMemory(onResult);
        try
        {
            NativeDownloadToMemory(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void DownloadToLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeDownloadToLocal(relativePath, requestId);
    }

    public static void HasUploaded(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeHasUploaded(relativePath, requestId);
    }

    public static void RemoveUploadedFile(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeRemoveUploadedFile(relativePath, requestId);
    }

    public static void RemoveLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeRemoveLocal(relativePath, requestId);
    }

    public static void WriteLocal(string relativePath, byte[] content, Action<string> onResult)
    {
        if (content == null)
        {
            onResult?.Invoke(FailureJson("content is null"));
            return;
        }
        var requestId = Register(onResult);
        GCHandle handle = default(GCHandle);
        try
        {
            var address = IntPtr.Zero;
            if (content.Length > 0)
            {
                handle = GCHandle.Alloc(content, GCHandleType.Pinned);
                address = handle.AddrOfPinnedObject();
            }
            NativeWriteLocal(
                address,
                content.Length,
                relativePath,
                requestId
            );
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
        finally
        {
            if (handle.IsAllocated) handle.Free();
        }
    }

    public static void ReadLocal(string relativePath, DownloadMemoryHandler onResult)
    {
        var requestId = RegisterMemory(onResult);
        try
        {
            NativeReadLocal(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void HasLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeHasLocal(relativePath, requestId);
    }

    public static void CreateFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeCreateFolder(relativePath, requestId);
    }

    public static void RemoveFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeRemoveFolder(relativePath, requestId);
    }

    public static void GetFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        NativeGetFolder(relativePath, requestId);
    }

    /// <summary>字节结果：`ptr|length` 或 `e|code|message`，全程不解析 JSON</summary>
    private static void DispatchMemoryResult(
        string text,
        DownloadMemoryHandler handler
    )
    {
        if (text.Length >= 2 && text[0] == 'e' && text[1] == '|')
        {
            var separator = text.IndexOf('|', 2);
            var code = -999;
            var message = text;
            if (separator > 2)
            {
                int.TryParse(
                    text.Substring(2, separator - 2),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out code
                );
                message = text.Substring(separator + 1);
            }
            handler(null, code, message);
            return;
        }

        var split = text.IndexOf('|');
        int ptr;
        int length;
        if (
            split <= 0 ||
            !int.TryParse(
                text.Substring(0, split),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out ptr
            )
        )
        {
            handler(null, -999, "文件结果非法");
            return;
        }
        if (
            !int.TryParse(
                text.Substring(split + 1),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out length
            ) ||
            ptr < 0 ||
            length < 0 ||
            // ptr = 0 只允许表示空文件，禁止读地址 0
            (length > 0 && ptr <= 0)
        )
        {
            // 指针已经解析出来，但长度 / 范围非法：同样要释放，避免堆泄漏
            if (ptr > 0) NativeFreeDownloadBuffer(new IntPtr(ptr));
            handler(null, -999, "文件结果非法");
            return;
        }
        try
        {
            byte[] data;
            try
            {
                data = new byte[length];
            }
            catch (Exception error)
            {
                handler(null, -999, error.Message);
                return;
            }
            if (length > 0)
            {
                try
                {
                    Marshal.Copy(new IntPtr(ptr), data, 0, length);
                }
                catch (Exception error)
                {
                    handler(null, -999, error.Message);
                    return;
                }
            }
            handler(data, 0, string.Empty);
        }
        finally
        {
            if (ptr > 0) NativeFreeDownloadBuffer(new IntPtr(ptr));
        }
    }

    #endregion
}

[Serializable]
internal class SdkFailureResult
{
    public bool ok;
    public int code;
    public string message;
}
