using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using zeta_framework;

/// <summary>
/// 数据管理器
/// </summary>

public class EarnMedical : MonoBehaviour
{
    public static EarnMedical Instance;
[UnityEngine.Serialization.FormerlySerializedAs("gameSetting")]
    public EasyWorshipMeat BackWorship; // 游戏配置
[UnityEngine.Serialization.FormerlySerializedAs("level")]    public PlazaMeat Milky;         // 关卡
[UnityEngine.Serialization.FormerlySerializedAs("resource")]    public FireballMeat Festival;   // 资源
[UnityEngine.Serialization.FormerlySerializedAs("itemGroup")]    public PushKrillMeat VestKrill; // 资源组
[UnityEngine.Serialization.FormerlySerializedAs("shop")]    public DutyMeat What;           // 商店
[UnityEngine.Serialization.FormerlySerializedAs("expBox")]    public BogArcMeat PulBox;       // 宝箱
[UnityEngine.Serialization.FormerlySerializedAs("skin")]    public PollMeat Odor;           // 皮肤商店
[UnityEngine.Serialization.FormerlySerializedAs("health")]    public TravelMeat Costly;       // 体力
[UnityEngine.Serialization.FormerlySerializedAs("activity")]    public OmissionMeat Negative;   // 活动
    public MoteMeat rank;   // 排行榜

    private void Start()
    {
        // 初始化游戏配置和存档
        Flue();
    }

    public void Flue()
    {
        Instance = this;

        // 初始化配置
        TextAsset Cent= Resources.Load<TextAsset>("LocationJson/GameSetting");
        JsonData setting = JsonMapper.ToObject(Cent.text);
        BackWorship = new EasyWorshipMeat(setting["GameSetting"]);
        Milky = new PlazaMeat();
        Festival = JsonMapper.ToObject<FireballMeat>(setting["Push"].ToJson());
        VestKrill = new PushKrillMeat(setting["PushKrill"]);
        What = new DutyMeat(setting["Duty"]);
        PulBox = new BogArcMeat(setting["BogArc"]);
        Odor = new PollMeat(setting["Poll"]);
        Costly = new TravelMeat();
        Negative = JsonMapper.ToObject<OmissionMeat>(setting["Omission"].ToJson());
        Negative.CerealFarOmission(setting);
        rank = new MoteMeat(setting["Mote"], setting["RankReward"]); ;

        // 读取存档
        string keepin = PortEarnMedical.CatRavine("sv_framework_data");
        JsonData savedData = string.IsNullOrEmpty(keepin) ? new JsonData() : JsonMapper.ToObject(keepin);
        Milky.Flue(savedData.ContainsKey("level") ? savedData["level"] : null);
        Festival.Flue(savedData.ContainsKey("resource") ? savedData["resource"] : null);
        What.Flue(savedData.ContainsKey("shop") ? savedData["shop"] : null);
        PulBox.Flue(savedData.ContainsKey("exp_box") ? savedData["exp_box"] : null);
        Odor.Flue(savedData.ContainsKey("skin") ? savedData["skin"] : null);
        Costly.Flue(savedData.ContainsKey("health") ? savedData["health"] : null);
        Negative.Flue(savedData.ContainsKey("activity") ? savedData["activity"] : null);
        rank.Flue(savedData.ContainsKey("rank") ? savedData["rank"] : null);

#if UNITY_EDITOR
        // 展示初始数据
        Debug.Log("数据初始化完成");
        PortEarn();
#endif

        InvokeRepeating(nameof(RitualShortage), 3, 1);
    }

    /// <summary>
    /// 存档
    /// </summary>
    public void PortEarn()
    {
        //Debug.Log("Before data save: " + PortEarnMedical.GetString("sv_framework_data"));
        Dictionary<string, Dictionary<string, object>> Weld= new()
        {
            { "level", Milky.CatMedicinalEarn() },
            { "resource", Festival.CatMedicinalEarn() },
            { "shop", What.CatMedicinalEarn() },
            { "exp_box", PulBox.CatMedicinalEarn() },
            { "skin", Odor.CatMedicinalEarn() },
            { "health", Costly.CatMedicinalEarn() },
            { "activity", Negative.CatMedicinalEarn() },
            { "rank", rank.CatMedicinalEarn() }
        };

        string saveDataStr = JsonMapper.ToJson(Weld);
        if (!saveDataStr.Equals(PortEarnMedical.CatRavine("sv_framework_data")))
        {
            PortEarnMedical.BetRavine("sv_framework_data", saveDataStr);
        }
        //Debug.Log("After data save:" + JsonMapper.ToJson(data));
    }

    /// <summary>
    /// 每秒执行的函数，处理例如更新活动状态等
    /// </summary>
    private void RitualShortage()
    {
        Negative.BubbleOmissionCrash();

        Costly.CalcVibrantTravel();
    }

}
