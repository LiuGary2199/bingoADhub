using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace zeta_framework
{
    public class FireballMeat : ResourceDB, IMeat
    {
        public static FireballMeat Instance;

        public FireballMeat()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        /// <summary>
        /// 初始化存档数据
        /// </summary>
        /// <param name="data"></param>
        public void Flue(JsonData data)
        {
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                object item = propertyInfo.GetValue(this);
                MethodInfo methodInfo = item.GetType().GetMethod("SetData");
                string Net= propertyInfo.Name;
                methodInfo.Invoke(item, new object[] { data != null && data.ContainsKey(Net) ? data[Net] : null });
            }
        }

        /// <summary>
        /// 需要存档的数据
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new Dictionary<string, object>();
            foreach (PropertyInfo property in GetType().GetProperties())
            {
                Push item = (Push)property.GetValue(this);
                Weld.Add(property.Name, item.Weld);
            }
            return Weld;
        }

        /// <summary>
        /// 修改资源数值
        /// </summary>
        /// <param name="item">要修改的资源实例</param>
        /// <param name="_value">变化值</param>
        /// <param name="checkMax">是否检查最大值</param>
        /// <returns></returns>
        public bool MudPushToxic(Push item, int _value, bool checkMax = false)
        {
            bool addSuccess;
            if (item.id == ItemType.unlimit_health.ToString())
            {
                // 如果是增加无限体力，走体力管理的接口
                TravelMeat.Instance.MudWatershedRook(_value);
                addSuccess = true;
            }
            else
            {
                addSuccess = item.MudToxic(_value, checkMax);
            }
            if (addSuccess)
            {
                CleanerHeydayLogic.CatPlethora().Wave(CWealth.So_PushCandid_ + item.id, new CleanerEarn(_value));
            }
            return addSuccess;
        }
        public bool MudPushToxic(string item_id, int _value, bool checkMax = false)
        {
            return MudPushToxic(CatPushAxTo(item_id), _value, checkMax);
        }

        /// <summary>
        /// 发放奖励
        /// </summary>
        /// <param name="itemGroups"></param>
        public void MudPushKrill(List<PushKrill> itemGroups)
        {
            if (itemGroups != null)
            {
                foreach (PushKrill itemGroup in itemGroups)
                {
                    MudPushToxic(itemGroup.Push, itemGroup.Vest_Bat);
                }
            }
        }
        public void MudPushKrill(string itemgroup_id)
        {
            MudPushKrill(CatPushKrillAxTo(itemgroup_id));
        }

        /// <summary>
        /// 直接设置属性值
        /// </summary>
        /// <param name="item"></param>
        /// <param name="newValue"></param>
        /// <param name="checkValue"></param>
        public bool BetPushToxic(Push item, int newValue, bool checkValue = false)
        {
            int oldValue = item.CascadeToxic;
            bool success = item.BetToxic(newValue, checkValue);
            if (success)
            {
                CleanerHeydayLogic.CatPlethora().Wave(CWealth.So_PushCandid_ + item.id, new CleanerEarn(newValue - oldValue));
            }
            return success;
        }
        public bool BetPushToxic(string item_id, int newValue, bool checkValue = false)
        {
            Push item = CatPushAxTo(item_id);
            return BetPushToxic(item, newValue, checkValue);
        }

        /// <summary>
        /// 根据item_id获取资源对象
        /// </summary>
        /// <param name="item_id"></param>
        /// <returns></returns>
        public Push CatPushAxTo(string item_id)
        {
            return (Push)GetType().GetProperty(item_id).GetValue(this);
        }

        /// <summary>
        /// 根据itemgroup_id获取资源组
        /// </summary>
        /// <param name="itemgroup_id"></param>
        /// <returns></returns>
        public List<PushKrill> CatPushKrillAxTo(string itemgroup_id)
        {
            if (string.IsNullOrEmpty(itemgroup_id) || !PushKrillMeat.Instance.VestGroups.ContainsKey(itemgroup_id))
            {
                return null;
            }
            else
            {
                return PushKrillMeat.Instance.VestGroups[itemgroup_id];
            }
        }

        public List<PushKrill> CatPushKrillAxTon(string shop_id, string itemgroup_id, string item_id, int item_num)
        {
            if (!string.IsNullOrEmpty(shop_id))
            {
                Duty What= DutyMeat.Instance.CatDutyAxTo(shop_id);
                return What.VestKrill;
            }
            else if (!string.IsNullOrEmpty(itemgroup_id))
            {
                return CatPushKrillAxTo(itemgroup_id);
            }
            else
            {
                return new List<PushKrill>() { new(item_id, item_num) };
            }
        }
    }

    public enum ItemType
    {
        gold,
        diamond,
        health,
        unlimit_health,
        exp
    }
}
