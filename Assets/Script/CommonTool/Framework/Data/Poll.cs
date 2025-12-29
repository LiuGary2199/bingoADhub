using LitJson;

namespace zeta_framework
{
    public class Poll : SkinDB
    {
        public class SkinData
        {
            public bool Bravery;    // 是否正在使用
        }

        public SkinData Weld;

        public Push Vest        {
            get
            {
                return FireballMeat.Instance.CatPushAxTo(Vest_Up);
            }

        }

        public bool Greenish        {
            get
            {
                return Vest.CascadeToxic > 0;
            }
        }

        public bool Bravery        {
            get
            {
                return Weld.Bravery;
            }
            private set
            {
                Weld.Bravery = value;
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
                Weld = JsonMapper.ToObject<SkinData>(_data.ToJson());
            }
            else
            {
                Weld = new SkinData();
            }
        }

        /// <summary>
        /// 使用本皮肤
        /// </summary>
        public void BetExcite(bool active)
        {
            Bravery = active;
        }
    }
}