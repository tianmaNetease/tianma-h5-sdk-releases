using UnityEngine;
using UnityEngine.Scripting;

/// <summary>接收 jslib 通过 SendMessage 回传的 `requestId|结果`</summary>
[Preserve]
public class TianmaH5SDKReceiver : MonoBehaviour
{
    [Preserve]
    public void OnResult(string payload) => TianmaH5SDK.DispatchPayload(payload);
}
