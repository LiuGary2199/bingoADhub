using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class PushKrill : ItemGroupDB
    {
        public PushKrill()
        {

        }
        public PushKrill(string item_id, int item_num)
        {
            this.Vest_Up = item_id;
            this.Vest_Bat = item_num;
        }

        public Push Push=> (Push)FireballMeat.Instance.GetType().GetProperty(Vest_Up).GetValue(FireballMeat.Instance);

        public string PushButCup        {
            get
            {
                if (Vest_Up.Equals("unlimit_health"))
                {
                    // 无限体力需要转为分钟
                    return (Vest_Bat / 60) + "m";
                }
                return Vest_Bat.ToString();
            }
        }
    }
}

