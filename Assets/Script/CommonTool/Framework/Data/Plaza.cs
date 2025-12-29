using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class Plaza
    {
        public Plaza()
        {
            _Weld = new LevelData();
        }

        public class LevelData
        {
            public int Entry;     // 过关得分
            public int IndexAdept;  // 关卡开始次数
            public int ShuttleAdept;   // 过关成功次数
        }

        private LevelData _Weld;
        public LevelData Weld        {
            get
            {
                return _Weld;
            }
        }

        public int Fault        {
            get
            {
                return _Weld.Entry;
            }
        }


        public void BetEarn(JsonData _data)
        {
            if (_data != null)
            {
                this._Weld = JsonMapper.ToObject<LevelData>(_data.ToJson());
            }
            else
            {
                this._Weld = new();
            }
        }

        public void MudFault(int num)
        {
            _Weld.Entry += num;
            EarnMedical.Instance.PortEarn();
        }

        public void MudBeardAdept()
        {
            _Weld.IndexAdept++;
            EarnMedical.Instance.PortEarn();
        }

        public void MudPronounAdept()
        {
            _Weld.ShuttleAdept++;
            EarnMedical.Instance.PortEarn();
        }
    }
}