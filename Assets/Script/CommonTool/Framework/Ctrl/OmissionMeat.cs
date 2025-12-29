using LitJson;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static zeta_framework.Omission;

/// <summary>
/// 活动管理
/// </summary>
namespace zeta_framework
{
    public class OmissionMeat : ActivityCtrlDB, IMeat
    {
        public static OmissionMeat Instance;

        public OmissionMeat()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        /// <summary>
        /// 每个活动初始化自己的配置
        /// </summary>
        /// <param name="setting"></param>
        public void CerealFarOmission(JsonData setting)
        {
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                object Negative= propertyInfo.GetValue(this);
                MethodInfo methodInfo = Negative.GetType().GetMethod("SetSetting");
                string Net= "Omission" + propertyInfo.Name;
                methodInfo.Invoke(Negative, new object[] { setting != null && setting.ContainsKey(Net) ? setting[Net] : null });
            }
        }

        /// <summary>
        /// 读取每个活动的存档
        /// </summary>
        /// <param name="data"></param>
        public void Flue(JsonData data)
        {
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                object Negative= propertyInfo.GetValue(this);
                MethodInfo methodInfo = Negative.GetType().GetMethod("SetData");
                string Net= propertyInfo.Name;
                methodInfo.Invoke(Negative, new object[] { data != null && data.ContainsKey(Net) ? data[Net] : null });
            }
        }

        public Dictionary<string, object> CatMedicinalEarn()
        {
            Dictionary<string, object> Weld= new();
            foreach (PropertyInfo property in GetType().GetProperties())
            {
                Omission Negative= (Omission)property.GetValue(this);
                Weld.Add(property.Name, Negative.CatEarn());
            }
            return Weld;
        }

        /// <summary>
        /// 根据活动id获取活动实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="activity_id"></param>
        /// <returns></returns>
        public T CatOmissionAxTo<T>(string activity_id)
        {
            return (T)GetType().GetProperty(activity_id).GetValue(this);
        }

        public List<Omission> CatVocational()
        {
            List<Omission> list = new List<Omission>();
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                list.Add((Omission)propertyInfo.GetValue(this));
            }
            return list;
        }

        public void BubbleOmissionCrash()
        {
            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                object Negative= propertyInfo.GetValue(this);
                MethodInfo methodInfo = Negative.GetType().GetMethod("CalculateState");
                methodInfo.Invoke(Negative, null);
            }
        }
    }

    /// <summary>
    /// 活动状态
    /// </summary>
    public enum ActivityState
    {
        None,
        NotOpen, // 活动未开启
        NotUnlock, // 活动未解锁
        NotAttend, // 本期还未参与
        Attending, // 参赛中
        NeedSettlement, // 已结束未结算
        Finished,   // 已结束已结算
    }
}
