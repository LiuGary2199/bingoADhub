using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 经验宝箱
/// </summary>
namespace zeta_framework
{

    public class BogArcMeat : IMeat
    {
        public static BogArcMeat Instance;

        public Dictionary<string, BogArc> Thumb;    // key:宝箱id

        public BogArcMeat(JsonData setting)
        {
            if (Instance == null)
            {
                Instance = this;
            }

            Thumb = new();
            if (setting != null)
            {
                List<ExpBoxDB> boxList = JsonMapper.ToObject<List<ExpBoxDB>>(setting.ToJson());
                Dictionary<string, List<ExpBoxDB>> boxSettings = new();
                boxList.ForEach(box =>
                {
                    string Net= box.Owe_Up;
                    if (!Thumb.ContainsKey(Net))
                    {
                        Thumb.Add(Net, new BogArc());
                    }
                    if (!boxSettings.ContainsKey(Net))
                    {
                        boxSettings.Add(Net, new List<ExpBoxDB>());
                    }
                    boxSettings[Net].Add(box);
                });
                foreach (string key in Thumb.Keys)
                {
                    Thumb[key].BetWorshipEarn(boxSettings[key]);
                }
            }
        }

        public void Flue(JsonData data)
        {
            foreach (string box_id in Thumb.Keys)
            {
                Thumb[box_id].BetEarn(data != null && data.ContainsKey(box_id) ? data[box_id] : null);
            }
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            foreach (string box_id in Thumb.Keys)
            {
                Weld.Add(box_id, Thumb[box_id].Weld);
            }

            return Weld;
        }


        public BogArc CatArcEarnAxTo(string box_id)
        {
            Thumb.TryGetValue(box_id, out BogArc data);
            return data;
        }
    }

}