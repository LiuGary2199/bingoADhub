using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum UrbanCent
{
    Success,
    GoldNotEnough,
    DiamondNotEnouth,
    OutOfStock,
    PurchaseFailed,
    ExpNotEnouth,
    HealthNotEnough
}

public static class ErrorCodeMessage
{
    private static readonly Dictionary<UrbanCent, string> Stun= new Dictionary<UrbanCent, string>
    {
        { UrbanCent.Success, "操作成功" },
        { UrbanCent.GoldNotEnough, "金币不足" },
        { UrbanCent.DiamondNotEnouth, "钻石不足" },
        { UrbanCent.OutOfStock, "库存不足" },
        { UrbanCent.PurchaseFailed, "支付失败" },
        { UrbanCent.ExpNotEnouth, "经验不足" },
        { UrbanCent.HealthNotEnough, "体力不足" }
    };

    public static string CatCleaner(UrbanCent errorCode)
    {
        if (Stun.TryGetValue(errorCode, out string msg))
        {
            return msg;
        }
        return errorCode.ToString(); // 如果没有找到对应的描述，返回枚举值的字符串表示
    }
}
