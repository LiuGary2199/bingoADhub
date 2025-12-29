using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 每日签到
/// </summary>
namespace zeta_framework
{
    public class OmissionLeakyKillMeat : Omission
    {
        public static OmissionLeakyKillMeat Instance;

        private List<ActivityDailyGiftDB> PlainBoast;

        public OmissionLeakyKillMeat()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public override void BetWorship(JsonData setting)
        {
            if (setting != null)
            {
                PlainBoast = JsonMapper.ToObject<List<ActivityDailyGiftDB>>(setting.ToJson());
            }
            else
            {
                PlainBoast = new();
            }
        }


        /// <summary>
        /// 获取当前应该是第几天签到（从0开始）
        /// </summary>
        /// <returns></returns>
        public int CatVibrantBoule()
        {
            return CoarseAdept % PlainBoast.Count;
        }

        /// <summary>
        /// 获取每日签到所有配置
        /// </summary>
        /// <returns></returns>
        public List<ActivityDailyGiftDB> CatLayWorship()
        {
            return PlainBoast;
        }

        /// <summary>
        /// 获取第n天的奖励
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public List<PushKrill> CatTycoonAxBoule(int index)
        {
            List<PushKrill> Confine= new();
            ActivityDailyGiftDB dailyGift = PlainBoast[index];
            if (!string.IsNullOrEmpty(dailyGift.Antiquity_Up))
            {
                Confine.AddRange(FireballMeat.Instance.CatPushKrillAxTo(dailyGift.Antiquity_Up));
            }
            if (!string.IsNullOrEmpty(dailyGift.Vest_Up) && dailyGift.Vest_Bat > 0)
            {
                PushKrill VestKrill= new(dailyGift.Vest_Up, dailyGift.Vest_Bat);
                Confine.Add(VestKrill);
            }

            return Confine;
        }

        /// <summary>
        /// 领取签到奖励
        /// </summary>
        public void Pickaxe()
        {
            int index = CatVibrantBoule();
            List<PushKrill> Confine= CatTycoonAxBoule(index);
            FireballMeat.Instance.MudPushKrill(Confine);
            // 活动设置finish状态
            Perpetuate();
        }
    }
}

