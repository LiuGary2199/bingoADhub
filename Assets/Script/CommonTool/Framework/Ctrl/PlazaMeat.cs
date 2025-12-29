using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 关卡管理
/// </summary>
namespace zeta_framework
{
    public class PlazaMeat : IMeat
    {
        public static PlazaMeat Instance;

        private Dictionary<string, Plaza> MilkyArc;

        private int CascadePlazaBoule;   // 当前关卡序号，从0开始
        public int AgePlazaBoule;       // 最大过关数（主线程关卡进度）

        private int CostlyReef;    // 记录一下开始当前关卡消耗的体力，如果开始时是无限体力状态

        public PlazaMeat()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            MilkyArc = new();
            CascadePlazaBoule = 0;
            AgePlazaBoule = 0;
        }

        /// <summary>
        /// 初始化存档数据
        /// </summary>
        /// <param name="data"></param>
        public void Flue(JsonData data)
        {
            // 当前关卡存档
            if (data != null && data.ContainsKey("maxLevelIndex"))
            {
                AgePlazaBoule = int.Parse(data["maxLevelIndex"].ToString());
            }

            if (data != null && data.ContainsKey("levels"))
            {
                JsonData levelData = data["levels"];
                foreach(string key in levelData.Keys)
                {
                    Plaza Milky= new();
                    Milky.BetEarn(levelData[key]);
                    MilkyArc.Add(key, Milky);
                }
            }
        }

        /// <summary>
        /// 序列化需要存档的数据
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            Weld.Add("maxLevelIndex", AgePlazaBoule);
            Dictionary<string, object> levelData = new();
            foreach(string key in MilkyArc.Keys)
            {
                levelData.Add(key, MilkyArc[key].Weld);
            }
            Weld.Add("levels", levelData);
            return Weld;
        }

        /// <summary>
        /// 开始关卡
        /// </summary>
        /// <param name="levelIndex">如果参数传-1，表示为主线关卡</param>
        public UrbanCent BeardPlaza(int levelIndex = -1)
        {
            if (!TravelMeat.Instance.OrTravelEnough(EasyWorshipMeat.Instance.Costly_Drum))
            {
                return UrbanCent.HealthNotEnough;
            }
            if (levelIndex == -1)
            {
                // 主进程
                CascadePlazaBoule = AgePlazaBoule;
            }
            else
            {
                CascadePlazaBoule = levelIndex;
            }

            if (AgePlazaBoule < levelIndex)
            {
                AgePlazaBoule = levelIndex;
            }

            // 扣除体力
            if (TravelMeat.Instance.OrWatershedCrash())
            {
                // 无限体力状态，不扣除体力
                CostlyReef = 0;
            }
            else
            {
                TravelMeat.Instance.HueTravel(EasyWorshipMeat.Instance.Costly_Drum);
            }
            
            // 关卡增加一次开始次数
            if (!MilkyArc.ContainsKey(CascadePlazaBoule.ToString()))
            {
                MilkyArc.Add(CascadePlazaBoule.ToString(), new Plaza());
            }
            MilkyArc[CascadePlazaBoule.ToString()].MudBeardAdept();

            return UrbanCent.Success;
        }

        /// <summary>
        /// 过关成功
        /// </summary>
        public virtual void PlazaPronoun()
        {
            if (CascadePlazaBoule == AgePlazaBoule)
            {
                // 主线进程，自动增加一点经验值
                AgePlazaBoule++;
                CleanerHeydayLogic.CatPlethora().Wave(CWealth.So_PlazaFeePlazaCandid);
                FireballMeat.Instance.MudPushToxic(FireballMeat.Instance.Pul, 1);
                // 增加连胜值
                FireballMeat.Instance.MudPushToxic(FireballMeat.Instance.Implausible_Vast, 1);
            }
            // 恢复体力
            TravelMeat.Instance.MudTravel(CostlyReef);
            // 关卡增加一次过关成功次数
            MilkyArc[CascadePlazaBoule.ToString()].MudPronounAdept();
            // 存档
            EarnMedical.Instance.PortEarn();
        }

        /// <summary>
        /// 过关失败
        /// </summary>
        public virtual void PlazaChug()
        {
            // 连胜数值清零
            FireballMeat.Instance.BetPushToxic(FireballMeat.Instance.Implausible_Vast, 0);
        }
    }
}
