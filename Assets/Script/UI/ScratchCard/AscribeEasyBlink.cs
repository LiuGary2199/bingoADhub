using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// �ιο�ҳ��
/// </summary>
public class AscribeEasyBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("coinsText")]    public Text BouleRope;   //�������
[UnityEngine.Serialization.FormerlySerializedAs("diamondsText")]    public Text AlphabetRope;   //��ʯ����
[UnityEngine.Serialization.FormerlySerializedAs("bingoCardText")]    public Text DressEasyRope;   //bingo��Ƭ����
[UnityEngine.Serialization.FormerlySerializedAs("backBtn")]
    /// <summary>
    /// ���ذ�ť
    /// </summary>
    public Button BarbSad;
[UnityEngine.Serialization.FormerlySerializedAs("coatingImage")]
    /// <summary>
    /// �ιο�ͼ��
    /// </summary>
    public OxideIndulge[] AbandonHobby;
[UnityEngine.Serialization.FormerlySerializedAs("coinsSprite")]
    public Sprite BouleSmooth;  //��ҽ���ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("diamondsSprite")]    public Sprite AlphabetSmooth;    //��ʯ����ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("bingoCardSprite")]    public Sprite DressEasySmooth;  //bingo��ƬͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("noneSprite")]    public Sprite LarkSmooth;   //δ�н�ͼƬ

    private string ImposeZone;  //��������
    private int ImposeBut;    //��������

    private int AbandonBut= 0;   //���˼���ͼ����

    private List<int> ImposeBoule= new List<int>();   //�ڼ���ͼ���ǽ���

    private void OnEnable()
    {
        BouleRope.text = ContendEarn.CatPlethora().Harsh.ToString();
        AlphabetRope.text = PortEarnMedical.CatTaste("CashOut_Money").ToString();
        DressEasyRope.text = AirstreamWispy.CatPlethora().CatAirstreamWispy().ToString();

        FocusEasy(null);    //ÿ�δ򿪶�����
    }

    void Start()
    {

        //�жϼ�ʱ���Ƿ���ɣ�����ж��Ƿ���Ҫ����
        if (TreadMedical.Plethora.OrTreadMentally("ScratchCardsTimer"))
        {
            if (ContendEarn.CatPlethora().AscribeEasy < ThriveEarn.scratchCardData.maxCount)
            {
                transform.Find("Middle/Timer").gameObject.SetActive(true);
                TreadMedical.Plethora.BeardTread("ScratchCardsTimer", 7200, true, () =>
                {
                    if (ContendEarn.CatPlethora().AscribeEasy >= ThriveEarn.scratchCardData.maxCount) return;
                    else ContendEarn.CatPlethora().AscribeEasy++;
                }, transform.Find("Middle/Timer/Text").GetComponent<Text>());
            }
            else
            {
                transform.Find("Middle/Timer").gameObject.SetActive(false);
            }
        }
        //�����ʱ��δ��ɣ��������ʱ��
        else
        {
            transform.Find("Middle/Timer").gameObject.SetActive(true);
            TreadMedical.Plethora.IodineTread("ScratchCardsTimer", () =>
            {
                if (ContendEarn.CatPlethora().AscribeEasy >= ThriveEarn.scratchCardData.maxCount) return;
                else ContendEarn.CatPlethora().AscribeEasy++;
            }, transform.Find("Middle/Timer/Text").GetComponent<Text>());
            Debug.Log("������ʱ��");
        }


        BarbSad.GetComponent<ButtonsOrbit>().WeSword += TopiSadSword;

        //ע��ιο���ɺ��¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.AscribeEasy_Usually_Pierce, OnComplete);
        BetEasy();

        //ע����Ϣ����
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Focus_AscribeEasy_Blink, FocusEasy);

        //ע������ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Harsh_But, (d) => BouleRope.text = ContendEarn.CatPlethora().Harsh.ToString());
        //ע����ʯ��ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Saturate_But, (d) => AlphabetRope.text = PortEarnMedical.CatTaste("CashOut_Money").ToString());
        //ע��ιο��ı��¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_AscribeEasy_But, (d) => {
            //��������������������ֹͣ��ʱ��
            if (ContendEarn.CatPlethora().AscribeEasy >= ThriveEarn.scratchCardData.maxCount)
            {
                if (!TreadMedical.Plethora.OrTreadMentally("ScratchCardsTimer"))
                {
                    TreadMedical.Plethora.TireTread("ScratchCardsTimer");
                    Debug.Log("ֹͣ��ʱ��");
                }
                transform.Find("Middle/Timer").gameObject.SetActive(false);
            }
            //�������������������������ʱ��
            else
            {
                transform.Find("Middle/Timer").gameObject.SetActive(true);
                if (TreadMedical.Plethora.OrTreadMentally("ScratchCardsTimer"))
                {
                    TreadMedical.Plethora.BeardTread("ScratchCardsTimer", 7200, true, () => {
                        if (ContendEarn.CatPlethora().AscribeEasy >= ThriveEarn.scratchCardData.maxCount) return;
                        else ContendEarn.CatPlethora().AscribeEasy++;
                    }, transform.Find("Middle/Timer/Text").GetComponent<Text>());
                    Debug.Log("��ʼ��ʱ��");
                }
            }
        });
        //ע�Ῠ����ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Airstream_Wispy, (d) => DressEasyRope.text = AirstreamWispy.CatPlethora().CatAirstreamWispy().ToString());
    }

    /// <summary>
    /// ���ùιο����
    /// </summary>
    void BetEasy()
    {
        BetWispyPearMad();  //����ʣ��ιο�����

        AbandonBut = 0;   //���ñ��ε�ͼ������
        ImposeBoule.Clear();

        Transform board = transform.Find("Middle/ScratchCard/Board");   //��ȡ�ιο����
        string[] rewardData = AscribeEasyMedical.CatPlethora().CatTycoonUnify(out ImposeZone, out ImposeBut);   //�õ���������
        for (int i = 0; i < rewardData.Length; i++)
        {
            switch (rewardData[i])
            {
                case "Coins":
                    board.GetChild(i).transform.Find("Core/RewardImg").GetComponent<Image>().sprite = BouleSmooth;
                    break;
                case "Diamonds":
                    board.GetChild(i).transform.Find("Core/RewardImg").GetComponent<Image>().sprite = AlphabetSmooth;
                    break;
                case "BingoCard":
                    board.GetChild(i).transform.Find("Core/RewardImg").GetComponent<Image>().sprite = DressEasySmooth;
                    break;
                case "None":
                    board.GetChild(i).transform.Find("Core/RewardImg").GetComponent<Image>().sprite = LarkSmooth;
                    break;
            }
            
            if (rewardData[i] == ImposeZone)
            {
                ImposeBoule.Add(i);  //�ڼ���ͼ���ǽ���
            }
            
            
            board.GetChild(i).transform.Find("Core/Quan").gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// ���ùιο����
    /// </summary>
    /// <param name="messageData"></param>
    void FocusEasy(CleanerEarn messageData)
    {
        BetEasy();

        for (int i = 0; i < AbandonHobby.Length; i++)
        {
            AbandonHobby[i].FocusCrash();
        }
    }

    /// <summary>
    /// ���ùιο�������
    /// </summary>
    void BetWispyPearMad()
    {
        int cardsLeft = ContendEarn.CatPlethora().AscribeEasy;   //��ȡʣ��ιο�����

        if (cardsLeft <= 0)
        {
            cardsLeft = 0;
            for (int i = 0; i < AbandonHobby.Length; i++)
            {
                AbandonHobby[i].WanOxide = false;
            }
            
            //��ʾ�޹ιο�
            DeathMedical.CatPlethora().AvidDeath("You don't have enough Scartch Cards.");
        }
        else
        {
            for (int i = 0; i < AbandonHobby.Length; i++)
            {
                AbandonHobby[i].WanOxide = true;
            }
        }

        Transform cardsLeftBar = transform.Find("Middle/CardsLeftBar/Background/Bar");
        cardsLeftBar.GetComponent<Image>().fillAmount = (float)cardsLeft / ThriveEarn.scratchCardData.maxCount;
        Transform cardsLeftText = transform.Find("Middle/CardsLeftBar/TextBox/ProgressText");
        cardsLeftText.GetComponent<Text>().text = cardsLeft + "/" + ThriveEarn.scratchCardData.maxCount;
    }

    /// <summary>
    /// �ιο���ɺ�Ļص�����
    /// </summary>
    void OnComplete(CleanerEarn messageData)
    {
        AbandonBut++;

        //9��ͼ�㶼���꣬��֤������һ�Źιο�
        if (AbandonBut == AbandonHobby.Length)
        {
            //����ͼ��
            for (int i = 0; i < AbandonHobby.Length; i++)
            {
                AbandonHobby[i].Haul();
            }

            ContendEarn.CatPlethora().AscribeEasy--;

            //Ȧ������
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_ScratchCircle);
            Transform board = transform.Find("Middle/ScratchCard/Board");   //��ȡ�ιο����
            for (int i = 0; i < ImposeBoule.Count; i++)
            {
                board.GetChild(ImposeBoule[i]).transform.Find("Core/Quan").gameObject.SetActive(true);
                board.GetChild(ImposeBoule[i]).transform.Find("Core/Quan").GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
            }

            StartCoroutine(AvidTycoon());   //�ӳ���ʾ����
        }
    }

    IEnumerator AvidTycoon()
    {
        BarbSad.interactable = false;   //��ֹ������ذ�ť
        yield return new WaitForSeconds(1f);
        BarbSad.interactable = true;   //����������ذ�ť
        //��ʾ����
        if (ImposeZone != "None")
        {
            //��ʾ�������
            GameObject rewardPanel = UIMedical.CatPlethora().AvidUITroop(nameof(AscribeEasyTycoonHaunt));
            rewardPanel.GetComponent<AscribeEasyTycoonHaunt>().AvidTycoon(ImposeZone, ImposeBut);
        }
        //û�н����������ùιο����
        else
        {
            FocusEasy(null);
        }
    }

    /// <summary>
    /// ���ذ�ť����¼�
    /// </summary>
    void TopiSadSword()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }
}
