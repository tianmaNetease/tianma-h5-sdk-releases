using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 内部实现：requestId 登记、回传分发、字节结果与错误出口。
/// 协议与 jslib 对齐，业务无感知；对外接口见 `TianmaH5SDK.cs`。
/// </summary>
public static partial class TianmaH5SDK
{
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

    /// <summary>Init 时初始化环境：清空旧挂起回调并确保接收器常驻</summary>
    private static void InitializeEnvironment()
    {
        // 不重置 requestId 计数：清理后在途结果仍可能到达，
        // 复用 id 会让旧结果落到新调用上
        Pending.Clear();
        var target = GameObject.Find("TianmaH5SDKReceiver");
        if (target == null) target = new GameObject("TianmaH5SDKReceiver");
        if (target.GetComponent<TianmaH5SDKReceiver>() == null)
            target.AddComponent<TianmaH5SDKReceiver>();
        // DontDestroyOnLoad 只对根对象生效；接收器若挂在父节点下，先提到根上
        if (target.transform.parent != null) target.transform.SetParent(null);
        UnityEngine.Object.DontDestroyOnLoad(target);
    }

    /// <summary>生成单次调用 id；单调递增</summary>
    private static uint NextRequestId()
    {
        unchecked
        {
            _nextRequestId++;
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

    /// <summary>解析 jslib 通过 SendMessage 回传的 `requestId|结果`</summary>
    internal static void DispatchPayload(string payload)
    {
        if (string.IsNullOrEmpty(payload))
        {
            ReportBridgeError("空结果");
            return;
        }
        var separator = payload.IndexOf('|');
        if (separator <= 0 || !uint.TryParse(payload.Substring(0, separator), out var requestId))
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

    /// <summary>字节结果堆释放的统一出口：只有拿到有效正地址才释放</summary>
    private static void FreeDownloadBuffer(int ptr)
    {
        if (ptr > 0) NativeFreeDownloadBuffer(new IntPtr(ptr));
    }

    /// <summary>
    /// 挂起表中没有对应请求的孤立结果：字节结果里还带着 WASM 堆指针，先释放再报错
    /// </summary>
    private static void ReportOrphanResult(string result)
    {
        // 错误载荷 `e|code|ptr|message` 里的堆地址也要释放
        if (TryParseMemoryError(result, out _, out var errorPtr, out _))
        {
            FreeDownloadBuffer(errorPtr);
            ReportBridgeError(result);
            return;
        }

        var split = result.IndexOf('|');
        int ptr;
        // 先解析前导 ptr：长度缺失 / 非法时也要释放，避免畸形 `ptr|length` 泄漏堆
        if (
            split > 0 &&
            int.TryParse(
                result.Substring(0, split),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out ptr
            )
        )
        {
            FreeDownloadBuffer(ptr);
        }
        ReportBridgeError(result);
    }

    /// <summary>同步执行 native 调用；异常统一转 -999 回调并清理挂起，避免回调悬挂</summary>
    private static void Invoke(uint requestId, Action call)
    {
        try
        {
            call();
        }
        catch (Exception error)
        {
            Fail(requestId, error.Message);
        }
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

    /// <summary>桥错误统一出口；全局回调载荷保证是 SDKResult JSON</summary>
    private static void ReportBridgeError(string raw)
    {
        // jslib 的 requestId=0 错误已经是 JSON；本地畸形载荷包装成 -999，保证事件载荷统一
        var json = raw.StartsWith("{", StringComparison.Ordinal)
            ? raw
            : FailureJson(raw);
        Debug.LogError($"[TianmaH5SDK] bridge error: {json}");
        _onBridgeError?.Invoke(json);
    }

    private static string FailureJson(string message)
    {
        return JsonUtility.ToJson(new SdkFailureResult
        {
            ok = false,
            code = -999,
            message = message,
        });
    }

    /// <summary>解析字节错误 `e|code|ptr|message`；不是错误文本返回 false</summary>
    private static bool TryParseMemoryError(
        string text,
        out int code,
        out int ptr,
        out string message
    )
    {
        code = -999;
        ptr = 0;
        message = text;
        if (text.Length < 2 || text[0] != 'e' || text[1] != '|') return false;
        var first = text.IndexOf('|', 2);
        var second = first > 0 ? text.IndexOf('|', first + 1) : -1;
        if (first <= 2 || second <= first) return true;
        int parsedCode;
        code = int.TryParse(
            text.Substring(2, first - 2),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out parsedCode
        )
            ? parsedCode
            : -999;
        int parsedPtr;
        ptr = int.TryParse(
            text.Substring(first + 1, second - first - 1),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out parsedPtr
        )
            ? parsedPtr
            : 0;
        message = text.Substring(second + 1);
        return true;
    }

    /// <summary>字节结果：`ptr|length` 或 `e|code|ptr|message`，全程不解析 JSON</summary>
    private static void DispatchMemoryResult(
        string text,
        DownloadMemoryHandler handler
    )
    {
        if (TryParseMemoryError(text, out var code, out var errorPtr, out var message))
        {
            // 错误载荷里的堆地址也由 C# 统一释放
            FreeDownloadBuffer(errorPtr);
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
            FreeDownloadBuffer(ptr);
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
            FreeDownloadBuffer(ptr);
        }
    }
}

[Serializable]
internal class SdkFailureResult
{
    public bool ok;
    public int code;
    public string message;
}
