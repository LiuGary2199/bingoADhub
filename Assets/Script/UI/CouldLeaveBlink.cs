using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ��Ϸ����
/// </summary>
public class CouldLeaveBlink : LastUITroop
{
    private int _ImposeBut;  //��影��������
[UnityEngine.Serialization.FormerlySerializedAs("rewardText")]
    public Text ImposeRope;  //���������ı�
[UnityEngine.Serialization.FormerlySerializedAs("getBtn")]    public Button YewSad;  //��ý�����ť
[UnityEngine.Serialization.FormerlySerializedAs("get10PercentBtn")]    public Button Yew10VarnishSad;  //���10%������ť

    bool MyArduous= false;

    private void Start()
    {
        YewSad.GetComponent<ButtonsOrbit>().WeSword += CatLayTycoon;
        Yew10VarnishSad.GetComponent<ButtonsOrbit>().WeSword += Cat10VarnishTycoon;
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    /// <param name="rewardName">��������</param>
    /// <param name="rewardNum">��������</param>
    public void Flue(int rewardNum)
    {
        //不看广告的按钮 延迟出现
        Yew10VarnishSad.gameObject.SetActive(false);
        StartCoroutine(ShowNoAdBtn());

        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_Rewards);
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
        MyArduous = false;
        _ImposeBut = rewardNum;
 
        ImposeRope.text = "+ " + _ImposeBut;
    }

    IEnumerator ShowNoAdBtn()
    {
        yield return new WaitForSeconds((float)ThriveEarn.showNoAdBtnTimeDelay);
        Yew10VarnishSad.gameObject.SetActive(true);
    }

    /// <summary>
    /// ���ȫ���
    /// </summary>
    void CatLayTycoon()
    {
        if (MyArduous) return;
        ADMedical.Plethora.CuteTycoonSouth((b) =>
        {
            if (b)
            {
                CatTycoon(true);
            }
        }, "4");    //����Slots����ȫ���ȡ
    }

    /// <summary>
    /// ���ʮ��֮һ�Ľ���
    /// </summary>
    void Cat10VarnishTycoon()
    {
        if (MyArduous) return;
        ADMedical.Plethora.NoNarrowMudRumen();  //����������
        CatTycoon(false);
    }

    /// <summary>
    /// ��ý���
    /// </summary>
    /// <param name="isAll"></param>
    void CatTycoon(bool isAll)
    {

        MyArduous = true;

        if (isAll)
        {
            ContendEarn.CatPlethora().Saturate += _ImposeBut;
            CashOutManager.CatPlethora().AddMoney(_ImposeBut);
            TallCouldFungal.CatPlethora().WaveCould("1012", PlayerPrefs.GetInt("PlaysNumber").ToString(), _ImposeBut.ToString(), "1");  //����Slots����
        }
        else
        {
            ContendEarn.CatPlethora().Saturate += Mathf.RoundToInt(_ImposeBut * 0.1f);
            CashOutManager.CatPlethora().AddMoney(Mathf.RoundToInt(_ImposeBut * 0.1f));
            TallCouldFungal.CatPlethora().WaveCould("1012", PlayerPrefs.GetInt("PlaysNumber").ToString(), _ImposeBut.ToString(), "0");  //����Slots����
        }

        CatTycoonRoost();  //�رս�������

        HomeBlink homePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(HomeBlink)).GetComponent<HomeBlink>();  //������
        //������ʯ����
        GameObject AlphabetLow= EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", homePanel.AlphabetCenter);
        AlphabetLow.transform.SetParent(transform.parent, false);
        AlphabetLow.transform.position = transform.position;
        AlphabetLow.transform.localScale = Vector3.one;
        AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = homePanel.CatMisdeedCap().position;
        AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
        
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);  //��Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
    }

    /// <summary>
    /// �ӳٹرս�������
    /// </summary>
    void CatTycoonRoost()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        EasyMedical.CatPlethora().CapEasy();
    }
}
