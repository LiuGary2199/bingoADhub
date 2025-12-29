using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 去广告活动
/// </summary>

namespace zeta_framework
{
    public class OmissionTethysToMeat : Omission
    {
        public static OmissionTethysToMeat Instance;

        public const string DutyTo= "s_remove_ad"; // 去广告在商店中的配置(Duty)

        public OmissionTethysToMeat()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }


        /// <summary>
        /// 去广告功能是否已经生效
        /// </summary>
        /// <returns></returns>
        public bool OrHalite()
        {
            return FireballMeat.Instance.remove_It.CascadeToxic > 0;
        }

        /// <summary>
        /// 购买去广告
        /// </summary>
        /// <param name="cb"></param>
        public void Job(System.Action<UrbanCent> cb)
        {
            if (OrHalite())
            {
                cb?.Invoke(UrbanCent.Success);
            }

            Duty shopItem = DutyMeat.Instance.CatDutyAxTo(DutyTo);
            DutyMeat.Instance.Job(shopItem, (errorCode) => {
                if (errorCode == UrbanCent.Success)
                {
                    // 购买成功，给奖励
                    FireballMeat.Instance.MudPushKrill(shopItem.gp_And);
                    // 活动状态改为Finish
                    Perpetuate();
                    cb?.Invoke(UrbanCent.Success);
                }
                else
                {
                    // 购买失败，直接返回
                    cb?.Invoke(errorCode);
                }
            });
        }

        /// <summary>
        /// 去广告活动的所有奖励
        /// </summary>
        /// <returns></returns>
        public List<PushKrill> CatRelieve()
        {
            Duty shopItem = DutyMeat.Instance.CatDutyAxTo(DutyTo);
            return shopItem.VestKrill;
        }
    }
}

