using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ���еĽ�Һ���ʯ
/// </summary>
public class LowCenter : MonoBehaviour
{
    void Start()
    {
        GetComponent<SkeletonGraphic>().AnimationState.Complete += (track) =>
        {
            EasyOrangeSack.CatPlethora().ChewEon(gameObject.name, gameObject);

            if (EasyMedical.CatPlethora().flyCoinIsFromWheel)
            {
                //好评弹窗
                if (PlayerPrefs.GetInt("appraise", 0) == 0 && !SpinalAnew.OrPanic())
                {
                    PlayerPrefs.SetInt("appraise", 1);
                    UIMedical.CatPlethora().AvidUITroop(nameof(VeryOrHaunt)).GetComponent<VeryOrHaunt>();
                }

                EasyMedical.CatPlethora().flyCoinIsFromWheel = false;
                EasyMedical.CatPlethora().isWheeling = false;
                CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Show_Revive_Panel);   //展示复活页面
                Debug.Log("QQ_转盘后弹窗RoundOver页面" + EasyMedical.CatPlethora().isSlots);
                EasyMedical.CatPlethora().ShowRoundOverPanel();   //显示roundover界面
            }
            
        };
    }
}
