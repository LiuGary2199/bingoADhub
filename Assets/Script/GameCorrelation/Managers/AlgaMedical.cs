using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlgaMedical : MonoBehaviour
{
    public static AlgaMedical instance;

    private bool Towel= false; //是否已经初始化完成

    private void Awake()
    {
        instance = this;

        Application.targetFrameRate = 60;   //锁60帧
    }

    private void OnApplicationFocus(bool focusStatus)
    {
        if (focusStatus)
            SpinalAnew.MelangeCharyStint();
    }

    /// <summary>
    /// 游戏初始化
    /// </summary>
    public void BackFlue()
    {
        bool isNewPlayer = !PlayerPrefs.HasKey(CWealth.No_OrAgoRarefy + "Bool") || PortEarnMedical.CatYean(CWealth.No_OrAgoRarefy);     //是否是新用户

        ////GatherFlueMedical.Instance.InitAdjustData(isNewPlayer);
        //if (!SpinalAnew.OrPanic())
            GatherFlueMedical.Instance.GatherFlue();

        if (isNewPlayer)
        {
            // 新用户
            PortEarnMedical.BetYean(CWealth.No_OrAgoRarefy, false);
        }

        UIMedical.CatPlethora().AvidUITroop(nameof(HomeBlink));
        if((!PlayerPrefs.HasKey("IsNewPlayerBool") || PortEarnMedical.CatYean("IsNewPlayer")) && !SpinalAnew.OrPanic())
        {
            UIMedical.CatPlethora().AvidUITroop(nameof(AgoRarefyBeamBlink));
        }
        
        Towel = true;       //初始化完成
    }
}
