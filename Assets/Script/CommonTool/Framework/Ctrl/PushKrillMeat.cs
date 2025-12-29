using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class PushKrillMeat
    {
        public static PushKrillMeat Instance;

        public Dictionary<string, List<PushKrill>> VestGroups;

        public PushKrillMeat(JsonData setting)
        {
            if (Instance == null)
            {
                Instance = this;
            }

            Dictionary<string, List<PushKrill>> VestGroups= new Dictionary<string, List<PushKrill>>();
            List<PushKrill> itemGroupList = JsonMapper.ToObject<List<PushKrill>>(setting.ToJson());
            foreach (PushKrill itemGroup in itemGroupList)
            {
                if (!VestGroups.ContainsKey(itemGroup.id))
                {
                    VestGroups.Add(itemGroup.id, new List<PushKrill>());
                }
                VestGroups[itemGroup.id].Add(itemGroup);
            }
            this.VestGroups = VestGroups;
        }

    }
}
