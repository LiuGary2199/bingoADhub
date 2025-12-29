using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using com.adjust.sdk;
using LitJson;

public class ADMedical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("MAX_SDK_KEY")]    public string MAX_SDK_KEY= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_REWARD_ID")]    public string MAX_REWARD_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_INTER_ID")]    public string MAX_INTER_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("isTest")]
    public bool MySpin= false;
    public static ADMedical Plethora{ get; private set; }

    private int WorryTransit;   // 广告加载失败后，重新加载广告次数
    private bool MyNeglectTo;     // 是否正在播放广告，用于判断切换前后台时是否增加计数

    public int OnceSuitRookTenfold{ get; private set; }   // 距离上次广告的时间间隔
    public int Resolve101{ get; private set; }     // 定时插屏(101)计数器
    public int Resolve102{ get; private set; }     // NoThanks插屏(102)计数器
    public int Resolve103{ get; private set; }     // 后台回前台插屏(103)计数器

    private string ImposeGlistenCook;
    private Action<bool> ImposeKilnTopiSymbol;    // 激励视频回调
    private bool ImposeOperate;     // 激励视频是否成功收到奖励
    private string ImposeBoule;     // 激励视频的打点

    private string InterventionGlistenCook;
    private int InterventionZone;      // 当前播放的插屏类型，101/102/103
    private string InterventionBoule;     // 插屏广告的的打点
    public bool CabinRookSalinization{ get; private set; } // 定时插屏暂停播放

    private List<Action<ADType>> adArsenalVirtually;    // 广告播放完成回调列表，用于其他系统广告计数（例如商店看广告任务）

    private long ImmigrationTraceEnjoyable;     // 切后台时的时间戳
    private Ad_CustomData TycoonToSeriesData; //激励视频自定义数据
    private Ad_CustomData SalinizationToSeriesEarn; //插屏自定义数据

    private void Awake()
    {
        Plethora = this;
    }

    private void OnEnable()
    {
        CabinRookSalinization = false;
        MyNeglectTo = false;
        OnceSuitRookTenfold = 999;  // 初始时设置一个较大的值，不阻塞插屏广告
        ImposeOperate = false;

        // Android平台将Adjust的adid传给Max；iOS将randomKey传给Max
#if UNITY_ANDROID
        MaxSdk.SetSdkKey(CatWearerEarn.HolidayDES(MAX_SDK_KEY));
        // 将adjust id 传给Max
        string adjustId = PortEarnMedical.CatRavine(CWealth.No_GatherGlue);
        if (string.IsNullOrEmpty(adjustId))
        {
            adjustId = Adjust.getAdid();
        }
        if (!string.IsNullOrEmpty(adjustId))
        {
            MaxSdk.SetUserId(adjustId);
            MaxSdk.InitializeSdk();
            PortEarnMedical.BetRavine(CWealth.No_GatherGlue, adjustId);
        }
        else
        {
            StartCoroutine(UseGatherGlue());
        }
#else
        MaxSdk.SetSdkKey(CatWearerEarn.HolidayDES(MAX_SDK_KEY));
        MaxSdk.SetUserId(PortEarnMedical.CatRavine(CWealth.No_SmearTintId));
        MaxSdk.InitializeSdk();
#endif

        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
        {
            // 打开调试模式
            //MaxSdk.ShowMediationDebugger();

            TheatricalSurroundOre();
            MaxSdk.SetCreativeDebuggerEnabled(true);

            // 每秒执行一次计数
            InvokeRepeating(nameof(ModernNotion), 1, 1);
        };
    }

    IEnumerator UseGatherGlue()
    {
        int i = 0;
        while (i < 5)
        {
            yield return new WaitForSeconds(1);
            if (SpinalAnew.OrRecent())
            {
                MaxSdk.SetUserId(PortEarnMedical.CatRavine(CWealth.No_SmearTintId));
                MaxSdk.InitializeSdk();
                yield break;
            }
            else
            {
                string adjustId = Adjust.getAdid();
                if (!string.IsNullOrEmpty(adjustId))
                {
                    MaxSdk.SetUserId(adjustId);
                    MaxSdk.InitializeSdk();
                    PortEarnMedical.BetRavine(CWealth.No_GatherGlue, adjustId);
                    yield break;
                }
            }
            i++;
        }
        if (i == 5)
        {
            MaxSdk.SetUserId(PortEarnMedical.CatRavine(CWealth.No_SmearTintId));
            MaxSdk.InitializeSdk();
        }
    }

    public void TheatricalSurroundOre()
    {
        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaidEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;

        // Load the first rewarded ad
        EachSurroundTo();

        // Load the first interstitial
        EachSalinization();
    }

    private void EachSurroundTo()
    {
        MaxSdk.LoadRewardedAd(MAX_REWARD_ID);
    }

    private void EachSalinization()
    {
        MaxSdk.LoadInterstitial(MAX_INTER_ID);
    }

    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
        WorryTransit = 0;
        ImposeGlistenCook = adInfo.NetworkName;

        TycoonToSeriesData = new Ad_CustomData();
        TycoonToSeriesData.user_id = CashOutManager.CatPlethora().Data.UserID;
        TycoonToSeriesData.version = Application.version;
        TycoonToSeriesData.request_id = CashOutManager.CatPlethora().EcpmRequestID();
        TycoonToSeriesData.vendor = adInfo.NetworkName;
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).

        WorryTransit++;
        double retryDelay = Math.Pow(2, Math.Min(6, WorryTransit));

        Invoke(nameof(EachSurroundTo), (float)retryDelay);
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        PinonKea.CatPlethora().BgPinonWillow = !PinonKea.CatPlethora().BgPinonWillow;
        Time.timeScale = 0;
#endif
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        EachSurroundTo();
        MyNeglectTo = false;
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {

    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
#if UNITY_IOS
        Time.timeScale = 1;
        PinonKea.CatPlethora().BgPinonWillow = !PinonKea.CatPlethora().BgPinonWillow;
#endif

        MyNeglectTo = false;
        EachSurroundTo();
        if (ImposeOperate)
        {
            ImposeOperate = false;
            ImposeKilnTopiSymbol?.Invoke(true);

            RodeoToSuitOperate(ADType.Rewarded);
            TallCouldFungal.CatPlethora().WaveCould("9007", ImposeBoule);
        }
        else
        {
            ImposeKilnTopiSymbol?.Invoke(false);
        }

        // 上报ecpm
        AdSceneManager.Instance.PlaySDK();
        CashOutManager.CatPlethora().ReportEcpm(adInfo, TycoonToSeriesData.request_id, "REWARD");
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.
        ImposeOperate = true;
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        TallCouldFungal.CatPlethora().WaveCould("9008", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //GatherFlueMedical.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        string adjustAdid = GatherFlueMedical.Instance.CatGatherGlue();
        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(adjustAdid))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (rewarded), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Rewarded revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is ready for you to show. MaxSdk.IsInterstitialReady(adUnitId) now returns 'true'

        // Reset retry attempt
        WorryTransit = 0;
        InterventionGlistenCook = adInfo.NetworkName;

        SalinizationToSeriesEarn = new Ad_CustomData();
        SalinizationToSeriesEarn.user_id = CashOutManager.CatPlethora().Data.UserID;
        SalinizationToSeriesEarn.version = Application.version;
        SalinizationToSeriesEarn.request_id = CashOutManager.CatPlethora().EcpmRequestID();
        SalinizationToSeriesEarn.vendor = adInfo.NetworkName;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Interstitial ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds)

        WorryTransit++;
        double retryDelay = Math.Pow(2, Math.Min(6, WorryTransit));

        Invoke(nameof(EachSalinization), (float)retryDelay);
    }

    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        PinonKea.CatPlethora().BgPinonWillow = !PinonKea.CatPlethora().BgPinonWillow;
        Time.timeScale = 0;
#endif
    }

    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
        EachSalinization();
        MyNeglectTo = false;
    }

    private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo) { }

    private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        TallCouldFungal.CatPlethora().WaveCould("9108", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //GatherFlueMedical.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(GatherFlueMedical.Instance.CatGatherGlue()))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (interstitial), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        string adjustAdid = GatherFlueMedical.Instance.CatGatherGlue();
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Interstitial revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
#if UNITY_IOS
        Time.timeScale = 1;
        PinonKea.CatPlethora().BgPinonWillow = !PinonKea.CatPlethora().BgPinonWillow;
#endif
        EachSalinization();

        RodeoToSuitOperate(ADType.Interstitial);
        TallCouldFungal.CatPlethora().WaveCould("9107", InterventionBoule);
        // 上报ecpm
        AdSceneManager.Instance.PlaySDK();
        CashOutManager.CatPlethora().ReportEcpm(adInfo, SalinizationToSeriesEarn.request_id, "INTER");
    }


    /// <summary>
    /// 播放激励视频广告
    /// </summary>
    /// <param name="callBack"></param>
    /// <param name="index"></param>
    public void CuteTycoonSouth(Action<bool> callBack, string index)
    {
        if (MySpin)
        {
            callBack(true);
            RodeoToSuitOperate(ADType.Rewarded);
            return;
        }

        bool rewardVideoReady = MaxSdk.IsRewardedAdReady(MAX_REWARD_ID);
        ImposeKilnTopiSymbol = callBack;
        if (rewardVideoReady)
        {
            // 打点
            AdSceneManager.Instance.StopSDK();
            ImposeBoule = index;
            TallCouldFungal.CatPlethora().WaveCould("9002", index);
            SpeckMedical.CatPlethora().CapAPush("WatchAds", 1);
            MyNeglectTo = true;
            ImposeOperate = false;
            string placement = index + "_" + ImposeGlistenCook;
            TycoonToSeriesData.placement_id = placement;
            MaxSdk.ShowRewardedAd(MAX_REWARD_ID, placement, JsonMapper.ToJson(TycoonToSeriesData));
        }
        else
        {
            DeathMedical.CatPlethora().AvidDeath("No ads right now, please try it later.");
            ImposeKilnTopiSymbol(false);
        }
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index"></param>
    public void CuteSalinizationTo(int index)
    {
        if (index == 101 || index == 102 || index == 103)
        {
            UnityEngine.Debug.LogError("广告点位不允许为101、102、103");
            return;
        }

        CuteSalinization(index);
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index">101/102/103</param>
    /// <param name="customIndex">用户自定义点位</param>
    private void CuteSalinization(int index, int customIndex = 0)
    {
        InterventionZone = index;

        if (MyNeglectTo)
        {
            return;
        }

        //这个参数很少有游戏会用 需要的时候自己再打开
        // 当用户过关数 < trial_MaxNum时，不弹插屏广告
        // int sv_trialNum = PortEarnMedical.GetInt(CWealth.sv_ad_trial_num);
        // int trial_MaxNum = int.Parse(WhySiltKea.instance.ConfigData.trial_MaxNum);
        // if (sv_trialNum < trial_MaxNum)
        // {
        //     return;
        // }

        // 时间间隔低于阈值，不播放广告
        if (OnceSuitRookTenfold < int.Parse(WhySiltKea.instance.WealthEarn.inter_freq))
        {
            return;
        }

        if (MySpin)
        {
            RodeoToSuitOperate(ADType.Interstitial);
            return;
        }

        bool interstitialVideoReady = MaxSdk.IsInterstitialReady(MAX_INTER_ID);
        if (interstitialVideoReady)
        {
            MyNeglectTo = true;
            // 打点
            string point = index.ToString();
            if (customIndex > 0)
            {
                point += customIndex.ToString().PadLeft(2, '0');
            }
            InterventionBoule = point;
            AdSceneManager.Instance.StopSDK();
            TallCouldFungal.CatPlethora().WaveCould("9102", point);
            string placement = point + "_" + InterventionGlistenCook;
            SalinizationToSeriesEarn.placement_id = placement;
            MaxSdk.ShowInterstitial(MAX_INTER_ID, placement, JsonMapper.ToJson(SalinizationToSeriesEarn));
        }
    }

    /// <summary>
    /// 每秒更新一次计数器 - 101计数器 和 时间间隔计数器
    /// </summary>
    private void ModernNotion()
    {
        OnceSuitRookTenfold++;

        int relax_interval = int.Parse(WhySiltKea.instance.WealthEarn.relax_interval);
        // 计时器阈值设置为0或负数时，关闭广告101；
        // 播放广告期间不计数；
        if (relax_interval <= 0 || MyNeglectTo)
        {
            return;
        }
        else
        {
            Resolve101++;
            if (Resolve101 >= relax_interval && !CabinRookSalinization)
            {
                CuteSalinization(101);
            }
        }
    }

    /// <summary>
    /// NoThanks插屏 - 102
    /// </summary>
    public void NoNarrowMudRumen(int customIndex = 0)
    {
        // 用户行为累计次数计数器阈值设置为0或负数时，关闭广告102
        int nextlevel_interval = int.Parse(WhySiltKea.instance.WealthEarn.nextlevel_interval);
        if (nextlevel_interval <= 0)
        {
            return;
        }
        else
        {
            Resolve102 = PortEarnMedical.CatLow("NoThanksCount") + 1;
            PortEarnMedical.BetLow("NoThanksCount", Resolve102);
            if (Resolve102 >= nextlevel_interval)
            {
                CuteSalinization(102, customIndex);
            }
        }
    }

    /// <summary>
    /// 前后台切换计数器 - 103
    /// </summary>
    /// <param name="pause"></param>
    private void OnApplicationPause(bool pause)
    {
        if (!pause)
        {
            // 切回前台
            if (!MyNeglectTo)
            {
                // 前后台切换时，播放间隔计数器需要累加切到后台的时间
                if (ImmigrationTraceEnjoyable > 0)
                {
                    OnceSuitRookTenfold += (int)(ChipAnew.Vibrant() - ImmigrationTraceEnjoyable);
                    ImmigrationTraceEnjoyable = 0;
                }
                // 后台切回前台累计次数，后台配置为0或负数，关闭该广告
                int inter_b2f_count = int.Parse(WhySiltKea.instance.WealthEarn.inter_b2f_count);
                if (inter_b2f_count <= 0)
                {
                    return;
                }
                else
                {
                    Resolve103++;
                    if (Resolve103 >= inter_b2f_count)
                    {
                        CuteSalinization(103);
                    }
                }
            }
        }
        else
        {
            // 切到后台
            ImmigrationTraceEnjoyable = ChipAnew.Vibrant();
        }
    }

    /// <summary>
    /// 暂停定时插屏播放 - 101
    /// </summary>
    public void TraceRookSalinization()
    {
        CabinRookSalinization = true;
    }

    /// <summary>
    /// 恢复定时插屏播放 - 101
    /// </summary>
    public void IodineRookSalinization()
    {
        CabinRookSalinization = false;
    }

    /// <summary>
    /// 更新游戏的TrialNum
    /// </summary>
    /// <param name="num"></param>
    public void BubbleBreedBut(int num)
    {
        PortEarnMedical.BetLow(CWealth.No_It_Crown_Bat, num);
    }

    /// <summary>
    /// 注册看广告的回调事件
    /// </summary>
    /// <param name="callback"></param>
    public void FarmlandSuitTenement(Action<ADType> callback)
    {
        if (adArsenalVirtually == null)
        {
            adArsenalVirtually = new List<Action<ADType>>();
        }

        if (!adArsenalVirtually.Contains(callback))
        {
            adArsenalVirtually.Add(callback);
        }
    }

    /// <summary>
    /// 广告播放成功后，执行看广告回调事件
    /// </summary>
    private void RodeoToSuitOperate(ADType adType)
    {
        MyNeglectTo = false;
        // 播放间隔计数器清零
        OnceSuitRookTenfold = 0;
        // 插屏计数器清零
        if (adType == ADType.Interstitial)
        {
            // 计数器清零
            if (InterventionZone == 101)
            {
                Resolve101 = 0;
            }
            else if (InterventionZone == 102)
            {
                Resolve102 = 0;
                PortEarnMedical.BetLow("NoThanksCount", 0);
            }
            else if (InterventionZone == 103)
            {
                Resolve103 = 0;
            }
        }

        // 看广告总数+1
        PortEarnMedical.BetLow(CWealth.No_Solid_It_Bat + adType.ToString(), PortEarnMedical.CatLow(CWealth.No_Solid_It_Bat + adType.ToString()) + 1);
        // 真提现任务 
        if (adType == ADType.Rewarded)
            CashOutManager.CatPlethora().AddTaskValue("Ad",1);

        // 回调
        if (adArsenalVirtually != null && adArsenalVirtually.Count > 0)
        {
            foreach (Action<ADType> callback in adArsenalVirtually)
            {
                callback?.Invoke(adType);
            }
        }
    }

    /// <summary>
    /// 获取总的看广告次数
    /// </summary>
    /// <returns></returns>
    public int CatCouldToBut(ADType adType)
    {
        return PortEarnMedical.CatLow(CWealth.No_Solid_It_Bat + adType.ToString());
    }
}

public enum ADType { Interstitial, Rewarded }

[System.Serializable]
public class Ad_CustomData //广告自定义数据
{
    public string user_id; //用户id
    public string version; //版本号
    public string request_id; //请求id
    public string vendor; //渠道
    public string placement_id; //广告位id
}