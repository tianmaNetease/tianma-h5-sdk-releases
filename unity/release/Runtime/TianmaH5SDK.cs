using System;
using System.Runtime.InteropServices;

/// <summary>
/// 天马 H5 SDK 的 Unity WebGL 壳（对外 API）。
/// 方法名与 `index.ts` 导出同名、首字母大写。
/// 本文件只放对外接口；Native 契约见 `TianmaH5SDK.Native.cs`，内部实现见 `TianmaH5SDK.Runtime.cs`。
/// SDK 版本切换只改 Native 文件与 jslib，本文件签名保持不变。
/// </summary>
public static partial class TianmaH5SDK
{
    // 全局错误回调由 Init 由上层赋值；未赋值时只记日志
    private static Action<string> _onBridgeError;

    /// <summary>启动校验；由业务按需手动调用，SDK 不会自动调用</summary>
    /// <param name="onResult">本次 init 的结果回调</param>
    /// <param name="onBridgeError">无归属的全局错误回调，载荷为 SDKResult JSON</param>
    public static void Init(Action<string> onResult, Action<string> onBridgeError)
    {
        InitializeEnvironment();
        _onBridgeError = onBridgeError;
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeInit(requestId));
    }

    /// <summary>作品 id；未就绪或读取失败返回 -1</summary>
    public static int GetGameId() => NativeGetGameId();

    /// <summary>当前用户 uid；未就绪或读取失败返回 -1</summary>
    public static int GetUid() => NativeGetUid();

    #region Play

    public const int PlayerProcedureMax = 999;

    public static void RecordPlay(int procedureId, string procedureName, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeRecordPlay(procedureId, procedureName, requestId));
    }

    #endregion

    #region Mall

    public static void GetProducts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetProducts(requestId));
    }

    public static void GetExchangeCoins(Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetExchangeCoins(requestId));
    }

    public static void GetBalance(Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetBalance(requestId));
    }

    public static void GetPurchaseCounts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetPurchaseCounts(requestId));
    }

    public static void IsAlreadyBought(string productId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeIsAlreadyBought(productId, requestId));
    }

    public static bool IsOnlyBuyOnce(string productJson) =>
        NativeIsOnlyBuyOnce(productJson) != 0;

    public static void ExchangeCoin(int coinId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeExchangeCoin(coinId, count, requestId));
    }

    public static void BuyGoods(int goodsId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeBuyGoods(goodsId, count, requestId));
    }

    public static void GetPayOrderStatus(int orderId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetPayOrderStatus(orderId, requestId));
    }

    /// <summary>拉起充值页；H5 桥固定传 0，回调金额值不使用</summary>
    public static void OpenCharge(Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeOpenCharge(requestId));
    }

    public static void PayProduct(string productId, string name, string image, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativePayProductWithDisplay(productId, name, image, requestId));
    }

    #endregion

    #region File

    public delegate void DownloadMemoryHandler(byte[] data, int code, string message);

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
        Invoke(requestId, () => NativeUploadFromLocal(relativePath, requestId));
    }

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
        Invoke(requestId, () => NativeDownloadToLocal(relativePath, requestId));
    }

    public static void HasUploaded(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeHasUploaded(relativePath, requestId));
    }

    public static void RemoveUploadedFile(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeRemoveUploadedFile(relativePath, requestId));
    }

    public static void RemoveLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeRemoveLocal(relativePath, requestId));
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
        Invoke(requestId, () => NativeHasLocal(relativePath, requestId));
    }

    public static void CreateFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeCreateFolder(relativePath, requestId));
    }

    public static void RemoveFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeRemoveFolder(relativePath, requestId));
    }

    public static void GetFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        Invoke(requestId, () => NativeGetFolder(relativePath, requestId));
    }

    #endregion
}
