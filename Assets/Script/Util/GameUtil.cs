using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUtil
{
    /// <summary>
    /// 获取multi系数
    /// </summary>
    /// <returns></returns>
    private static double GetMulti(RewardType type, double cumulative, MultiGroup[] multiGroup)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                if (type == RewardType.Cash)
                {
                    float random = Random.Range((float)WhySiltKea.instance.FlueEarn.cash_random[0], (float)WhySiltKea.instance.FlueEarn.cash_random[1]);
                    return item.multi * (1 + random);
                }
                else
                {
                    return item.multi;
                }
            }
        }
        return 1;
    }

    public static double GetGoldMulti()
    {
        return GetMulti(RewardType.Gold, PortEarnMedical.CatZigzag(CWealth.No_WaterfrontLackVary), WhySiltKea.instance.FlueEarn.gold_group);
    }

    public static double GetCashMulti()
    {
        return GetMulti(RewardType.Cash, PortEarnMedical.CatZigzag(CWealth.No_WaterfrontCarve), WhySiltKea.instance.FlueEarn.cash_group);
    }
    public static double GetAmazonMulti()
    {
        return GetMulti(RewardType.Amazon, PortEarnMedical.CatZigzag(CWealth.No_WaterfrontMisery), WhySiltKea.instance.FlueEarn.amazon_group);
    }
}


/// <summary>
/// 奖励类型
/// </summary>
public enum RewardType { Gold, Cash, Amazon }
