using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// �ιο���������
/// </summary>
public class AscribeEasyTycoonHaunt : LastUITroop
{
    [UnityEngine.Serialization.FormerlySerializedAs("rewardImg")] public Image ImposePit;         // ����ͼƬ
    [UnityEngine.Serialization.FormerlySerializedAs("rewardNumber")] public Text ImposeAttach;       // ��������
    [UnityEngine.Serialization.FormerlySerializedAs("getBtn")] public Button YewSad;           // ��ý�����ť
    [UnityEngine.Serialization.FormerlySerializedAs("cancelBtn")] public Button AbsurdSad;        // ȡ����ť

    string ImposeZone;            // ��������
    int ImposeBut;                // ��������
    [UnityEngine.Serialization.FormerlySerializedAs("rewardCoins")]
    public Sprite ImposeHarsh;      //��ҽ���
    [UnityEngine.Serialization.FormerlySerializedAs("rewardDiamonds")] public Sprite ImposeSaturate;   //��ʯ����
    [UnityEngine.Serialization.FormerlySerializedAs("rewardBingoCard")] public Sprite ImposeFocusEasy;  //bingo������

    bool MyArduous = false;

    void Start()
    {
        YewSad.GetComponent<ButtonsOrbit>().WeSword += OnGetBtnClick;
        AbsurdSad.GetComponent<ButtonsOrbit>().WeSword += OnCancelBtnClick;
    }

    /// <summary>
    /// ��ʾ����
    /// </summary>
    /// <param name="reward">����</param>
    public void AvidTycoon(string rewardType, int number)
    {
        //不看广告的按钮 延迟出现
        AbsurdSad.gameObject.SetActive(false);
        StartCoroutine(ShowNoAdBtn());

        MyArduous = false;
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_Rewards);   //������Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);

        this.ImposeZone = rewardType;
        ImposeBut = number;

        switch (rewardType)
        {
            case "Coins":
                transform.Find("RewardImg").GetComponent<Image>().sprite = ImposeHarsh;
                break;
            case "Diamonds":
                transform.Find("RewardImg").GetComponent<Image>().sprite = ImposeSaturate;
                break;
            case "BingoCard":
                transform.Find("RewardImg").GetComponent<Image>().sprite = ImposeFocusEasy;
                break;
        }
        transform.Find("RewardImg").GetComponent<Image>().SetNativeSize();
        ImposeAttach.text = "+" + number.ToString();
    }

    IEnumerator ShowNoAdBtn()
    {
        yield return new WaitForSeconds((float)ThriveEarn.showNoAdBtnTimeDelay);
        AbsurdSad.gameObject.SetActive(true);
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
                Debug.Log("��ý���");
                HomeBlink homePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(HomeBlink)).GetComponent<HomeBlink>();  //������
                AscribeEasyBlink scratchCardPanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(AscribeEasyBlink)).GetComponent<AscribeEasyBlink>();  //�ιο�����
                switch (ImposeZone)
                {
                    case "Coins":
                        ContendEarn.CatPlethora().Harsh += ImposeBut;
                        TallCouldFungal.CatPlethora().WaveCould("1015", "0", "1");  //�ιο��ο���ý�������ҿ����
                        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetCoin);  //��Ч 
                        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                        //���Ž�ҷ���
                        GameObject coinsFly = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", homePanel.BouleCenter);
                        coinsFly.transform.SetParent(transform.parent, false);
                        coinsFly.transform.position = transform.position;
                        coinsFly.transform.localScale = Vector3.one;
                        coinsFly.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = scratchCardPanel.transform.Find("Top/CoinsBox").position;
                        coinsFly.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Focus_AscribeEasy_Blink);    //������Ϣ�����ùιο��������

                        break;
                    case "Diamonds":
                        Debug.Log("�����ʯ����");
                        TallCouldFungal.CatPlethora().WaveCould("1015", "1", "1");  //�ιο��ο���ý�������ʯ�����
                        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);  //��Ч
                        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                        //������ʯ����
                        GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", homePanel.AlphabetCenter);
                        AlphabetLow.transform.SetParent(transform.parent, false);
                        AlphabetLow.transform.position = transform.position;
                        AlphabetLow.transform.localScale = Vector3.one;
                        AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = scratchCardPanel.transform.Find("Top/DiamondsBox").position;
                        AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                        CashOutManager.CatPlethora().AddMoney(ImposeBut);  //�����ֽ�
                        ContendEarn.CatPlethora().Saturate += ImposeBut;
                        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Focus_AscribeEasy_Blink);    //������Ϣ�����ùιο��������

                        break;
                    case "BingoCard":
                        AirstreamWispy.CatPlethora().CandidAirstreamWispy(ImposeBut);
                        TallCouldFungal.CatPlethora().WaveCould("1015", "2", "1");  //�ιο��ο���ý�����bingo�������
                        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetBingoCard);  //��Ч
                        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Focus_AscribeEasy_Blink);    //������Ϣ�����ùιο��������
                        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
                        break;
                    case "None":
                        break;
                    default:
                        Debug.Log("�������ʹ���");
                        break;
                }
            }
        }, "6");    //�ιο���ý���

        CatTycoonRoost();
    }

    /// <summary>
    /// ȡ��
    /// </summary>
    public void OnCancelBtnClick()
    {
        if (MyArduous) return;
        MyArduous = true;

        switch (ImposeZone)
        {
            case "Coins":
                TallCouldFungal.CatPlethora().WaveCould("1015", "0", "0");  //�ιο�ȡ����ý�������Ҳ������
                break;
            case "Diamonds":
                TallCouldFungal.CatPlethora().WaveCould("1015", "1", "0");  //�ιο�ȡ����ý�������ʯ�������
                break;
            case "BingoCard":
                TallCouldFungal.CatPlethora().WaveCould("1015", "2", "0");  //�ιο�ȡ����ý�����bingo���������
                break;
        }

        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Focus_AscribeEasy_Blink);    //������Ϣ�����ùιο��������
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }

    void CatTycoonRoost()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }
}
