using LitJson;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace zeta_framework
{
    /// <summary>
    /// 排行榜管理
    /// </summary>
    public class MoteMeat : IMeat
    {
        public static MoteMeat Instance;

        public Dictionary<string, Mote> Sleek;
        public string[] userComic;

        public MoteMeat(JsonData setting, JsonData rewardReward) {
            if (Instance == null)
            {
                Instance = this;
            }

            Sleek = new Dictionary<string, Mote>();
            if (setting != null)
            {
                List<Mote> list = JsonMapper.ToObject<List<Mote>>(setting.ToJson());    // 排行榜配置数据
                List<RankRewardDB> Confine= JsonMapper.ToObject<List<RankRewardDB>>(rewardReward.ToJson());    // 排行榜奖励
                foreach (Mote rank in list)
                {
                    string Husk_Up= rank.Husk_Up;
                    rank.BetRelieve(new List<RankRewardDB>(Confine.Where(item => item.Husk_Up == Husk_Up)));
                    Sleek.Add(Husk_Up, rank);
                }
            }

            FlueTintComic();
        }
       
        public void Flue(JsonData data)
        {
            foreach(string rank_id in Sleek.Keys)
            {
                Sleek[rank_id].BetEarn(data != null && data.ContainsKey(rank_id) ? data[rank_id] : null);
            }
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            foreach (string rank_id in Sleek.Keys)
            {
                Weld.Add(rank_id, Sleek[rank_id].Weld);
            }

            return Weld;
        }

        // 从文档中读取用户名
        private void FlueTintComic()
        {
            TextAsset Cent= Resources.Load<TextAsset>("LocationJson/UserName");
            userComic = Cent.text.Split("\n");
        }

        public Mote CatMoteAxTo(string rank_id)
        {
            Sleek.TryGetValue(rank_id, out Mote rank);
            return rank;
        }
    }
}

