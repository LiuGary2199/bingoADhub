using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class PollMeat : IMeat
    {
        public static PollMeat Instance;

        private List<Poll> Roman;
        private Dictionary<string, Poll> OdorRuin;     // 所有皮肤，key:皮肤id
        private Dictionary<string, List<Poll>> OdorUnify;  // 所有皮肤分类，key：皮肤分类
        private Dictionary<string, Poll> BotanyPoll;    // 当前使用的皮肤, key:皮肤分类

        /// <summary>
        /// 构造函数，初始化Excel中设置的值
        /// </summary>
        /// <param name="setting"></param>
        public PollMeat(JsonData setting)
        {
            if (Instance == null)
            {
                Instance = this;
            }
            Roman = new();
            OdorRuin = new();
            OdorUnify = new();
            BotanyPoll = new();
            if (setting != null)
            {
                Roman = JsonMapper.ToObject<List<Poll>>(setting.ToJson());
                Roman.ForEach(skin =>
                {
                    OdorRuin.Add(skin.Vest_Up, skin);
                    // 皮肤分类
                    if (!OdorUnify.ContainsKey(skin.Odor_Sect))
                    {
                        OdorUnify.Add(skin.Odor_Sect, new());
                    }
                    OdorUnify[skin.Odor_Sect].Add(skin);
                    // 当前正在使用的皮肤，默认使用第一个
                    if (!BotanyPoll.ContainsKey(skin.Odor_Sect))
                    {
                        BotanyPoll.Add(skin.Odor_Sect, skin);
                    }
                });
            }

            // 向资源管理器中注册经验变更回调事件
            CleanerHeydayLogic.CatPlethora().Farmland(CWealth.So_PushCandid_ + FireballMeat.Instance.Pul.id, (md) =>
            {
                PistonAxExp();
            });
        }

        /// <summary>
        /// 初始化存档数据
        /// </summary>
        /// <param name="data"></param>
        public void Flue(JsonData data)
        {
            foreach (string key in OdorRuin.Keys)
            {
                OdorRuin[key].BetEarn(data != null && data.ContainsKey(key) ? data[key] : null);
                // 当前使用中的皮肤
                if (data != null && data.ContainsKey(key) && data[key].ContainsKey("actived") && bool.Parse(data[key]["actived"].ToString()))
                {
                    ExcitePoll(OdorRuin[key]);
                }
            }
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            foreach (string key in OdorRuin.Keys)
            {
                Weld.Add(key, OdorRuin[key].Weld);
            }
            return Weld;
        }

        /// <summary>
        /// 获取所有所有分类及分类下的皮肤
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, List<Poll>> CatLayThereAxZone()
        {
            return OdorUnify;
        }

        /// <summary>
        /// 获取某个分类下的所有皮肤
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Poll> CatThereAxZone(string skin_type)
        {
            if (OdorUnify.ContainsKey(skin_type))
            {
                return OdorUnify[skin_type];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 解锁/购买皮肤
        /// </summary>
        /// <param name="skin"></param>
        /// <param name="cb"></param>
        public void PistonPoll(Poll skin, System.Action<UrbanCent> cb)
        {
            if (skin.Maiden_Sect == 1)
            {
                // 过关自动解锁
                int exp = FireballMeat.Instance.Pul.CascadeToxic + 1;
                if (int.Parse(skin.Maiden_Alloy) <= exp)
                {
                    FireballMeat.Instance.MudPushToxic(skin.Vest_Up, 1);
                    // 存档
                    EarnMedical.Instance.PortEarn();
                    cb?.Invoke(UrbanCent.Success);
                }
                else
                {
                    cb?.Invoke(UrbanCent.ExpNotEnouth);
                }

            }
            else if (skin.Maiden_Sect == 2)
            {
                // 金币解锁
                if (FireballMeat.Instance.Snow.CascadeToxic < int.Parse(skin.Maiden_Alloy))
                {
                    cb.Invoke(UrbanCent.GoldNotEnough);
                }
                else
                {
                    FireballMeat.Instance.MudPushToxic(FireballMeat.Instance.Snow, -int.Parse(skin.Maiden_Alloy));
                    FireballMeat.Instance.MudPushToxic(skin.Vest_Up, 1);
                    // 存档
                    EarnMedical.Instance.PortEarn();
                    cb?.Invoke(UrbanCent.Success);
                }
            }
            else if (skin.Maiden_Sect == 3)
            {
                // 购买解锁
                Duty What= DutyMeat.Instance.CatDutyAxTo(skin.Maiden_Alloy);
                DutyMeat.Instance.Job(What, (errorCode) =>
                {
                    cb?.Invoke(errorCode);
                });
            }
            else if (skin.Maiden_Sect == 4)
            {
                FireballMeat.Instance.MudPushToxic(skin.Vest_Up, 1);
                // 存档
                EarnMedical.Instance.PortEarn();
                cb?.Invoke(UrbanCent.Success);
            }
        }


        /// <summary>
        /// 使用某个皮肤
        /// </summary>
        /// <param name="skin"></param>
        /// <returns></returns>
        public bool ExcitePoll(Poll skin)
        {
            if (!skin.Greenish)
            {
                return false;
            }
            if (BotanyPoll != null && BotanyPoll.ContainsKey(skin.Odor_Sect))
            {
                BotanyPoll[skin.Odor_Sect].BetExcite(false);
            }
            skin.BetExcite(true);
            BotanyPoll[skin.Odor_Sect] = skin;
            // 存档
            EarnMedical.Instance.PortEarn();

            return true;
        }

        /// <summary>
        /// 用户经验变更后，查看是否有皮肤可以自动解锁
        /// </summary>
        private void PistonAxExp()
        {
            int exp = FireballMeat.Instance.Pul.CascadeToxic + 1;
            Roman.ForEach(skin =>
            {
                if (skin.Maiden_Sect == 1 && skin.Greenish && int.Parse(skin.Maiden_Alloy) <= exp)
                {
                    PistonPoll(skin, null);
                }
            });
        }
    }
}