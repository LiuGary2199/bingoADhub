using Lofelt.NiceVibrations;
using Spine.Unity;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ����ҳ��
/// </summary>
public class HomeBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("settingBtn")]    public Button DeserveSad;  //���ð�ť
[UnityEngine.Serialization.FormerlySerializedAs("helpBtn")]    public Button SiteSad;  //�̵갴ť
[UnityEngine.Serialization.FormerlySerializedAs("dailyTaskBtn")]
    public Button PlainEachSad;  //ÿ������ť
[UnityEngine.Serialization.FormerlySerializedAs("scartchCardBtn")]    public Button MethaneEasySad;  //�ιο���ť
[UnityEngine.Serialization.FormerlySerializedAs("storeBtn")]    public Button ChainSad;  //�̵갴ť
[UnityEngine.Serialization.FormerlySerializedAs("card1Toggle")]
    public Toggle Gram1Entity;  //1�ſ�Ƭ
[UnityEngine.Serialization.FormerlySerializedAs("card2Toggle")]    public Toggle Gram2Entity;  //2�ſ�Ƭ
[UnityEngine.Serialization.FormerlySerializedAs("card4Toggle")]    public Toggle Gram4Entity;  //4�ſ�Ƭ
[UnityEngine.Serialization.FormerlySerializedAs("remainingCardsText")]
    public Text ConstructWispyRope;  //ʣ�࿨������
[UnityEngine.Serialization.FormerlySerializedAs("diamondsText")]    public Text AlphabetRope;    //�����ʯ����
[UnityEngine.Serialization.FormerlySerializedAs("coinsText")]    public Text BouleRope;  //��ҽ������
[UnityEngine.Serialization.FormerlySerializedAs("playBtn")]
    public Button CuteSad;  //��ʼ��Ϸ��ť
[UnityEngine.Serialization.FormerlySerializedAs("cardAnim")]
    //ѡ��ͬ�Ŀ���������ʾ��ͬ��ͼƬ
    public SkeletonGraphic GramInch;
[UnityEngine.Serialization.FormerlySerializedAs("card1Img")]    public Image Gram1Pit;
[UnityEngine.Serialization.FormerlySerializedAs("card2Img")]    public Image Gram2Pit;
[UnityEngine.Serialization.FormerlySerializedAs("card4Img")]    public Image Gram4Pit;
[UnityEngine.Serialization.FormerlySerializedAs("coinsPrefab")]
    public GameObject BouleCenter;  //��ҷɶ���Ԥ����
[UnityEngine.Serialization.FormerlySerializedAs("diamondsPrefab")]    public GameObject AlphabetCenter;  //��ʯ�ɶ���Ԥ����

    //�첽������Ϸ����
    AsyncOperation RepelLoad;
    void Start()
    {
        if (SpinalAnew.OrPanic())
        {
            MethaneEasySad.gameObject.SetActive(false);
            PlainEachSad.gameObject.SetActive(false);
            transform.Find("Bottom/CashOutEnter_2").gameObject.SetActive(false);
        }
        else
        {
            MethaneEasySad.gameObject.SetActive(true);
            PlainEachSad.gameObject.SetActive(true);
            transform.Find("Bottom/CashOutEnter_2").gameObject.SetActive(true);
        }

        //�жϼ�ʱ���Ƿ���ɣ�����ж��Ƿ���Ҫ����
        if (TreadMedical.Plethora.OrTreadMentally("RemainingCardsTime"))
        {
            if (AirstreamWispy.CatPlethora().CatAirstreamWispy() < AirstreamWispy.CatPlethora().CatFeeWispy())
            {
                transform.Find("Top/RemainingCards/TimeBox").gameObject.SetActive(true);
                TreadMedical.Plethora.BeardTread("RemainingCardsTime", 7200, true, () =>
                {
                    if (AirstreamWispy.CatPlethora().CatAirstreamWispy() >= AirstreamWispy.CatPlethora().CatFeeWispy()) return;
                    else AirstreamWispy.CatPlethora().CandidAirstreamWispy(1);
                }, transform.Find("Top/RemainingCards/TimeBox/TimeCD").GetComponent<Text>());
                Debug.Log("���ֿ�����ʱ��");
            }
            else
            {
                transform.Find("Top/RemainingCards/TimeBox").gameObject.SetActive(false);
                Debug.Log("���ֲ���Ҫ��ʱ��");
            }
        }
        //�����ʱ��δ��ɣ��������ʱ��
        else
        {
            transform.Find("Top/RemainingCards/TimeBox").gameObject.SetActive(true);
            TreadMedical.Plethora.IodineTread("RemainingCardsTime", () =>
            {
                if (AirstreamWispy.CatPlethora().CatAirstreamWispy() >= AirstreamWispy.CatPlethora().CatFeeWispy()) return;
                else AirstreamWispy.CatPlethora().CandidAirstreamWispy(1);
            }, transform.Find("Top/RemainingCards/TimeBox/TimeCD").GetComponent<Text>());
        }

        AscribeEasyTread();     //�����ιο��ļ�ʱ��


        BetInchEarn();
        DeserveSad.GetComponent<ButtonsOrbit>().WeSword += OnSettingBtnClick;
        SiteSad.onClick.AddListener(OnHelpBtnClick);

        PlainEachSad.GetComponent<ButtonsOrbit>().WeSword += OnDailyTaskBtnClick;
        MethaneEasySad.GetComponent<ButtonsOrbit>().WeSword += OnScartchCardBtnClick;
        ChainSad.GetComponent<ButtonsOrbit>().WeSword += OnShopBtnClick;

        Gram1Entity.onValueChanged.AddListener(OnCard1Toggle);
        Gram2Entity.onValueChanged.AddListener(OnCard2Toggle);
        Gram4Entity.onValueChanged.AddListener(OnCard4Toggle);

        CuteSad.GetComponent<ButtonsOrbit>().WeSword += OnPlayBtnClick;

        //��ʼʱĬ��ѡ��1�ſ�Ƭ
        ThriveEarn.cardCount = 1;
        GramInch.AnimationState.SetAnimation(0, "1", true);
        Gram1Entity.isOn = true;

        //��ʾʣ��������
        BubbleHarshRope(new CleanerEarn());
        //��ʾʣ����ʯ����
        BubbleSaturateRope(new CleanerEarn());
        //��ʾʣ�࿨������
        BubbleAirstreamWispyRope(new CleanerEarn());

        //ע������ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Harsh_But, BubbleHarshRope);
        //ע����ʯ��ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Saturate_But, BubbleSaturateRope);
        //ע�Ῠ����ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Airstream_Wispy, BubbleAirstreamWispyRope);

    }

    /// <summary>
    /// ���ö����ļ�������Ļص�
    /// </summary>
    void BetInchEarn()
    {
        GramInch.AnimationState.Complete += (t) =>
        {
            if (t.Animation.Name == "2_1" || t.Animation.Name == "4_1")
            {
                GramInch.AnimationState.SetAnimation(0, "1", true);
            }
            else if (t.Animation.Name == "1_2" || t.Animation.Name == "4_2")
            {
                GramInch.AnimationState.SetAnimation(0, "2_idle", true);
            }
            else if (t.Animation.Name == "1_4" || t.Animation.Name == "2-4")
            {
                GramInch.AnimationState.SetAnimation(0, "4_idle", true);
            }
        };
    }

    #region ѡ��ͬ��������
    /// <summary>
    /// ѡ��1�ſ�Ƭ
    /// </summary>
    /// <param name="isOn"></param>
    void OnCard1Toggle(bool isOn)
    {
        if (isOn)
        {
            AdventEasyRumen(1);
        }
    }

    /// <summary>
    /// ѡ��2�ſ�Ƭ
    /// </summary>
    /// <param name="isOn"></param>
    void OnCard2Toggle(bool isOn)
    {
        if (isOn)
        {
            AdventEasyRumen(2);
        }
    }

    /// <summary>
    /// ѡ��3�ſ�Ƭ
    /// </summary>
    /// <param name="isOn"></param>
    void OnCard4Toggle(bool isOn)
    {
        if (isOn)
        {
            AdventEasyRumen(4);
        }
    }
    #endregion

    /// <summary>
    /// ���ð�ť����¼�
    /// </summary>
    void OnSettingBtnClick()
    {
        UIMedical.CatPlethora().AvidUITroop(nameof(WorshipBlink));
    }

    /// <summary>
    /// ������ť����¼�
    /// </summary>
    void OnHelpBtnClick()
    {
        Debug.Log("������ť���");
    }

    /// <summary>
    /// ÿ������ť����¼�
    /// </summary>
    void OnDailyTaskBtnClick()
    {
        UIMedical.CatPlethora().AvidUITroop(nameof(LeakySpeckBlink));
    }

    /// <summary>
    /// �ιο���ť����¼�
    /// </summary>
    void OnScartchCardBtnClick()
    {
        GameObject sratchCardPanel = UIMedical.CatPlethora().AvidUITroop(nameof(AscribeEasyBlink));
        sratchCardPanel.transform.SetSiblingIndex(1);
    }

    /// <summary>
    /// �̵갴ť����¼�
    /// </summary>
    void OnShopBtnClick()
    {
        UIMedical.CatPlethora().AvidUITroop(nameof(PinonBlink));
    }

    /// <summary>
    /// ��ʼ��Ϸ
    /// </summary>
    void OnPlayBtnClick()
    {
        if (AirstreamWispy.CatPlethora().CatAirstreamWispy() >= ThriveEarn.cardCount)
        {
            AirstreamWispy.CatPlethora().CandidAirstreamWispy(-ThriveEarn.cardCount);

            SpeckMedical.CatPlethora().CapAPush("PlayCards", ThriveEarn.cardCount);     //ʹ�ü��ſ�Ƭ����¼����
            CashOutManager.CatPlethora().AddTaskValue("bingocard", ThriveEarn.cardCount);   //�ճ������������Ŀ�Ƭ����
            ShadeEasy();
            UIMedical.CatPlethora().AvidUITroop(nameof(PendantBlink)).GetComponent<PendantBlink>().Flue();
        }
        else
        {
            //�޿����� ��ת�̵�
            UIMedical.CatPlethora().AvidUITroop(nameof(PinonBlink));
            DeathMedical.CatPlethora().AvidDeath("You don't have enough Bingo Cards.");
        }
    }

    /// <summary>
    /// ���½����ʾ
    /// </summary>
    void BubbleHarshRope(CleanerEarn m)
    {
        BouleRope.text = ContendEarn.CatPlethora().Harsh.ToString();
    }

    /// <summary>
    /// ������ʯ��ʾ
    /// </summary>
    void BubbleSaturateRope(CleanerEarn m)
    {
        AlphabetRope.text = "Diamonds " + ContendEarn.CatPlethora().Harsh.ToString();
    }

    /// <summary>
    /// ��ʾʣ�࿨������
    /// </summary>
    void BubbleAirstreamWispyRope(CleanerEarn m)
    {
        ConstructWispyRope.text = AirstreamWispy.CatPlethora().CatAirstreamWispy() + "/" + AirstreamWispy.CatPlethora().CatFeeWispy();

        //��������������������ֹͣ��ʱ��
        if (AirstreamWispy.CatPlethora().CatAirstreamWispy() >= AirstreamWispy.CatPlethora().CatFeeWispy())
        {
            if (!TreadMedical.Plethora.OrTreadMentally("RemainingCardsTime"))
            {
                TreadMedical.Plethora.TireTread("RemainingCardsTime");
                Debug.Log("ֹͣ��ʱ��");
            }
            transform.Find("Top/RemainingCards/TimeBox").gameObject.SetActive(false);
        }
        //�������������������������ʱ��
        else
        {
            transform.Find("Top/RemainingCards/TimeBox").gameObject.SetActive(true);
            if (TreadMedical.Plethora.OrTreadMentally("RemainingCardsTime"))
            {
                TreadMedical.Plethora.BeardTread("RemainingCardsTime", 7200, true, () => {
                    if (AirstreamWispy.CatPlethora().CatAirstreamWispy() >= AirstreamWispy.CatPlethora().CatFeeWispy()) return;
                    else AirstreamWispy.CatPlethora().CandidAirstreamWispy(1);
                }, transform.Find("Top/RemainingCards/TimeBox/TimeCD").GetComponent<Text>());
                Debug.Log("��ʼ��ʱ��");
            }
        }
    }

    /// <summary>
    /// ѡ��������
    /// </summary>
    /// <param name="count">��������</param>
    void AdventEasyRumen(int count)
    {
        int lastCardCount = ThriveEarn.cardCount;
        ThriveEarn.cardCount = count;

        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SwitchMode);    //������Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Medium);

        if (lastCardCount == 2 && count == 4)
        {
            GramInch.AnimationState.SetAnimation(0, "2-4", false);
        }
        else
        {
            GramInch.AnimationState.SetAnimation(0, lastCardCount + "_" + count, false);
        }
    }

    /// <summary>
    /// ������Ϸ
    /// </summary>
    void ShadeEasy()
    {
        //�ر���ҳ��
        UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(HomeBlink));
        //����Ϸҳ��
        GameObject gamePanel = UIMedical.CatPlethora().AvidUITroop(nameof(EasyBlink));
        //������Ϸ
        EasyMedical.CatPlethora().BeardEasy(gamePanel);
    }

    /// <summary>
    /// ��ȡ��ҷ��ж������յ�
    /// </summary>
    /// <returns></returns>
    public Transform CatVaryCap() 
    { 
        return transform.Find("Top/Coins").transform;
    }

    /// <summary>
    /// ��ȡ��ʯ���ж������յ�
    /// </summary>
    /// <returns></returns>
    public Transform CatMisdeedCap()
    {
        return transform.Find("Bottom/CashOutEnter_2/MoneyIcon").transform;
    }

    /// <summary>
    /// �ιο���ʱ��
    /// </summary>
    private void AscribeEasyTread()
    {
        if(!TreadMedical.Plethora.OrTreadMentally("ScratchCardsTimer")) return;
        TreadMedical.Plethora.BeardTread("ScratchCardsTimer", 7200, true, () => {
            if (ContendEarn.CatPlethora().AscribeEasy >= ThriveEarn.scratchCardData.maxCount) return;
            else ContendEarn.CatPlethora().AscribeEasy++;
        });
    }
}
