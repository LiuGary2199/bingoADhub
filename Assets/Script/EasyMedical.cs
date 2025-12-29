using DG.Tweening;
using System.Collections;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ��Ϸ������
/// </summary>
public class EasyMedical : ExpoImbalance<EasyMedical>
{
    /// <summary>
    /// ��Ƭ������
    /// </summary>
    [SerializeField]
    private ContractorMedical StraightenMedical;
    public ContractorMedical ContractorMedical=> StraightenMedical;

    /// <summary>
    /// Bingo����Ʋ�
    /// </summary>
    [SerializeField]
    private FocusIncaOvershadow DressIncaOvershadow;
    public FocusIncaOvershadow FocusIncaOvershadow=> DressIncaOvershadow;

    /// <summary>
    /// ����������
    /// </summary>
    [SerializeField]
    private SunlitOvershadow FleshyOvershadow;
    public SunlitOvershadow SunlitOvershadow=> FleshyOvershadow;

    /// <summary>
    /// ���ٽ���������
    /// </summary>
    [SerializeField]
    private PearlRelieveMedical AtlasRelieveMedical;
    public PearlRelieveMedical PearlRelieveMedical=> AtlasRelieveMedical;

    /// <summary>
    /// Bingo����������
    /// </summary>
    [SerializeField]
    private FocusTycoonMedical DressRelieveMedical;
    public FocusTycoonMedical FocusRelieveMedical=> DressRelieveMedical;

    /// <summary>
    /// ת�̹�����
    /// </summary>
    [SerializeField]
    private ResilientMedical EmphasizeMedical;
    public ResilientMedical ResilientMedical=> EmphasizeMedical;

    /// <summary>
    /// �ϻ���������
    /// </summary>
    [SerializeField]
    private BraceMedical LodgeMedical;
    public BraceMedical BraceMedical=> LodgeMedical;

    public GameObject CascadeLow;   //��ʯ�ɶ���Ԥ����


    public Sprite AlphabetSmooth;   //��ʯ����ͼƬ
    public Sprite CartSmooth;   //��ҽ���ͼƬ
    public Sprite StepperEasySmooth;    //�ιο�����ͼƬ

    public GameObject DressIncaCenter;    //Bingo��Ԥ����

    private bool MyDogwood= false;   //�Ƿ񸴻����

    public bool WanCheater= true;   //�ܷ����

    public bool MyLichen= false;   //�Ƿ�������Ϸ��
    
    public bool flyCoinIsFromWheel = false;   //飞行的金币是否来自转盘

    void Start()
    {
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Avid_Resilient_Blink, AvidResilient);
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Show_Revive_Panel, ShowRevivePanel);
    }

    /// <summary>
    /// ��ʼ��Ϸ
    /// </summary>
    /// <param name="gamePanel">��Ϸ���</param>
    public void BeardEasy(GameObject gamePanel)
    {
        MyLichen = true;
        PeepAvidResilient = false;
        isWheeling = false;
        isNeedRevive = false;
        isSlots = false;
        isNeedRoundOver = false;

        PlayerPrefs.SetInt("PlaysNumber", PlayerPrefs.GetInt("PlaysNumber", 0) + 1);   //��¼����Ĵ���

        TallCouldFungal.CatPlethora().WaveCould("1006", ThriveEarn.cardCount.ToString());

        StraightenMedical.Flue();     //��ʼ����Ƭ
        
        DressIncaOvershadow = gamePanel.transform.Find("Top/BingoBallBox").GetComponent<FocusIncaOvershadow>();   //��ȡBingo����Ʋ�
        DressIncaOvershadow.Flue();    //��ʼ��Bingo�������

        FleshyOvershadow = gamePanel.transform.Find("Bottom/MagicHat").GetComponent<SunlitOvershadow>();   //��ȡ����������
        FleshyOvershadow.Flue();    //��ʼ������������
        AtlasRelieveMedical.Flue();    //��ʼ�����ٽ���������
        DressRelieveMedical.Flue();    //��ʼ��Bingo����������
        EmphasizeMedical.Flue();    //��ʼ��ת�̹�����
        LodgeMedical.Flue();    //��ʼ���ϻ���������

        //�����п�Ƭ���������ӵ�Bingo���������
        DressIncaOvershadow.BetEasyAcademy(StraightenMedical.CatLayAcademy());

        MyDogwood = false;   //δ����

        CardsParentScale.CatPlethora().UpdateScale();

        PinonKea.CatPlethora().SuitMy(PinonZone.UIMusic.BGM_Game);
    }

    /// <summary>
    /// ������Ϸ
    /// </summary>
    public void CapEasy()
    {
        MyLichen = false;
        PlayerPrefs.SetInt("CompleteNumber", PlayerPrefs.GetInt("CompleteNumber", 0) + 1);   //��¼��ɵĴ���
        if (PlayerPrefs.GetInt("CompleteNumber") == 1)
        {
            //��һ������Ϸ
            Debug.Log("���ǵ�һ������Ϸ");
            TallCouldFungal.CatPlethora().WaveOrDoomCould("1003");
        }

        UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(EasyBlink));  //�ر���Ϸ���
        //�������б���
        DressIncaOvershadow = null;
        FleshyOvershadow = null;
        //��������п�Ƭ
        StraightenMedical.UnmatchedEasy();

        UIMedical.CatPlethora().AvidUITroop(nameof(HomeBlink));  //�򿪴������

        CardsParentScale.CatPlethora().BackScale();

        //���Ŵ�����������
        PinonKea.CatPlethora().SuitMy(PinonZone.UIMusic.BGM_Main);
    }


    /// <summary>
    /// ��Ϸ����
    /// </summary>
    public void EasyBath()
    {
        //�ж��Ƿ��ɹ�����Ҫ�����������ټ���Bingo
        int passBingoNeedCount;
        switch (ThriveEarn.cardCount)
        {
            case 1:
                passBingoNeedCount = ThriveEarn.gameConfigData.passGameNeedBingoCount_1card;
                break;
            case 2:
                passBingoNeedCount = ThriveEarn.gameConfigData.passGameNeedBingoCount_2card;
                break;
            case 4:
                passBingoNeedCount = ThriveEarn.gameConfigData.passGameNeedBingoCount_4card;
                break;
            default:
                passBingoNeedCount = 0;
                break;
        }

        //����
        if(StraightenMedical.CatFocusAttach() >= passBingoNeedCount)
        {
            isSlots = true;
            Debug.Log("QQ_过关直接出现RoundOver" + isSlots);
            isNeedRoundOver = true;
            ShowRoundOverPanel();   //直接出现
        }
        //δ����
        else
        {
            if (!MyDogwood)
            {
                isNeedRevive = true;
                Debug.Log("直接弹出复活页面");
                ShowRevivePanel(null);  //直接问是否弹出复活面板
            }
            else
            {
                TallCouldFungal.CatPlethora().WaveCould("1011", PlayerPrefs.GetInt("PlaysNumber").ToString(), ThriveEarn.cardCount.ToString());  //roundoverû�������ؽ���
                isNeedRoundOver = true;
                isSlots = false;
                Debug.Log("QQ_复活了还输直接出现RoundOver" + isSlots);
                ShowRoundOverPanel();   //直接出现
            }
        }
    }

    /// <summary>
    /// 显示复活页面
    /// </summary>
    public void ShowRevivePanel(CleanerEarn messageData)
    {
        //如果没有在执行Bingo也没有在执行转盘动画，则显示复活页
        StartCoroutine(DelayRevivePanel());
    }

    IEnumerator DelayRevivePanel()
    {
        yield return new WaitForSeconds(0.4f);
        Debug.Log("MyAchingly" + MyAchingly + ", isWheeling" + isWheeling + ", PeepAvidResilient" + PeepAvidResilient + ", isNeedRevive" + isNeedRevive);
        if (!MyAchingly && !isWheeling && !PeepAvidResilient && isNeedRevive)
        {
            UIMedical.CatPlethora().AvidUITroop(nameof(CousinBlink));
            MyDogwood = true;
            isNeedRevive = false;
        }
    }

    /// <summary>
    /// 显示回合结束面板
    /// </summary>
    /// <param name="isSlots">是否需要Slots</param>
    public void ShowRoundOverPanel()
    {
        StartCoroutine(DelayRoundOverPanel());
    }

    public bool roundOverOpening = false;
    IEnumerator DelayRoundOverPanel()
    {
        if (roundOverOpening) yield break;
        roundOverOpening = true;
        yield return new WaitForSeconds(0.4f);
        roundOverOpening = false;
        
        Debug.Log("MyAchingly " + MyAchingly + ", isWheeling " + isWheeling + ", PeepAvidResilient " + PeepAvidResilient + ", isNeedRevive " + isNeedRevive + ", isNeedRoundOver " + isNeedRoundOver + ", isSlots " + isSlots);
        if (!MyAchingly && !isWheeling && !PeepAvidResilient && !isNeedRevive && isNeedRoundOver)
        {
            UIMedical.CatPlethora().AvidUITroop(nameof(ThickBathBeamBlink)).GetComponent<ThickBathBeamBlink>().Flue(isSlots);
            isSlots = false;
            
        }
    }

    /// <summary>
    /// ��ͣ��Ϸ
    /// </summary>
    public void TraceEasy()
    {
        WanCheater = false;
        DressIncaOvershadow.Trace();
        UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).transform.Find("Ring").gameObject.SetActive(false);
    }

    /// <summary>
    /// ������Ϸ
    /// </summary>
    public void IodineEasy()
    {
        WanCheater = true;
        DressIncaOvershadow.Iodine();
        UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).transform.Find("Ring").gameObject.SetActive(true);
    }

    /// <summary>
    /// �л��������ſ�Ƭ
    /// </summary>
    /// <returns></returns>
    public void CandidMite(int page)
    {
        Transform cardParent = GameObject.Find("CardsParent").transform;
        if (page == 1)
        {
            cardParent.DOMoveX(0f, 0.2f).onComplete += () => CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Mite_Mentally);
        }
        else if (page == 2)
        {
            cardParent.DOMoveX(CardsParentScale.moveDistance, 0.2f).onComplete += () => CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Mite_Mentally);
        }
    }

    public bool MyAchingly = false;   //isBingoing
    public bool PeepAvidResilient= false;   //needShowTurntable，是否需要执行转盘动画
    public bool isWheeling = false;   //是否正在显示转盘动画
    public bool isNeedRevive = false;   //是否需要复活
    public bool isNeedRoundOver = false;   //是否需要回合结束面板
    public bool isSlots = false;   //RoundOver页面是否需要Slots

    /// <summary>
    /// ��ʾת��
    /// </summary>
    void AvidResilient(CleanerEarn messageData)
    {
        if (!MyAchingly && PeepAvidResilient)
        {
            PeepAvidResilient = false;  //不需要执行转盘动画了，因为正在执行
            isWheeling = true;
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_WandSwitch);
            //在这里场景变白
            FleshyOvershadow.Bigwinani(FleshyOvershadow.spinimage, () => {
                FleshyOvershadow.Mat.AnimationState.SetAnimation(0, "full_boom", false);
                TraceEasy();  //��ͣ��Ϸ
                Debug.Log("��ʾת�̵�����Ϸ��ͣ");
                FleshyOvershadow.TotalEndRookLine.Play();
                AvidResilientBlink();
            });
        }
    }

    /// <summary>
    /// ��ʾת�̣��鿨������
    /// </summary>
    /// <returns></returns>
    void AvidResilientBlink()
    {
        //yield return new WaitForSeconds(1f);
        FleshyOvershadow.FocusSunlit();

        //UIMedical.CatPlethora().AvidUITroop(nameof(ResilientBlink)).GetComponent<ResilientBlink>().Flue();
        Debug.Log("A" + Time.frameCount);
        UIMedical.CatPlethora().AvidUITroop(nameof(LuckyWheelPanel)).GetComponent<LuckyWheelPanel>().Init();
    }
}
