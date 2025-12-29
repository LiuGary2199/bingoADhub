using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.AdaptivePerformance.Provider.AdaptivePerformanceSubsystemDescriptor;

public class SpinalAnew
{
    [HideInInspector] public static string Gather_AcademyCook; //归因渠道名称 由NetInfoMgr的CheckAdjustNetwork方法赋值
    static string Port_AP; //ApplePie的本地存档 存储第一次进入状态 未来不再受ApplePie开关影响
    static string VacuumCityCook= "pie"; //正常模式名称
    static string Resonator; //距离黑名单位置的距离 打点用
    static string Finish; //进审理由 打点用
    [HideInInspector] public static string SnowLys= ""; //判断流程 打点用

    public static bool OrPanic()
    {
        //测试
        // return true;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Port_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Port_AP)) //无本地存档 读取网络数据
            StintPeopleEarn();

        if (Port_AP != "P")
            return true;
        else
            return false;
    }
    public static void StintPeopleEarn() //读取网络数据 判断进入哪种游戏模式
    {
        string OtherChance = "NO"; //进审之后 是否还有可能变正常
        Port_AP = "P";
        if (WhySiltKea.instance.WealthEarn.apple_pie != VacuumCityCook) //审模式 
        {
            OtherChance = "YES";
            Port_AP = "A";
            if (string.IsNullOrEmpty(Finish))
                Finish = "ApplePie";
        }
        SnowLys = "0:" + Port_AP;
        //判断运营商信息
        if (WhySiltKea.instance.TintEarn != null && WhySiltKea.instance.TintEarn.IsHaveApple)
        {
            Port_AP = "A";
            if (string.IsNullOrEmpty(Finish))
                Finish = "HaveApple";
            SnowLys += "1:" + Port_AP;
        }
        if (WhySiltKea.instance.CharyVine != null)
        {
            //判断经纬度
            LocationData[] LocationDatas = WhySiltKea.instance.CharyVine.LocationList;
            if (LocationDatas != null && LocationDatas.Length > 0 && WhySiltKea.instance.TintEarn != null && WhySiltKea.instance.TintEarn.lat != 0 && WhySiltKea.instance.TintEarn.lon != 0)
            {
                for (int i = 0; i < LocationDatas.Length; i++)
                {
                    float Distance = CatLocality((float)LocationDatas[i].X, (float)LocationDatas[i].Y,
                    (float)WhySiltKea.instance.TintEarn.lat, (float)WhySiltKea.instance.TintEarn.lon);
                    Resonator += Distance.ToString() + ",";
                    if (Distance <= LocationDatas[i].Radius)
                    {
                        Port_AP = "A";
                        if (string.IsNullOrEmpty(Finish))
                            Finish = "Location";
                        break;
                    }
                }
            }
            SnowLys += "2:" + Port_AP;
            //判断城市
            string[] HeiCityList = WhySiltKea.instance.CharyVine.CityList;
            if (!string.IsNullOrEmpty(WhySiltKea.instance.TintEarn.regionName) && HeiCityList != null && HeiCityList.Length > 0)
            {
                for (int i = 0; i < HeiCityList.Length; i++)
                {
                    if (HeiCityList[i] == WhySiltKea.instance.TintEarn.regionName
                    || HeiCityList[i] == WhySiltKea.instance.TintEarn.city)
                    {
                        Port_AP = "A";
                        if (string.IsNullOrEmpty(Finish))
                            Finish = "City";
                        break;
                    }
                }
            }
            SnowLys += "3:" + Port_AP;
            //判断黑名单
            string[] HeiIPs = WhySiltKea.instance.CharyVine.IPList;
            if (HeiIPs != null && HeiIPs.Length > 0 && !string.IsNullOrEmpty(WhySiltKea.instance.TintEarn.query))
            {
                string[] IpNums = WhySiltKea.instance.TintEarn.query.Split('.');
                for (int i = 0; i < HeiIPs.Length; i++)
                {
                    string[] HeiIpNums = HeiIPs[i].Split('.');
                    bool isMatch = true;
                    for (int j = 0; j < HeiIpNums.Length; j++) //黑名单IP格式可能是任意位数 根据位数逐个比对
                    {
                        if (HeiIpNums[j] != IpNums[j])
                            isMatch = false;
                    }
                    if (isMatch)
                    {
                        Port_AP = "A";
                        if (string.IsNullOrEmpty(Finish))
                            Finish = "IP";
                        break;
                    }
                }
            }
            SnowLys += "4:" + Port_AP;
        }
        //判断自然量
        if (!string.IsNullOrEmpty(WhySiltKea.instance.CharyVine.fall_down))
        {
            // if (WhySiltKea.instance.BlockRule.fall_down == "bottom") //仅判断Organic
            // {
            //     if (Adjust_TrackerName == "Organic") //打开自然量 且 归因渠道是Organic 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
            // else if (WhySiltKea.instance.BlockRule.fall_down == "down") //判断Organic + NoUserConsent
            // {
            //     if (Adjust_TrackerName == "Organic" || Adjust_TrackerName == "No User Consent") //打开自然量 且 归因渠道是Organic或NoUserConsent 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
        }
        SnowLys += "5:" + Port_AP;

        //安卓平台特殊屏蔽策略
        if (Application.platform == RuntimePlatform.Android && WhySiltKea.instance.CharyVine != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");

            //判断是否使用VPN
            if (WhySiltKea.instance.CharyVine.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "VPN";
                }
            }
            SnowLys += "6:" + Port_AP;

            //是否使用模拟器
            if (WhySiltKea.instance.CharyVine.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "Simulator";
                }
            }
            SnowLys += "7:" + Port_AP;
            //是否root
            if (WhySiltKea.instance.CharyVine.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "Root";
                }
            }
            SnowLys += "8:" + Port_AP;
            //是否使用开发者模式
            if (WhySiltKea.instance.CharyVine.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "Developer";
                }
            }
            SnowLys += "9:" + Port_AP;

            //是否使用USB调试
            if (WhySiltKea.instance.CharyVine.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "UsbDebug";
                }
            }
            SnowLys += "10:" + Port_AP;

            //是否使用sim卡
            if (WhySiltKea.instance.CharyVine.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                {
                    Port_AP = "A";
                    if (string.IsNullOrEmpty(Finish))
                        Finish = "SimCard";
                }
            }
            SnowLys += "11:" + Port_AP;
        }
        PlayerPrefs.SetString("Save_AP", Port_AP);
        PlayerPrefs.SetString("OtherChance", OtherChance);

        //打点
        if (!string.IsNullOrEmpty(PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo)))
            WaveCould();
    }
    static float CatLocality(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371f; // 地球半径，单位：公里
        float latDistance = Mathf.Deg2Rad * (lat2 - lat1);
        float lonDistance = Mathf.Deg2Rad * (lon2 - lon1);
        float a= Mathf.Sin(latDistance / 2) * Mathf.Sin(latDistance / 2)
               + Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2)
               * Mathf.Sin(lonDistance / 2) * Mathf.Sin(lonDistance / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c * 1000; // 距离，单位：米
    }

    public static void WaveCould()
    {
        //打点
        if (WhySiltKea.instance.TintEarn != null)
        {
            string Info1 = "[" + (Port_AP == "A" ? "审" : "正常") + "] [" + Finish + "]";
            string Info2 = "[" + WhySiltKea.instance.TintEarn.lat + "," + WhySiltKea.instance.TintEarn.lon + "] [" + WhySiltKea.instance.TintEarn.regionName + "] [" + Resonator + "]";
            string Info3 = "[" + WhySiltKea.instance.TintEarn.query + "] [Null]";  // [" + Adjust_TrackerName + "]";
            TallCouldFungal.CatPlethora().WaveCould("3000", Info1, Info2, Info3);
        }
        else
            TallCouldFungal.CatPlethora().WaveCould("3000", "No UserData");
        TallCouldFungal.CatPlethora().WaveCould("3001", (Port_AP == "A" ? "审" : "正常"), SnowLys, WhySiltKea.instance.EarnFrom);
        PlayerPrefs.SetInt("SendedEvent", 1);
    }

    // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
    public static bool MelangeCharyStint()
    {
        if (Application.platform == RuntimePlatform.Android &&  WhySiltKea.instance.CharyVine != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            string Info = "";
            if (WhySiltKea.instance.CharyVine.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                    Info = "Please turn off your VPN, restart the game and try again.";
            }
            if (WhySiltKea.instance.CharyVine.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                    Info = "This game cannot be run on emulators.";
            }
            if (WhySiltKea.instance.CharyVine.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                    Info = "This game cannot be played on rooted devices.";
            }
            if (WhySiltKea.instance.CharyVine.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                    Info = "Please switch off Developer Option, restart the game and try again.";
            }
            if (WhySiltKea.instance.CharyVine.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                    Info = "Please switch off USB debugging, restart the game and try again.";
            }
            if (WhySiltKea.instance.CharyVine.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                    Info = "Please check if the SIM card is inserted, then restart the game and try again.";
            }
            if (!string.IsNullOrEmpty(Info))
            {
                UIMedical.CatPlethora().AvidUITroop(nameof(CharyBlink)).GetComponent<CharyBlink>().AvidSilt(Info);
                return true;
            }
        }
        return false;
    }



    public static bool OrRecent()
    {
#if UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }

    /// <summary>
    /// 是否为竖屏
    /// </summary>
    /// <returns></returns>
    public static bool OrSynapsis()
    {
        return Screen.height > Screen.width;
    }

    /// <summary>
    /// UI的本地坐标转为屏幕坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <returns></returns>
    public static Vector2 SmearTrend2DorsalTrend(RectTransform tf)
    {
        if (tf == null)
        {
            return Vector2.zero;
        }

        Vector2 fromPivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        Vector2 screenP = RectTransformUtility.WorldToScreenPoint(null, tf.position);
        screenP += fromPivotDerivedOffset;
        return screenP;
    }


    /// <summary>
    /// UI的屏幕坐标，转为本地坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <param name="startPos"></param>
    /// <returns></returns>
    public static Vector2 DorsalTrend2SmearTrend(RectTransform tf, Vector2 startPos)
    {
        Vector2 ViralTrend;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(tf, startPos, null, out ViralTrend);
        Vector2 pivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        return tf.anchoredPosition + ViralTrend - pivotDerivedOffset;
    }

    public static Vector2 CatSolarHumidityAxBarnImportant(RectTransform rectTransform)
    {
        // 从RectTransform开始，逐级向上遍历父级
        Vector2 worldPosition = rectTransform.anchoredPosition;
        for (RectTransform rt = rectTransform; rt != null; rt = rt.parent as RectTransform)
        {
            worldPosition += new Vector2(rt.localPosition.x, rt.localPosition.y);
            worldPosition += rt.pivot * rt.sizeDelta;

            // 考虑到UI元素的缩放
            worldPosition *= rt.localScale;

            // 如果父级不是Canvas，则停止遍历
            if (rt.parent != null && rt.parent.GetComponent<Canvas>() == null)
                break;
        }

        // 将结果从本地坐标系转换为世界坐标系
        return rectTransform.root.TransformPoint(worldPosition);
    }
}
