using System;
using System.Runtime.InteropServices;

/// <summary>
/// 与 jslib 的 Native 契约：每个 EntryPoint 对应 `TianmaH5SDK.jslib` 的同名函数。
/// 这里只有 DllImport 与编辑器空实现，不含任何业务逻辑。
/// 切换 SDK 版本时只改本文件与 jslib，对外 API 和内部实现保持不变。
/// </summary>
public static partial class TianmaH5SDK
{
    #region Native Imports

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
    [DllImport("__Internal", EntryPoint = "updateSplashProgress")]
    private static extern void NativeUpdateSplashProgress(float progress);
#else
    private static void NativeUpdateSplashProgress(float progress) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "trackEvent")]
    private static extern void NativeTrackEvent(string eventName, string paramsJson);
#else
    private static void NativeTrackEvent(string eventName, string paramsJson) { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "openPostGameRecommend")]
    private static extern void NativeOpenPostGameRecommend();
#else
    private static void NativeOpenPostGameRecommend() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "onPostGameReplayListener")]
    private static extern void NativeOnPostGameReplayListener();
#else
    private static void NativeOnPostGameReplayListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "offPostGameReplayListener")]
    private static extern void NativeOffPostGameReplayListener();
#else
    private static void NativeOffPostGameReplayListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "onPostGameStoryTreeListener")]
    private static extern void NativeOnPostGameStoryTreeListener();
#else
    private static void NativeOnPostGameStoryTreeListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "offPostGameStoryTreeListener")]
    private static extern void NativeOffPostGameStoryTreeListener();
#else
    private static void NativeOffPostGameStoryTreeListener() { }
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

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "onTrialPausedListener")]
    private static extern void NativeOnTrialPausedListener();
#else
    private static void NativeOnTrialPausedListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "offTrialPausedListener")]
    private static extern void NativeOffTrialPausedListener();
#else
    private static void NativeOffTrialPausedListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "onTrialResumedListener")]
    private static extern void NativeOnTrialResumedListener();
#else
    private static void NativeOnTrialResumedListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "offTrialResumedListener")]
    private static extern void NativeOffTrialResumedListener();
#else
    private static void NativeOffTrialResumedListener() { }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal", EntryPoint = "initPlayerResources")]
    private static extern void NativeInitPlayerResources(string vidsJson, uint requestId);
#else
    private static void NativeInitPlayerResources(string vidsJson, uint requestId) { }
#endif

    #endregion
}
