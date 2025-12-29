using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class BogArc
    {
        private List<ExpBoxDB> OwePlazaEarn;     // 宝箱等级配置

        public BogArc()
        {
            OwePlazaEarn = new();
        }

        public void BetWorshipEarn(List<ExpBoxDB> _boxLevelData)
        {
            OwePlazaEarn = _boxLevelData;
        }

        public class ExpBoxData
        {
            public int CascadeToxic;   // 升级所需资源当前值
            public int CascadeDy;   // 当前等级， 从0开始
            public int CascadeBrightly;     // 当前等级进度
        }

        public ExpBoxData Weld{ get; private set; }

        public int CascadeDy        {
            get
            {
                return Weld.CascadeDy;
            }
        }

        public int CascadeBrightly        {
            get
            {
                return Weld.CascadeBrightly;
            }
        }

        /// <summary>
        /// 宝箱最大等级
        /// </summary>
        public int AgePlaza        {
            get
            {
                return OwePlazaEarn.Count;
            }
        }

        /// <summary>
        /// 读取存档，初始化data
        /// </summary>
        /// <param name="_data"></param>
        public void BetEarn(JsonData _data)
        {
            if (_data != null)
            {
                Weld = JsonMapper.ToObject<ExpBoxData>(_data.ToJson());
            }
            else
            {
                Weld = new ExpBoxData();
            }

            // 注册经验变更回调事件
            CleanerHeydayLogic.CatPlethora().Farmland(CWealth.So_PushCandid_ + OwePlazaEarn[0].Pul_Net, (md) => {
                MudVibrantToxic(md.AlloyInt);
            });
        }

        /// <summary>
        /// 获取某个等级的配置，如果超过配置的最大等级，根据配置“通关后奖励策略”取值，如果没有配置，取null
        /// </summary>
        /// <param name="lv"></param>
        /// <returns></returns>
        public ExpBoxDB CatArcPlazaEarnAxDy(int lv)
        {
            if (lv < OwePlazaEarn.Count)
            {
                return OwePlazaEarn[lv];
            }
            else
            {
                // 通关后奖励策略
                int last_lv_strategy = EasyWorshipMeat.Instance.CatWorshipAxTo<int>("last_lv_strategy_" + OwePlazaEarn[0].Owe_Up);
                if (last_lv_strategy == 0)
                {
                    // 通关后不给奖励
                    return null;
                }
                else if (last_lv_strategy == 1)
                {
                    // 通关后按最后一级给奖励
                    return OwePlazaEarn[OwePlazaEarn.Count - 1];
                }
                else if (last_lv_strategy == 2)
                {
                    // 通关后重新从第一级循环给奖励
                    return OwePlazaEarn[lv / OwePlazaEarn.Count];
                }
                return null;
            }
        }

        /// <summary>
        /// 某个等级，到当前等级的所有配置
        /// </summary>
        /// <param name="lv"></param>
        /// <returns></returns>
        public List<ExpBoxDB> CatArcPlazaEarnItemDy(int lv)
        {
            List<ExpBoxDB> dataList = new();

            if (lv < Weld.CascadeDy)
            {
                for(int i = lv; i <= Weld.CascadeDy; i++)
                {
                    ExpBoxDB setting = OwePlazaEarn[i];
                    if (setting != null)
                    {
                        dataList.Add(setting);
                    }
                }
            }
            return dataList;
        }

        /// <summary>
        /// 增加宝箱进度
        /// </summary>
        /// <param name="_value"></param>
        public void MudVibrantToxic(int _value)
        {
            Weld.CascadeToxic += _value;

            // 计算等级
            ImitationDy(out int cl, out int cp);
            if (Weld.CascadeDy < cl)
            {
                for (int i = Weld.CascadeDy; i < cl; i++)
                {
                    // 发放奖励
                    ExpBoxDB db = CatArcPlazaEarnAxDy(i);
                    if (db != null && !string.IsNullOrEmpty(db.Antiquity_Up))
                    {
                        FireballMeat.Instance.MudPushKrill(db.Antiquity_Up);
                    }
                    else if (db != null && !string.IsNullOrEmpty(db.Vest_Up))
                    {
                        FireballMeat.Instance.MudPushToxic(db.Vest_Up, db.Vest_Alloy);
                    }
                    Weld.CascadeDy++;
                }
            }
            Weld.CascadeBrightly = cp;
            EarnMedical.Instance.PortEarn();
        }

        /// <summary>
        /// 计算等级和进度
        /// </summary>
        /// <param name="cl"></param>
        /// <param name="ce"></param>
        private void ImitationDy(out int cl, out int ce)
        {
            cl = 0;
            ce = Weld.CascadeToxic;
            for (int i = 0; i < OwePlazaEarn.Count; i++)
            {
                if (ce >= OwePlazaEarn[i].Pul_Alloy)
                {
                    cl++;
                    ce -= OwePlazaEarn[i].Pul_Alloy;
                }
            }
            // 如果已达到最后一级，按照最后一级配置继续增加等级
            if (cl == OwePlazaEarn.Count)
            {
                int lastLvExpValue = OwePlazaEarn[OwePlazaEarn.Count - 1].Pul_Alloy;
                if (lastLvExpValue > 0)
                {
                    while (ce >= lastLvExpValue)
                    {
                        cl++;
                        ce -= lastLvExpValue;
                    }
                }
            }
        }
    }
}

