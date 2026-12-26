using System;
using System.Collections.Generic;

/// <summary>
/// 商城数据结构，与 H5 `src/scripts/index.ts` 导出的 mall 模型对齐（类型名首字母大写）。
/// 字段名与 mall-models.ts 一致（camelCase），服务端返回 JSON 可直接用 JsonUtility 反序列化。
/// `MallPurchaseCounts` 例外：对应 H5 的 `Record<string, number>`，是动态 key 映射，
/// JsonUtility 不支持 Dictionary，反序列化需手写或换 JSON 库。
/// </summary>

/// <summary>商品列表项（getProducts 的 data 元素）</summary>
[Serializable]
public class MallProduct
{
    /// <summary>商品数字主键，购买与按 goodsId 查找用</summary>
    public int id;

    /// <summary>商品编号</summary>
    public string productId;

    /// <summary>商品名</summary>
    public string name;

    /// <summary>商品类型；业务固定使用 4，实测 testing 数据出现 0/2/3/4 且部分商品缺失；SDK 不消费，缺省 0</summary>
    public int type;

    /// <summary>购买次数类型：1 单次 / 2 多次</summary>
    public int payType;

    /// <summary>单价</summary>
    public int price;

    /// <summary>子商品列表，实测为 `[{ id, total }]`，未配置时 `[]`</summary>
    public MallProductChild[] childrenList;
}

/// <summary>子商品</summary>
[Serializable]
public class MallProductChild
{
    /// <summary>子商品 id</summary>
    public int id;

    /// <summary>金额</summary>
    public int total;
}

/// <summary>双币余额：作品币 + 金马尼</summary>
[Serializable]
public class MallBalance
{
    /// <summary>本作品可用作品币量</summary>
    public int coin;

    /// <summary>账户金马尼可用量</summary>
    public int tianma;
}

/// <summary>用户购买记录：productId → 购买次数，记录每个商品对应的购买次数（对应 H5 的 `Record&lt;string, number&gt;`）</summary>
public sealed class MallPurchaseCounts : Dictionary<string, int>
{
}
