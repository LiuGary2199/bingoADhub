using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    /// <summary>
    /// 无尽宝藏
    /// </summary>
    public class OmissionPredictDiffusesMeat : Omission
    {
        public static OmissionPredictDiffusesMeat Instance;

        public List<ActivityEndlessTreasureDB> OceaniaScreening;

        private int CascadeBoule;   // 当前待领取的奖励序号（从0开始）
        private int CascadeCoarseAdept; // 存档中参加的活动期数

        public int VibrantBoule        {
            get
            {
                return CascadeBoule;
            }
        }

        public OmissionPredictDiffusesMeat()
        {
            Instance ??= this;
        }

        /// <summary>
        /// 初始化无尽宝藏的设置
        /// </summary>
        /// <param name="setting"></param>
        public override void BetWorship(JsonData setting)
        {
            if (setting != null)
            {
                OceaniaScreening = JsonMapper.ToObject<List<ActivityEndlessTreasureDB>>(setting.ToJson());
            }
            else
            {
                OceaniaScreening = new();
            }
        }

        /// <summary>
        /// 初始化存档
        /// </summary>
        /// <param name="_data"></param>
        public override void BetEarn(JsonData _data)
        {
            base.BetEarn(_data != null && _data.ContainsKey("data") ? _data["data"] : null);
            // 判断是否为新一期活动，是否需要重置待领取的奖励序号
            CascadeCoarseAdept = _data != null && _data.ContainsKey("attendTime") ? int.Parse(_data["attendTime"].ToString()) : 0;
            CascadeBoule = CascadeCoarseAdept == CoarseAdept && _data != null && _data.ContainsKey("currentIndex") ? int.Parse(_data["currentIndex"].ToString()) : 0;
        }

        public override object CatEarn()
        {
            Dictionary<string, object> Weld= new()
            {
                { "data", base.CatEarn() },
                { "attendTime", CascadeCoarseAdept },
                { "currentIndex", CascadeBoule }
            };
            return Weld;
        }

        // 领取奖励
        public void DouseTycoon()
        {
            ActivityEndlessTreasureDB itemDB = OceaniaScreening[CascadeCoarseAdept];
            // 在商店中配置的奖励，购买时已发放奖励，所以此处只需要给shop_id为空的配置发放奖励
            if (string.IsNullOrEmpty(itemDB.What_Up))
            {
                if (!string.IsNullOrEmpty(itemDB.Antiquity_Up))
                {
                    FireballMeat.Instance.MudPushKrill(itemDB.Antiquity_Up);
                }
                else if (!string.IsNullOrEmpty(itemDB.Vest_Up))
                {
                    FireballMeat.Instance.MudPushToxic(itemDB.Vest_Up, itemDB.Vest_Bat);
                }
            }

            CascadeBoule++;
            EarnMedical.Instance.PortEarn();
        }
    }
}

