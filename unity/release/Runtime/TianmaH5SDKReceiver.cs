using UnityEngine;

/// <summary>接收 jslib SendMessage 返回的 SDK 结果</summary>
public class TianmaH5SDKReceiver : MonoBehaviour
{
    public void OnSDKBridgeError(string result) => TianmaH5SDK.DispatchBridgeError(result);
    public void OnInit(string result) => TianmaH5SDK.Dispatch("init", result);
    public void OnRecordPlay(string result) => TianmaH5SDK.Dispatch("recordPlay", result);
    public void OnGetProducts(string result) => TianmaH5SDK.Dispatch("getProducts", result);
    public void OnGetExchangeCoins(string result) => TianmaH5SDK.Dispatch("getExchangeCoins", result);
    public void OnGetBalance(string result) => TianmaH5SDK.Dispatch("getBalance", result);
    public void OnGetPurchaseCounts(string result) => TianmaH5SDK.Dispatch("getPurchaseCounts", result);
    public void OnIsAlreadyBought(string result) => TianmaH5SDK.Dispatch("isAlreadyBought", result);
    public void OnExchangeCoin(string result) => TianmaH5SDK.Dispatch("exchangeCoin", result);
    public void OnBuyGoods(string result) => TianmaH5SDK.Dispatch("buyGoods", result);
    public void OnGetPayOrderStatus(string result) => TianmaH5SDK.Dispatch("getPayOrderStatus", result);
    public void OnOpenCharge(string result) => TianmaH5SDK.Dispatch("openCharge", result);
    public void OnPayProduct(string result) => TianmaH5SDK.Dispatch("payProduct", result);
    public void OnUploadFromMemory(string result) => TianmaH5SDK.Dispatch("uploadFromMemory", result);
    public void OnUploadFromLocal(string result) => TianmaH5SDK.Dispatch("uploadFromLocal", result);
    public void OnDownloadToMemory(string result) => TianmaH5SDK.DispatchDownloadMemory(result);
    public void OnDownloadToLocal(string result) => TianmaH5SDK.Dispatch("downloadToLocal", result);
    public void OnRemoveUploadedFile(string result) => TianmaH5SDK.Dispatch("removeUploadedFile", result);
    public void OnRemoveLocal(string result) => TianmaH5SDK.Dispatch("removeLocal", result);
    public void OnWriteLocal(string result) => TianmaH5SDK.Dispatch("writeLocal", result);
    public void OnReadLocal(string result) => TianmaH5SDK.DispatchReadLocal(result);
    public void OnHasLocal(string result) => TianmaH5SDK.Dispatch("hasLocal", result);
    public void OnCreateFolder(string result) => TianmaH5SDK.Dispatch("createFolder", result);
    public void OnRemoveFolder(string result) => TianmaH5SDK.Dispatch("removeFolder", result);
    public void OnGetFolder(string result) => TianmaH5SDK.Dispatch("getFolder", result);
}
