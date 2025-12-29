/**
 * 
 * 常量配置
 * 
 * 
 * **/
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CWealth
{
    #region 常量字段
    //登录url
    public const string PaperLaw= "/api/client/user/getId?gameCode=";
    //配置url
    public const string WealthLaw= "/api/client/config?gameCode=";
    //时间戳url
    public const string RookLaw= "/api/client/common/current_timestamp?gameCode=";
    //更新AdjustId url
    public const string GatherLaw= "/api/client/user/setAdjustId?gameCode=";
    #endregion

    #region 本地存储的字符串
    /// <summary>
    /// 本地用户id (string)
    /// </summary>
    public const string No_SmearTintId= "sv_LocalUserId";
    /// <summary>
    /// 本地服务器id (string)
    /// </summary>
    public const string No_SmearMilletTo= "sv_LocalServerId";
    /// <summary>
    /// 是否是新用户玩家 (bool)
    /// </summary>
    public const string No_OrAgoRarefy= "sv_IsNewPlayer";

    /// <summary>
    /// 签到次数 (int)
    /// </summary>
    public const string No_LeakyDrainCatRumen= "sv_DailyBounsGetCount";
    /// <summary>
    /// 签到最后日期 (int)
    /// </summary>
    public const string No_LeakyDrainChip= "sv_DailyBounsDate";
    /// <summary>
    /// 新手引导完成的步数
    /// </summary>
    public const string No_AgoTintSnow= "sv_NewUserStep";
    /// <summary>
    /// 金币余额
    /// </summary>
    public const string No_LackVary= "sv_GoldCoin";
    /// <summary>
    /// 累计金币总数
    /// </summary>
    public const string No_WaterfrontLackVary= "sv_CumulativeGoldCoin";
    /// <summary>
    /// 钻石/现金余额
    /// </summary>
    public const string No_Carve= "sv_Token";
    /// <summary>
    /// 累计钻石/现金总数
    /// </summary>
    public const string No_WaterfrontCarve= "sv_CumulativeToken";
    /// <summary>
    /// 钻石Amazon
    /// </summary>
    public const string No_Misery= "sv_Amazon";
    /// <summary>
    /// 累计Amazon总数
    /// </summary>
    public const string No_WaterfrontMisery= "sv_CumulativeAmazon";
    /// <summary>
    /// 游戏总时长
    /// </summary>
    public const string No_CouldEasyRook= "sv_TotalGameTime";
    /// <summary>
    /// 第一次获得钻石奖励
    /// </summary>
    public const string No_DegasCatCarve= "sv_FirstGetToken";
    /// <summary>
    /// 是否已显示评级弹框
    /// </summary>
    public const string No_KitAvidVeryBlink= "sv_HasShowRatePanel";
    /// <summary>
    /// 累计Roblox奖券总数
    /// </summary>
    public const string No_WaterfrontChiefly= "sv_CumulativeLottery";
    /// <summary>
    /// 已经通过一次的关卡(int array)
    /// </summary>
    public const string No_OutwardWhomExcite= "sv_AlreadyPassLevels";
    /// <summary>
    /// 新手引导
    /// </summary>
    public const string No_AgoTintSnowPierce= "sv_NewUserStepFinish";
    public const string No_Line_Milky_Lover= "sv_task_level_count";
    // 是否第一次使用过slot
    public const string No_DegasLung= "sv_FirstSlot";
    /// <summary>
    /// adjust adid
    /// </summary>
    public const string No_GatherGlue= "sv_AdjustAdid";

    /// <summary>
    /// 广告相关 - trial_num
    /// </summary>
    public const string No_It_Crown_Bat= "sv_ad_trial_num";
    /// <summary>
    /// 看广告总次数
    /// </summary>
    public const string No_Solid_It_Bat= "sv_total_ad_num";

    #endregion

    #region 监听发送的消息

    /// <summary>
    /// 有窗口打开
    /// </summary>
    public static string So_WindowMoat= "mg_WindowOpen";
    /// <summary>
    /// 窗口关闭
    /// </summary>
    public static string So_EntityRoost= "mg_WindowClose";
    /// <summary>
    /// 关卡结算时传值
    /// </summary>
    public static string So_ui_Functionalism= "mg_ui_levelcomplete";
    /// <summary>
    /// 增加金币
    /// </summary>
    public static string So_My_Neptune= "mg_ui_addgold";
    /// <summary>
    /// 增加钻石/现金
    /// </summary>
    public static string So_My_Intruder= "mg_ui_addtoken";
    /// <summary>
    /// 增加amazon
    /// </summary>
    public static string So_My_Coriander= "mg_ui_addamazon";

    /// <summary>
    /// 游戏暂停/继续
    /// </summary>
    public static string So_EasyMention= "mg_GameSuspend";

    /// <summary>
    /// 游戏资源数量变化
    /// </summary>
    public static string So_PushCandid_= "mg_ItemChange_";

    /// <summary>
    /// 活动状态变更
    /// </summary>
    public static string So_OmissionCrashCandid_= "mg_ActivityStateChange_";

    /// <summary>
    /// 关卡最大等级变更
    /// </summary>
    public static string So_PlazaFeePlazaCandid= "mg_LevelMaxLevelChange";

    #endregion

    #region 动态加载资源的路径

    // 金币图片
    public static string Wick_LackVary_Smooth= "Art/Tex/UI/jiangli1";
    // 钻石图片
    public static string Wick_Carve_Smooth_Trance= "Art/Tex/UI/jiangli4";

    #endregion
}

