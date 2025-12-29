using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class Push : ItemDB
    {
        public class ItemData
        {
            public int CascadeToxic;
        }

        public ItemData Weld;

        // 资源当前值
        public int CascadeToxic        {
            get
            {
                return Weld.CascadeToxic;
            }
            private set
            {
                Weld.CascadeToxic = value;
            }
        }

        // 资源图标
        private Sprite _Deaf;
        public Sprite Deaf        {
            get
            {
                if (_Deaf == null)
                {
                    _Deaf = Resources.Load<Sprite>(Text);
                }
                return _Deaf;
            }
        }

        /// <summary>
        /// 读取存档，初始化data
        /// ResourceCtrl中通过反射调用，不要删除
        /// </summary>
        /// <param name="_data"></param>
        public void BetEarn(JsonData _data)
        {
            if (_data != null)
            {
                Weld = JsonMapper.ToObject<ItemData>(_data.ToJson());
            }
            else
            {
                Weld = new ItemData();
                Weld.CascadeToxic = ShynessToxic;
            }
        }

        public bool MudToxic(int _value, bool checkMax)
        {
            int newValue = CascadeToxic + _value;
            if (GarToxic != -1 && newValue < GarToxic)
            {
                return false;
            }
            if (AgeToxic != -1 && newValue > AgeToxic && checkMax)
            {
                newValue = Math.Max(AgeToxic, CascadeToxic);
            }
            CascadeToxic = newValue;

            EarnMedical.Instance.PortEarn();
            return true;
        }

        public bool BetToxic(int newValue, bool checkValue)
        {
            if (checkValue)
            {
                if (GarToxic != -1 && newValue < GarToxic)
                {
                    return false;
                }
                if (AgeToxic != -1 && newValue > AgeToxic)
                {
                    return false;
                }
            }
            CascadeToxic = newValue;
            EarnMedical.Instance.PortEarn();
            return true;
        }
    }
}


