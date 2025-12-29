using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ����ҳ��
/// </summary>
public class CousinBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("add3BallsBtn")]    public Button Dot3KneadSad;      // ���ش�����ť
[UnityEngine.Serialization.FormerlySerializedAs("cancelBtn")]    public Button AbsurdSad;    // ȡ����ť
[UnityEngine.Serialization.FormerlySerializedAs("close")]    public Button Amaze;        // �رհ�ť

    public void Flue()
    {
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_Retry);     //������Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
    }

    private void Start()
    {
        Dot3KneadSad.GetComponent<ButtonsOrbit>().WeSword += OnAdd3BallsBtnClick;
        AbsurdSad.GetComponent<ButtonsOrbit>().WeSword += OnCloseBtnClick;
        Amaze.GetComponent<ButtonsOrbit>().WeSword += OnCloseBtnClick;
    }

    /// <summary>
    /// ����3����ť����¼�
    /// </summary>
    private void OnAdd3BallsBtnClick()
    {
        ADMedical.Plethora.CuteTycoonSouth((b) =>
        {
            if (b)
            {
                TallCouldFungal.CatPlethora().WaveCould("1010", PlayerPrefs.GetInt("PlaysNumber").ToString(), "1");  //������������+3��
                EasyMedical.CatPlethora().FocusIncaOvershadow.MudKnead(3);
                UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(CousinBlink));
            }
        }, "5");    //�����+3��
    }

    /// <summary>
    /// �رյ���
    /// </summary>
    private void OnCloseBtnClick()
    {
        TallCouldFungal.CatPlethora().WaveCould("1010", PlayerPrefs.GetInt("PlaysNumber").ToString(), "0");  //��������������
        TallCouldFungal.CatPlethora().WaveCould("1011", PlayerPrefs.GetInt("PlaysNumber").ToString(), ThriveEarn.cardCount.ToString());  //roundoverû�������ؽ���
        
        UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(CousinBlink));

        //不复活直接出现
        EasyMedical.CatPlethora().isNeedRoundOver = true;
        EasyMedical.CatPlethora().isSlots = false;
        Debug.Log("QQ_不复活，直接出现RoundOver" + EasyMedical.CatPlethora().isSlots);
        EasyMedical.CatPlethora().ShowRoundOverPanel();    //不复活
    }
}
