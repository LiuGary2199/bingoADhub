using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class Duty : ShopDB
    {
        public class ShopData
        {
            public int CascadeBut;  // 已使用数量（仅对每日限购商品有效）
        }

        public ShopData Weld;

        public int CascadeBut        {
            get
            {
                return Weld.CascadeBut;
            }
            set
            {
                Weld.CascadeBut = value;
            }
        }

        public List<PushKrill> VestKrill        {
            get
            {
                if (string.IsNullOrEmpty(Antiquity_Up) || !PushKrillMeat.Instance.VestGroups.ContainsKey(Antiquity_Up))
                {
                    return null;
                }
                else
                {
                    return PushKrillMeat.Instance.VestGroups[Antiquity_Up];
                }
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
                Weld = JsonMapper.ToObject<ShopData>(_data.ToJson());
            }
            else
            {
                Weld = new ShopData();
            }
        }

        public bool MudBut(int _num = 1)
        {
            if (num > 0 && CascadeBut + _num > num)
            {
                return false;
            }
            else
            {
                CascadeBut += _num;
                return true;
            }
        }

        /// <summary>
        /// 该商品当前是否可购买
        /// </summary>
        /// <returns></returns>
        public bool GodJob(int _num = 1)
        {
            if (num > 0 && CascadeBut + _num > num)
            {
                // 是否已达到当天的限购数量
                return false;
            }
            //TODO 其他条件，比如是否解锁等

            return true;
        }
    }
}