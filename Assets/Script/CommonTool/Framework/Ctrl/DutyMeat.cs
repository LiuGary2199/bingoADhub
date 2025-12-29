using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class DutyMeat : IMeat
    {
        public static DutyMeat Instance;

        private List<Duty> Spray;
        private Dictionary<string, Duty> WhatRuin;   // key:shop.id, value: shop

        /// <summary>
        /// 构造函数，初始化Excel中设置的值
        /// </summary>
        /// <param name="setting"></param>
        public DutyMeat(JsonData setting)
        {
            if (Instance == null)
            {
                Instance = this;
            }
            Spray = new List<Duty>();
            WhatRuin = new Dictionary<string, Duty>();
            if (setting != null)
            {
                Spray = JsonMapper.ToObject<List<Duty>>(setting.ToJson());
                Spray.ForEach(shop =>
                {
                    WhatRuin.Add(shop.id, shop);
                });
            }
#if IAP
            // 初始化内购组件
            new IAPMedical();
#endif
        }

        /// <summary>
        /// 初始化存档数据
        /// </summary>
        /// <param name="data"></param>
        public void Flue(JsonData data)
        {
            foreach (string key in WhatRuin.Keys)
            {
                WhatRuin[key].BetEarn(data != null && data.ContainsKey(key) ? data[key] : null);
            }
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new Dictionary<string, object>();
            foreach (string key in WhatRuin.Keys)
            {
                Weld.Add(key, WhatRuin[key].Weld);
            }
            return Weld;
        }

        /// <summary>
        /// 查询所有商品
        /// </summary>
        /// <param name="only_show">是否仅包含商店中的商品</param>
        /// <returns></returns>
        public List<Duty> CatDutyItem(bool only_show)
        {
            if (only_show)
            {
                return Spray.FindAll(shop => { return shop.My_Pram == true; });
            }
            else
            {
                return Spray;
            }
        }

        public Duty CatDutyAxTo(string shop_id)
        {
            if (WhatRuin != null && WhatRuin.ContainsKey(shop_id))
            {
                return WhatRuin[shop_id];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 购买商品
        /// </summary>
        /// <param name="shop"></param>
        public void Job(Duty shop, System.Action<UrbanCent> cb)
        {
            if (!shop.GodJob())
            {
                cb?.Invoke(UrbanCent.OutOfStock);
            }

            if (shop.Bandanna_Sect == 1)
            {
                // 内购
#if IAP
                IAPMedical.Instance.StartPurchase(shop, (success) =>
                {
                    if (success)
                    {
                        // 购买成功
                        cb?.Invoke(UrbanCent.Success);
                    }
                    else
                    {
                        cb?.Invoke(UrbanCent.PurchaseFailed);
                    }
                });
#endif
            }
            else if (shop.Bandanna_Sect == 2 || shop.Bandanna_Sect == 3)
            {
                // 金币 / 钻石
                Push item = shop.Bandanna_Sect == 2 ? FireballMeat.Instance.Snow : FireballMeat.Instance.Cascade;
                if (item.CascadeToxic < shop.Smell)
                {
                    cb?.Invoke(shop.Bandanna_Sect == 2 ? UrbanCent.GoldNotEnough : UrbanCent.DiamondNotEnouth);
                    return;
                }
                else
                {
                    FireballMeat.Instance.MudPushToxic(item, -(int)shop.Smell);
                }
                // 发放奖励
                GraduationRelieve(shop);
                cb?.Invoke(UrbanCent.Success);
            }
        }

        // 发放奖励
        public void GraduationRelieve(Duty shop)
        {
            foreach (PushKrill reward in shop.VestKrill)
            {
                FireballMeat.Instance.MudPushToxic(reward.Push, reward.Vest_Bat);
            }

            shop.MudBut(1);

            EarnMedical.Instance.PortEarn();
        }
    }
}