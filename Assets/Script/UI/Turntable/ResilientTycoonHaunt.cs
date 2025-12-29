using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ת�̽�������
/// </summary>
public class ResilientTycoonHaunt : LastUITroop
{
    [UnityEngine.Serialization.FormerlySerializedAs("rewardImg")] public Image ImposePit;         // ����ͼƬ
    [UnityEngine.Serialization.FormerlySerializedAs("rewardNumber")] public Text ImposeAttach;       // ��������
    [UnityEngine.Serialization.FormerlySerializedAs("getBtn")] public Button YewSad;           // ��ý�����ť
    [UnityEngine.Serialization.FormerlySerializedAs("cancelBtn")] public Button AbsurdSad;        // ȡ����ť
    public Button percent10Btn;        // 获得10%

    string ImposeZone;            // ��������
    int ImposeBut;                // ��������

    bool MyArduous = false;

    void Start()
    {
        YewSad.GetComponent<ButtonsOrbit>().WeSword += OnGetBtnClick;
        AbsurdSad.GetComponent<ButtonsOrbit>().WeSword += OnCancelBtnClick;
        percent10Btn.GetComponent<ButtonsOrbit>().WeSword += On10PercentBtnClick;
    }

    /// <summary>
    /// ��ʾ����
    /// </summary>
    /// <param name="reward">����</param>
    public void AvidTycoon(string rewardType, int number)
    {
        //不看广告的按钮 延迟出现
        AbsurdSad.gameObject.SetActive(false);
        percent10Btn.gameObject.SetActive(false);
        StartCoroutine(ShowNoAdBtn());

        MyArduous = false;
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_Rewards);
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);

        this.ImposeZone = rewardType;
        ImposeBut = number;

        transform.Find("RewardImg").GetComponent<Image>().SetNativeSize();
        ImposeAttach.text = "+" + number.ToString();
    }

    IEnumerator ShowNoAdBtn()
    {
        yield return new WaitForSeconds((float)ThriveEarn.showNoAdBtnTimeDelay);
        if (ThriveEarn.gameConfigData.isQuickRewards10Percent == "false")
        {
            AbsurdSad.gameObject.SetActive(true);
            percent10Btn.gameObject.SetActive(false);
        }
        else
        {
            AbsurdSad.gameObject.SetActive(false);
            percent10Btn.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// ��ý���
    /// </summary>
    public void OnGetBtnClick()
    {
        if (MyArduous) return;

        ADMedical.Plethora.CuteTycoonSouth((b) =>
        {
            if (b)
            {
                MyArduous = true;
                EasyBlink gamePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>();  //������
                switch (ImposeZone)
                {
                    case "Diamonds":
                        ContendEarn.CatPlethora().Saturate += ImposeBut;
                        TallCouldFungal.CatPlethora().WaveCould("1008", "1", ImposeBut.ToString(), "1");     //�������ƽ�������ʯ
                        //������ʯ����
                        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);
                        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                        GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", gamePanel.AlphabetCenter);
                        AlphabetLow.transform.SetParent(transform.parent, false);
                        AlphabetLow.transform.position = transform.position;
                        AlphabetLow.transform.localScale = Vector3.one;
                        AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatMisdeedCap().position;
                        AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                        CashOutManager.CatPlethora().AddMoney(ImposeBut);
                        break;
                }
            }
        }, "2");    //����Ϊ���ƽ��������ʯ

        StartCoroutine(CatTycoonRoost());
    }

    /// <summary>
    /// ȡ��
    /// </summary>
    public void OnCancelBtnClick()
    {
        if (MyArduous) return;
        MyArduous = true;
        Debug.Log("增加广告次数");
        ADMedical.Plethora.NoNarrowMudRumen();  //����������
        TallCouldFungal.CatPlethora().WaveCould("1008", "1", ImposeBut.ToString(), "0");     //�������ƽ�������ʯ

        StartCoroutine(CatTycoonRoost());
    }

    /// <summary>
    /// 获取10%
    /// </summary>
    public void On10PercentBtnClick()
    {
        if (MyArduous) return;
        MyArduous = true;
        ADMedical.Plethora.NoNarrowMudRumen();  //����������
        TallCouldFungal.CatPlethora().WaveCould("1008", "1", ImposeBut.ToString(), "0");     //�������ƽ�������ʯ
        EasyBlink gamePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>();  //������
        switch (ImposeZone)
        {
            case "Diamonds":
                ContendEarn.CatPlethora().Saturate += ImposeBut;
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", gamePanel.AlphabetCenter);
                AlphabetLow.transform.SetParent(transform.parent, false);
                AlphabetLow.transform.position = transform.position;
                AlphabetLow.transform.localScale = Vector3.one;
                AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatMisdeedCap().position;
                AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                CashOutManager.CatPlethora().AddMoney((int)(ImposeBut * 0.1f));
                break;
        }
        StartCoroutine(CatTycoonRoost());
    }

    IEnumerator CatTycoonRoost()
    {
        yield return null;
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        EasyMedical.CatPlethora().IodineEasy();     //继续游戏

        //好评弹窗
        if (PlayerPrefs.GetInt("appraise", 0) == 0 && !SpinalAnew.OrPanic())
        {
            PlayerPrefs.SetInt("appraise", 1);
            UIMedical.CatPlethora().AvidUITroop(nameof(VeryOrHaunt)).GetComponent<VeryOrHaunt>();
        }

        EasyMedical.CatPlethora().isWheeling = false;
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Show_Revive_Panel);   //展示复活页面
        Debug.Log("QQ_转盘后弹窗RoundOver页面" + EasyMedical.CatPlethora().isSlots);
        EasyMedical.CatPlethora().ShowRoundOverPanel();   //显示roundover界面
    }
}