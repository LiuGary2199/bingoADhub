using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 体力管理
/// </summary>

namespace zeta_framework
{
    public class TravelMeat : IMeat
    {
        public static TravelMeat Instance;

        public long OnceBubbleRook;   // 上次体力更新时间
        private long MeteoroidRook;     // 无限体力终止时间

        public void Flue(JsonData data)
        {
            if (Instance == null)
            {
                Instance = this;
            }

            if (data != null)
            {
                OnceBubbleRook = data.ContainsKey("lastUpdateTime") ? long.Parse(data["lastUpdateTime"].ToString()) : 0;
                MeteoroidRook = data.ContainsKey("unlimitedTime") ? long.Parse(data["unlimitedTime"].ToString()) : 0;
            }
            // 计算当前体力
            CalcVibrantTravel();
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            Weld.Add("lastUpdateTime", OnceBubbleRook);
            Weld.Add("unlimitedTime", MeteoroidRook);
            return Weld;
        }

        /// <summary>
        /// 计算当前体力
        /// </summary>
        public void CalcVibrantTravel()
        {
            Push healthItem = FireballMeat.Instance.Costly;
            // 上次体力修改时间，到当前时间应该恢复的体力
            if (OnceBubbleRook == 0)
            {
                OnceBubbleRook = ChipAnew.Vibrant();
            }
            int diffHealth = (int)(ChipAnew.Vibrant() - OnceBubbleRook) / EasyWorshipMeat.Instance.Costly_Apparent_Computer;
            // 体力不能超过设置的最大值
            diffHealth = Mathf.Max(Mathf.Min(diffHealth, healthItem.AgeToxic - healthItem.CascadeToxic), 0);
            if (diffHealth > 0)
            {
                FireballMeat.Instance.MudPushToxic(FireballMeat.Instance.Costly, diffHealth);
            }

            if (OrFeed())
            {
                OnceBubbleRook = 0;
            }
            else
            {
                OnceBubbleRook = ChipAnew.Vibrant() - (ChipAnew.Vibrant() - OnceBubbleRook) % EasyWorshipMeat.Instance.Costly_Apparent_Computer;
            }
            EarnMedical.Instance.PortEarn();
        }

        /// <summary>
        /// 获取当前体力和倒计时
        /// </summary>
        /// <param name="health"></param>
        /// <param name="countdown"></param>
        public void CatVibrantTravel(out int health, out int countdown)
        {
            health = FireballMeat.Instance.Costly.CascadeToxic;
            if (OnceBubbleRook == 0)
            {
                countdown = EasyWorshipMeat.Instance.Costly_Apparent_Computer;
            }
            else
            {
                int health_recharge_interval = EasyWorshipMeat.Instance.Costly_Apparent_Computer;
                countdown = health_recharge_interval - (int)(ChipAnew.Vibrant() - OnceBubbleRook) % health_recharge_interval;
                countdown = countdown == 0 ? health_recharge_interval : countdown;
            }
        }

        /// <summary>
        /// 是否是无限体力状态
        /// </summary>
        /// <returns></returns>
        public bool OrWatershedCrash()
        {
            return MeteoroidRook > ChipAnew.Vibrant();
        }

        /// <summary>
        /// 无限体力倒计时
        /// </summary>
        /// <returns></returns>
        public int WatershedAborigine()
        {
            return (int)(MeteoroidRook - ChipAnew.Vibrant());
        }

        /// <summary>
        /// 体力是否已满
        /// </summary>
        /// <returns></returns>
        public bool OrFeed()
        {
            return FireballMeat.Instance.Costly.CascadeToxic >= FireballMeat.Instance.Costly.AgeToxic;
        }

        /// <summary>
        /// 扣除体力
        /// </summary>
        /// <returns></returns>
        public bool HueTravel(int num)
        {
            if (OrWatershedCrash())
            {
                return true;
            }
            CalcVibrantTravel();
            Push healthItem = FireballMeat.Instance.Costly;
            if (healthItem.CascadeToxic < num)
            {
                return false;
            }

            FireballMeat.Instance.MudPushToxic(healthItem, -num);
            EarnMedical.Instance.PortEarn();
            return true;
        }

        /// <summary>
        /// 恢复体力
        /// </summary>
        /// <param name="num"></param>
        public void MudTravel(int num)
        {
            FireballMeat.Instance.MudPushToxic(FireballMeat.Instance.Costly, num, true);
        }

        /// <summary>
        /// 增加无限体力时间
        /// </summary>
        /// <param name="value"></param>
        public void MudWatershedRook(int value)
        {
            long now = ChipAnew.Vibrant();
            if (MeteoroidRook < now)
            {
                MeteoroidRook = now + value;
            }
            else
            {
                MeteoroidRook += value;
            }
            // 存档
            EarnMedical.Instance.PortEarn();
        }

        /// <summary>
        /// 体力是否充足
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public bool OrTravelEnough(int num)
        {
            if (OrWatershedCrash())
            {
                return true;
            }
            CalcVibrantTravel();
            return FireballMeat.Instance.Costly.CascadeToxic >= num;
        }
    }
}
