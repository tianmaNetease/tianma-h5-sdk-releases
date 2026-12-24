using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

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
    private static Action _onPostGameReplay;
    private static Action _onPostGameStoryTree;

    /// <summary>启动校验；由业务按需手动调用，SDK 不会自动调用</summary>
    /// <param name="onResult">本次 init 的结果回调</param>
    /// <param name="onBridgeError">无归属的全局错误回调，载荷为 SDKResult JSON</param>
    public static void Init(Action<string> onResult, Action<string> onBridgeError)
    {
        InitializeEnvironment();
        _onBridgeError = onBridgeError;
        var requestId = Register(onResult);
        try
        {
            NativeInit(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    /// <summary>作品 id；未就绪或读取失败返回 -1</summary>
    public static int GetGameId() => NativeGetGameId();

    /// <summary>当前用户 uid；未就绪或读取失败返回 -1</summary>
    public static int GetUid() => NativeGetUid();

    /// <summary>更新启动页加载进度（0~100 的数字）；对应 H5 的 SDKResult&lt;null&gt;，同步调用</summary>
    public static void UpdateSplashProgress(float progress) =>
        NativeUpdateSplashProgress(progress);

    /// <summary>上报玩法场景事件（事件名 + params JSON 对象）；对应 H5 的 SDKResult&lt;null&gt;，同步调用</summary>
    public static void TrackEvent(string eventName, string paramsJson) =>
        NativeTrackEvent(eventName, paramsJson);

    /// <summary>打开局后推荐页；对应 H5 的 SDKResult&lt;null&gt;，同步调用</summary>
    public static void OpenPostGameRecommend() => NativeOpenPostGameRecommend();

    /// <summary>订阅局后推荐「重玩」事件（与播放器 on / off 风格一致，同引用去重）</summary>
    public static void OnPostGameReplayListener(Action callback)
    {
        if (callback == null) return;
        var wasEmpty = _onPostGameReplay == null;
        _onPostGameReplay -= callback;
        _onPostGameReplay += callback;
        if (wasEmpty) NativeOnPostGameReplayListener();
    }

    /// <summary>取消订阅局后推荐「重玩」事件（按引用卸载指定回调）</summary>
    public static void OffPostGameReplayListener(Action callback)
    {
        if (callback == null || _onPostGameReplay == null) return;
        _onPostGameReplay -= callback;
        if (_onPostGameReplay == null) NativeOffPostGameReplayListener();
    }

    /// <summary>订阅局后推荐「故事树」事件（与播放器 on / off 风格一致，同引用去重）</summary>
    public static void OnPostGameStoryTreeListener(Action callback)
    {
        if (callback == null) return;
        var wasEmpty = _onPostGameStoryTree == null;
        _onPostGameStoryTree -= callback;
        _onPostGameStoryTree += callback;
        if (wasEmpty) NativeOnPostGameStoryTreeListener();
    }

    /// <summary>取消订阅局后推荐「故事树」事件（按引用卸载指定回调）</summary>
    public static void OffPostGameStoryTreeListener(Action callback)
    {
        if (callback == null || _onPostGameStoryTree == null) return;
        _onPostGameStoryTree -= callback;
        if (_onPostGameStoryTree == null) NativeOffPostGameStoryTreeListener();
    }

    private static Action _onTrialPaused;

    /// <summary>订阅试玩暂停通知（同引用去重）</summary>
    public static void OnTrialPausedListener(Action callback)
    {
        if (callback == null) return;
        var wasEmpty = _onTrialPaused == null;
        _onTrialPaused -= callback;
        _onTrialPaused += callback;
        if (wasEmpty) NativeOnTrialPausedListener();
    }

    /// <summary>取消订阅试玩暂停通知（按引用卸载指定回调）</summary>
    public static void OffTrialPausedListener(Action callback)
    {
        if (callback == null || _onTrialPaused == null) return;
        _onTrialPaused -= callback;
        if (_onTrialPaused == null) NativeOffTrialPausedListener();
    }

    private static Action _onTrialResumed;

    /// <summary>订阅试玩恢复通知（同引用去重）</summary>
    public static void OnTrialResumedListener(Action callback)
    {
        if (callback == null) return;
        var wasEmpty = _onTrialResumed == null;
        _onTrialResumed -= callback;
        _onTrialResumed += callback;
        if (wasEmpty) NativeOnTrialResumedListener();
    }

    /// <summary>取消订阅试玩恢复通知（按引用卸载指定回调）</summary>
    public static void OffTrialResumedListener(Action callback)
    {
        if (callback == null || _onTrialResumed == null) return;
        _onTrialResumed -= callback;
        if (_onTrialResumed == null) NativeOffTrialResumedListener();
    }

    // JS Number.MAX_SAFE_INTEGER（2^53 - 1）：超出此范围的 long 经 JSON.parse 会丢失精度
    private const long MaxSafeJsInteger = 9007199254740991L;

    /// <summary>拉取指定 vid 列表的视频播放地址（Unity 侧只取播放地址，播放器与 UI 由 Unity 自行实现）</summary>
    public static void InitPlayerResources(long[] vids, Action<string> onResult)
    {
        if (vids == null || vids.Length == 0)
        {
            const string message = "InitPlayerResources 参数非法：vids 不能为空";
            Debug.LogError($"[TianmaH5SDK] {message}");
            onResult?.Invoke(FailureJson(message));
            return;
        }
        for (var i = 0; i < vids.Length; i++)
        {
            var vid = vids[i];
            if (vid <= 0 || vid > MaxSafeJsInteger)
            {
                var message = $"InitPlayerResources 参数非法：vids[{i}]={vid} 必须是 1~{MaxSafeJsInteger} 的 long 正整数（避免 32 位 int 溢出）";
                Debug.LogError($"[TianmaH5SDK] {message}");
                onResult?.Invoke(FailureJson(message));
                return;
            }
        }
        var vidsJson = FormatLongArrayJson(vids);
        var requestId = Register(onResult);
        try
        {
            NativeInitPlayerResources(vidsJson, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    // 单线程 WebGL 复用缓冲，避免 FormatLongArrayJson 产生临时 StringBuilder 与逐元素 ToString GC
    private static readonly StringBuilder LongArrayBuilder = new StringBuilder(64);
    private static readonly char[] LongDigits = new char[20];

    private static string FormatLongArrayJson(long[] values)
    {
        if (values == null || values.Length == 0) return "[]";
        LongArrayBuilder.Length = 0;
        try
        {
            LongArrayBuilder.Append('[');
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0) LongArrayBuilder.Append(',');
                AppendLong(LongArrayBuilder, values[i]);
            }
            LongArrayBuilder.Append(']');
            return LongArrayBuilder.ToString();
        }
        finally
        {
            LongArrayBuilder.Length = 0;
        }
    }

    private static void AppendLong(StringBuilder builder, long value)
    {
        if (value == 0)
        {
            builder.Append('0');
            return;
        }
        ulong remaining;
        if (value < 0)
        {
            builder.Append('-');
            remaining = unchecked((ulong)(-(value + 1)) + 1ul);
        }
        else
        {
            remaining = (ulong)value;
        }
        var count = 0;
        while (remaining > 0ul)
        {
            var next = remaining / 10ul;
            LongDigits[count++] = (char)('0' + (int)(remaining - next * 10ul));
            remaining = next;
        }
        for (var i = count - 1; i >= 0; i--)
        {
            builder.Append(LongDigits[i]);
        }
    }

    #region Mall

    public static void GetProducts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetProducts(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void GetExchangeCoins(Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetExchangeCoins(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void GetBalance(Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetBalance(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void GetPurchaseCounts(Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetPurchaseCounts(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void IsAlreadyBought(string productId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeIsAlreadyBought(productId, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static bool IsOnlyBuyOnce(string productJson) =>
        NativeIsOnlyBuyOnce(productJson) != 0;

    public static void ExchangeCoin(int coinId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeExchangeCoin(coinId, count, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void BuyGoods(int goodsId, int count, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeBuyGoods(goodsId, count, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void GetPayOrderStatus(int orderId, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetPayOrderStatus(orderId, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    /// <summary>拉起充值页；H5 桥固定传 0，回调金额值不使用</summary>
    public static void OpenCharge(Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeOpenCharge(requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void PayProduct(string productId, string name, string image, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativePayProductWithDisplay(productId, name, image, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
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
        try
        {
            NativeUploadFromLocal(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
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
        try
        {
            NativeDownloadToLocal(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void HasUploaded(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeHasUploaded(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void RemoveUploadedFile(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeRemoveUploadedFile(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void RemoveLocal(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeRemoveLocal(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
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
        try
        {
            NativeHasLocal(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void CreateFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeCreateFolder(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void RemoveFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeRemoveFolder(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    public static void GetFolder(string relativePath, Action<string> onResult)
    {
        var requestId = Register(onResult);
        try
        {
            NativeGetFolder(relativePath, requestId);
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
    }

    #endregion
}
