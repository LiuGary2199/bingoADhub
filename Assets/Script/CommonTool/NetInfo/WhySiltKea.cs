/***
 * 
 * 
 * 网络信息控制
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
using System.Runtime.InteropServices;
//using MoreMountains.NiceVibrations;

public class WhySiltKea : MonoBehaviour
{

    public static WhySiltKea instance;
    //请求超时时间
    private static float TIMEOUT = 3f;
    [UnityEngine.Serialization.FormerlySerializedAs("BaseUrl")]    //base
    public string LastLaw;
    [UnityEngine.Serialization.FormerlySerializedAs("BaseLoginUrl")]    //登录url
    public string LastPaperLaw;
    [UnityEngine.Serialization.FormerlySerializedAs("BaseConfigUrl")]    //配置url
    public string LastWealthLaw;
    [UnityEngine.Serialization.FormerlySerializedAs("BaseTimeUrl")]    //时间戳url
    public string LastRookLaw;
    [UnityEngine.Serialization.FormerlySerializedAs("BaseAdjustUrl")]    //更新AdjustId url
    public string LastGatherLaw;
    [UnityEngine.Serialization.FormerlySerializedAs("GameCode")]    //后台gamecode
    public string EasyCent = "20000";
    [UnityEngine.Serialization.FormerlySerializedAs("Channel")]
    //channel渠道平台
#if UNITY_IOS
    public string Stratum = "AppStore";
#elif UNITY_ANDROID
    public string Stratum = "GooglePlay";
#else
    public string Stratum = "Other";
#endif
    //工程包名
    private string PackageCook { get { return Application.identifier; } }
    //登录url
    private string PaperLaw = "";
    //配置url
    private string WealthLaw = "";
    //更新AdjustId url
    private string GatherLaw = "";
    [UnityEngine.Serialization.FormerlySerializedAs("country")]    //国家
    public string Compose = "";
    [UnityEngine.Serialization.FormerlySerializedAs("ConfigData")]    //服务器Config数据
    public ServerData WealthEarn;
    [UnityEngine.Serialization.FormerlySerializedAs("InitData")]    //游戏内数据
    public Init FlueEarn;
    [UnityEngine.Serialization.FormerlySerializedAs("CashOut_Data")]    //提现相关后台数据
    public CashOutData NeckOut_Earn;
    [UnityEngine.Serialization.FormerlySerializedAs("adManager")]    //ADMedical
    public GameObject ItMedical;
    [HideInInspector]
    [UnityEngine.Serialization.FormerlySerializedAs("gaid")] public string Weak;
    [HideInInspector]
    [UnityEngine.Serialization.FormerlySerializedAs("aid")] public string Our;
    [HideInInspector]
    [UnityEngine.Serialization.FormerlySerializedAs("idfa")] public string Zinc;
    int Towel_Lover = 0;
    [UnityEngine.Serialization.FormerlySerializedAs("ready")] public bool Towel = false;
    //ios 获取idfa函数声明
#if UNITY_IOS
    [DllImport("__Internal")]
    internal extern static void getIDFA();
#endif
    [UnityEngine.Serialization.FormerlySerializedAs("BlockRule")]
    public BlockRuleData CharyVine;
    [HideInInspector][UnityEngine.Serialization.FormerlySerializedAs("DataFrom")] public string EarnFrom; //数据来源 打点用


    void Awake()
    {
        instance = this;
        PaperLaw = LastPaperLaw + EasyCent + "&channel=" + Stratum + "&version=" + Application.version;
        WealthLaw = LastWealthLaw + EasyCent + "&channel=" + Stratum + "&version=" + Application.version;
        GatherLaw = LastGatherLaw + EasyCent;
    }
    private void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            p.Call("getGaid");
            p.Call("getAid");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
#if UNITY_IOS
            getIDFA();
            string idfv = UnityEngine.iOS.Device.vendorIdentifier;
            PortEarnMedical.BetRavine("idfv", idfv);
#endif
        }
        else
        {
            Paper();           //编辑器登录
        }
        //获取config数据
        CatWealthEarn();

        //提现登录
        CashOutManager.CatPlethora().Login();
    }

    /// <summary>
    /// 获取gaid回调
    /// </summary>
    /// <param name="gaid_str"></param>
    public void gaidAction(string gaid_str)
    {
        Debug.Log("unity收到gaid：" + gaid_str);
        Weak = gaid_str;
        if (Weak == null || Weak == "")
        {
            Weak = PortEarnMedical.CatRavine("gaid");
        }
        else
        {
            PortEarnMedical.BetRavine("gaid", Weak);
        }
        Towel_Lover++;
        if (Towel_Lover == 2)
        {
            Paper();
        }
    }
    /// <summary>
    /// 获取aid回调
    /// </summary>
    /// <param name="aid_str"></param>
    public void aidAction(string aid_str)
    {
        Debug.Log("unity收到aid：" + aid_str);
        Our = aid_str;
        if (Our == null || Our == "")
        {
            Our = PortEarnMedical.CatRavine("aid");
        }
        else
        {
            PortEarnMedical.BetRavine("aid", Our);
        }
        Towel_Lover++;
        if (Towel_Lover == 2)
        {
            Paper();
        }
    }
    /// <summary>
    /// 获取idfa成功
    /// </summary>
    /// <param name="message"></param>
    public void idfaSuccess(string message)
    {
        Debug.Log("idfa success:" + message);
        Zinc = message;
        PortEarnMedical.BetRavine("idfa", Zinc);
        Paper();
    }
    /// <summary>
    /// 获取idfa失败
    /// </summary>
    /// <param name="message"></param>
    public void idfaFail(string message)
    {
        Debug.Log("idfa fail");
        Zinc = PortEarnMedical.CatRavine("idfa");
        Paper();
    }
    /// <summary>
    /// 登录
    /// </summary>
    public void Paper()
    {

        //获取本地缓存的Local用户ID
        string localId = PortEarnMedical.CatRavine(CWealth.No_SmearTintId);

        //没有用户ID，视为新用户，生成用户ID
        if (localId == "" || localId.Length == 0)
        {
            //生成用户随机id
            TimeSpan st = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0);
            string timeStr = Convert.ToInt64(st.TotalSeconds).ToString() + UnityEngine.Random.Range(0, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString();
            localId = timeStr;
            PortEarnMedical.BetRavine(CWealth.No_SmearTintId, localId);
        }

        //拼接登录接口参数
        string url = "";
        if (Application.platform == RuntimePlatform.IPhonePlayer)       //一个参数 - iOS
        {
            url = PaperLaw + "&" + "randomKey" + "=" + localId + "&idfa=" + Zinc + "&packageName=" + PackageCook;
        }
        else if (Application.platform == RuntimePlatform.Android)  //两个参数 - Android
        {
            url = PaperLaw + "&" + "randomKey" + "=" + localId + "&gaid=" + Weak + "&androidId=" + Our + "&packageName=" + PackageCook;
        }
        else //编辑器
        {
            url = PaperLaw + "&" + "randomKey" + "=" + localId + "&packageName=" + PackageCook;
        }

        //获取国家信息
        YewCarrier(() =>
        {
            url += "&country=" + Compose;
            //登录请求
            WhyFishMedical.CatPlethora().DiskCat(url,
                (data) =>
                {
                    Debug.Log("Login 成功" + data.downloadHandler.text);
                    PortEarnMedical.BetRavine("init_time", DateTime.Now.ToString());
                    ServerUserData serverUserData = JsonMapper.ToObject<ServerUserData>(data.downloadHandler.text);
                    PortEarnMedical.BetRavine(CWealth.No_SmearMilletTo, serverUserData.data.ToString());

                    WaveGatherGlue();

                    if (PlayerPrefs.GetInt("SendedEvent") != 1 && !String.IsNullOrEmpty(SpinalAnew.SnowLys))
                        SpinalAnew.WaveCould();
                },
                () =>
                {
                    Debug.Log("Login 失败");
                });
        });
    }
    /// <summary>
    /// 获取国家
    /// </summary>
    /// <param name="cb"></param>
    private void YewCarrier(Action cb)
    {
        bool callBackReady = false;
        if (String.IsNullOrEmpty(Compose))
        {
            WhyFishMedical.CatPlethora().DiskCat("https://a.mafiagameglobal.com/event/country/", (data) =>
            {
                Compose = JsonMapper.ToObject<Dictionary<string, string>>(data.downloadHandler.text)["country"];
                Debug.Log("获取国家 成功:" + Compose);
                if (!callBackReady)
                {
                    callBackReady = true;
                    cb?.Invoke();
                }
            },
            () =>
            {
                Debug.Log("获取国家 失败");
                if (!callBackReady)
                {
                    Compose = "";
                    callBackReady = true;
                    cb?.Invoke();
                }
            });
        }
        else
        {
            if (!callBackReady)
            {
                callBackReady = true;
                cb?.Invoke();
            }
        }
    }

    /// <summary>
    /// 获取服务器Config数据
    /// </summary>
    private void CatWealthEarn()
    {
        Debug.Log("准备获取GetConfigData:" + WealthLaw);
        //获取并存入Config
        WhyFishMedical.CatPlethora().DiskCat(WealthLaw,
        (data) =>
        {
            EarnFrom = "OnlineData";
            Debug.Log("ConfigData 成功 " + data.downloadHandler.text);
            PortEarnMedical.BetRavine("OnlineData", data.downloadHandler.text);
            BetWealthEarn(data.downloadHandler.text);
        },
        () =>
        {
            Debug.Log("ConfigData 失败");
            CatWhereverEarn();
        });
    }

    /// <summary>
    /// 获取本地Config数据
    /// </summary>
    private void CatWhereverEarn()
    {
        //是否有缓存
        if (PortEarnMedical.CatRavine("OnlineData") == "" || PortEarnMedical.CatRavine("OnlineData").Length == 0)
        {
            EarnFrom = "LocalData_Updated"; //已联网更新过的数据
            Debug.Log("本地数据");
            TextAsset json = Resources.Load<TextAsset>("LocationJson/LocationData");
            BetWealthEarn(json.text);
        }
        else
        {
            EarnFrom = "LocalData_Original"; //原始数据
            Debug.Log("服务器缓存数据");
            BetWealthEarn(PortEarnMedical.CatRavine("OnlineData"));
        }
    }

    /// <summary>
    /// 解析config数据
    /// </summary>
    /// <param name="configJson"></param>
    void BetWealthEarn(string configJson)
    {
        //如果已经获得了数据则不再处理
        if (WealthEarn == null)
        {
            RootData rootData = JsonMapper.ToObject<RootData>(configJson);
            WealthEarn = rootData.data;
            FlueEarn = JsonMapper.ToObject<Init>(WealthEarn.init);      /**************/

            if (!string.IsNullOrEmpty(WealthEarn.BlockRule))
                CharyVine = JsonMapper.ToObject<BlockRuleData>(WealthEarn.BlockRule);
            if (!string.IsNullOrEmpty(WealthEarn.CashOut_Data))
                NeckOut_Earn = JsonMapper.ToObject<CashOutData>(WealthEarn.CashOut_Data);

            //获取游戏配置
            if (!string.IsNullOrEmpty(WealthEarn.game_data))
            {
                Debug.Log("<color=green><b>从服务器获取游戏配置成功</b></color>");
                ThriveEarn.showNoAdBtnTimeDelay = JsonMapper.ToObject<GameConfig>(WealthEarn.game_data).showNoAdBtnTimeDelay;
                ThriveEarn.gameConfigData = JsonMapper.ToObject<GameConfig>(WealthEarn.game_data).gameConfigData;
                ThriveEarn.scratchCardData = JsonMapper.ToObject<GameConfig>(WealthEarn.game_data).scratchCardData;
                ThriveEarn.storeItems = JsonMapper.ToObject<GameConfig>(WealthEarn.game_data).storeItemsData.storeItems;
                ThriveEarn.dailyTaskConfigs = JsonMapper.ToObject<GameConfig>(WealthEarn.game_data).dailyTaskData;    
            }

            //GameReady();
            CatTintSilt();
        }
    }
    /// <summary>
    /// 进入游戏
    /// </summary>
    void EasySmite()
    {
        //打开admanager
        ItMedical.SetActive(true);
        //进度条可以继续
        Towel = true;
    }

    /// <summary>
    /// 向后台发送adjustId
    /// </summary>
    public void WaveGatherGlue()
    {
        string serverId = PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo);
        string adjustId = GatherFlueMedical.Instance.CatGatherGlue();
        if (string.IsNullOrEmpty(serverId) || string.IsNullOrEmpty(adjustId))
        {
            return;
        }

        string url = GatherLaw + "&serverId=" + serverId + "&adid=" + adjustId;
        WhyFishMedical.CatPlethora().DiskCat(url,
            (data) =>
            {
                Debug.Log("服务器更新adjust adid 成功" + data.downloadHandler.text);
            },
            () =>
            {
                Debug.Log("服务器更新adjust adid 失败");
            });
        CashOutManager.CatPlethora().ReportAdjustID();
    }
    [UnityEngine.Serialization.FormerlySerializedAs("UserDataStr")]

    //获取用户信息
    public string TintEarnCup = "";
    [UnityEngine.Serialization.FormerlySerializedAs("UserData")] public UserInfoData TintEarn;
    int CatTintSiltRumen = 0;
    void CatTintSilt()
    {
        //还有进入正常模式的可能
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "YES")
            PlayerPrefs.DeleteKey("Save_AP");
        //已经记录过用户信息 跳过检查
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "NO")
        {
            EasySmite();
            return;
        }


        //检查归因渠道信息
        //CheckAdjustNetwork();
        //获取用户信息
        string CheckUrl = LastLaw + "/api/client/user/checkUser";
        WhyFishMedical.CatPlethora().DiskCat(CheckUrl,
        (data) =>
        {
            TintEarnCup = data.downloadHandler.text;
            print("+++++ 获取用户数据 成功" + TintEarnCup);
            UserRootData rootData = JsonMapper.ToObject<UserRootData>(TintEarnCup);
            TintEarn = JsonMapper.ToObject<UserInfoData>(rootData.data);
            if (TintEarnCup.Contains("apple")
            || TintEarnCup.Contains("Apple")
            || TintEarnCup.Contains("APPLE"))
                TintEarn.IsHaveApple = true;
            EasySmite();
        }, () => { });
        Invoke(nameof(GoCatTintSilt), 1);
    }
    void GoCatTintSilt()
    {
        if (!Towel)
        {
            CatTintSiltRumen++;
            if (CatTintSiltRumen < 10)
            {
                print("+++++ 获取用户数据失败 重试： " + CatTintSiltRumen);
                CatTintSilt();
            }
            else
            {
                print("+++++ 获取用户数据 失败次数过多，放弃");
                EasySmite();
            }
        }
    }
}
