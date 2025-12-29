using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class EasyBlink : LastUITroop
{
    [UnityEngine.Serialization.FormerlySerializedAs("coinsText")]    /// <summary>
                                                                     /// �����ʾ
                                                                     /// </summary>
    public Text BouleRope;
    [UnityEngine.Serialization.FormerlySerializedAs("backBtn")]
    /// <summary>
    /// ���ذ�ť
    /// </summary>
    public Button BarbSad;
    [UnityEngine.Serialization.FormerlySerializedAs("changePageBtn")]
    /// <summary>
    /// 4�ſ�Ƭʱ�л�12�ź�34�ŵİ�ť
    /// </summary>
    public Button InductMiteSad;
    [UnityEngine.Serialization.FormerlySerializedAs("changePageBtnParent")]
    /// <summary>
    /// �л���Ƭ��ť�ĸ�����
    /// </summary>
    public Image InductMiteSadAcross;

    /// <summary>
    /// ��������ͼƬ
    /// </summary>
    [Header("�л���Ƭҳ����Image")]
    [UnityEngine.Serialization.FormerlySerializedAs("card1IndexImg")] public Image Gram1IndexPit;
    [UnityEngine.Serialization.FormerlySerializedAs("card2IndexImg")] public Image Gram2IndexPit;
    [UnityEngine.Serialization.FormerlySerializedAs("card3IndexImg")] public Image Gram3IndexPit;
    [UnityEngine.Serialization.FormerlySerializedAs("card4IndexImg")] public Image Gram4IndexPit;

    [Header("�����ʯ����")]
    [UnityEngine.Serialization.FormerlySerializedAs("coinsPrefab")] public GameObject BouleCenter;  //��ҷɶ���Ԥ����
    [UnityEngine.Serialization.FormerlySerializedAs("diamondsPrefab")] public GameObject AlphabetCenter;  //��ʯ�ɶ���Ԥ����

    /// <summary>
    /// ����������ʾ��ͼƬ
    /// ����Ƭ����Ϊ4��ʱ�����Ҵ�ʱ��ʾ����12���ſ�Ƭ����12��ʾ���ͼƬ��34��ʾ��ɫͼƬ
    /// ����Ƭ����Ϊ4��ʱ�����Ҵ�ʱ��ʾ����34���ſ�Ƭ����12��ʾ��ɫͼƬ��34��ʾ���ͼƬ
    /// </summary>
    [Header("�л���Ƭҳ��ɫͼƬ")]
    [UnityEngine.Serialization.FormerlySerializedAs("card1IndexSprite")] public Sprite Gram1BouleSmooth;
    [UnityEngine.Serialization.FormerlySerializedAs("card2IndexSprite")] public Sprite Gram2BouleSmooth;
    [UnityEngine.Serialization.FormerlySerializedAs("card3IndexSprite")] public Sprite Gram3BouleSmooth;
    [UnityEngine.Serialization.FormerlySerializedAs("card4IndexSprite")] public Sprite Gram4BouleSmooth;

    /// <summary>
    /// ���Ż�ɫͼƬ
    /// </summary>
    [Header("�л���Ƭҳ��ɫͼƬ")]
    [UnityEngine.Serialization.FormerlySerializedAs("card1IndexSpriteGray")] public Sprite Gram1BouleSmoothTend;
    [UnityEngine.Serialization.FormerlySerializedAs("card2IndexSpriteGray")] public Sprite Gram2BouleSmoothTend;
    [UnityEngine.Serialization.FormerlySerializedAs("card3IndexSpriteGray")] public Sprite Gram3BouleSmoothTend;
    [UnityEngine.Serialization.FormerlySerializedAs("card4IndexSpriteGray")] public Sprite Gram4BouleSmoothTend;

    private bool InductSadIndeed = true;    //�л�ҳ����ť�Ƿ����
    private int currentMite = 1;    //��ǰҳ��

    [Header("��Ч")]
    [UnityEngine.Serialization.FormerlySerializedAs("collect")] public GameObject Disgust;  //���������Ч
    [UnityEngine.Serialization.FormerlySerializedAs("diamondsFly")] public GameObject AlphabetLow;  //��ʯ����Ч


    private void Start()
    {
        BarbSad.GetComponent<ButtonsOrbit>().WeSword += Topi;

        //ע���л�ҳ������¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Mite_Mentally, (m) => InductSadIndeed = true);
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Harsh_But, BubbleHarshRope);



        if (SpinalAnew.OrPanic())
        {
            transform.Find("Top/CashOutEnter_1").gameObject.SetActive(false);
        }
        else
        {
            transform.Find("Top/CashOutEnter_1").gameObject.SetActive(true);
        }
    }

    public void OnEnable()
    {

        //�����4�ſ�Ƭ����ʾ�л�ҳ����ť
        if (ThriveEarn.cardCount == 4)
        {
            InductMiteSadAcross.gameObject.SetActive(true);
            InductMiteSad.GetComponent<Button>().onClick.AddListener(CandidMite);
            BetCandidMiteAdjunct(1);    //Ĭ����ʾ��1��2�ſ�
        }
        //�����1��2�ſ�Ƭ�������л�ҳ����ť
        else
        {
            InductMiteSadAcross.gameObject.SetActive(false);
        }

        //��ʾ�������
        BouleRope.text = ContendEarn.CatPlethora().Harsh.ToString();

        GameObject.Find("CardsParent").transform.position = new Vector3(0, 0.2f, 0);
    }

    /// <summary>
    /// �����л�ҳ����ť�Ƿ����
    /// </summary>
    /// <param name="isEnable"></param>
    public void BetCandidMiteSadImpenetrable(bool isEnable)
    {
        InductMiteSad.interactable = isEnable;
    }

    /// <summary>
    /// �л�ҳ������ʾ�������ſ�Ƭ
    /// </summary>
    void CandidMite()
    {
        if (!InductSadIndeed) return;
        InductSadIndeed = false;

        //��������ǵ�һҳ������ʾ�ڶ�ҳ��������ʾ��һҳ
        if (currentMite == 1)
        {
            currentMite = 2;
            //��ʾ��2ҳ��12��Ƭ��ң�12��Ƭ���ɫ
            BetCandidMiteAdjunct(2);
        }
        else if (currentMite == 2)
        {
            currentMite = 1;
            BetCandidMiteAdjunct(1);
        }

        EasyMedical.CatPlethora().CandidMite(currentMite);
    }

    /// <summary>
    /// ��ʾ��ǰҳ����ʾ
    /// </summary>
    /// <param name="page"></param>
    void BetCandidMiteAdjunct(int page)
    {
        if (page == 1)
        {
            Gram1IndexPit.sprite = Gram1BouleSmooth;
            Gram2IndexPit.sprite = Gram2BouleSmooth;
            Gram3IndexPit.sprite = Gram3BouleSmoothTend;
            Gram4IndexPit.sprite = Gram4BouleSmoothTend;
        }
        else if (page == 2)
        {
            Gram1IndexPit.sprite = Gram1BouleSmoothTend;
            Gram2IndexPit.sprite = Gram2BouleSmoothTend;
            Gram3IndexPit.sprite = Gram3BouleSmooth;
            Gram4IndexPit.sprite = Gram4BouleSmooth;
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
    /// ������ҳ
    /// </summary>
    void Topi()
    {
        //游戏暂停时不允许退出
        if (EasyMedical.CatPlethora().WanCheater)
        {
            UIMedical.CatPlethora().AvidUITroop(nameof(TraceBlink));
        }
    }

    /// <summary>
    /// �������ʱ������Ч
    /// </summary>
    /// <param name="transform">�������ʼλ��</param>
    public void SwordPickaxe(Transform trans)
    {
        EasyMedical.CatPlethora().WanCheater = false;   //��ֹ��Ҳ���
        Vector2 startPos = EasyUtility.SolarTrendWeUI(trans);

        // ��ȡUIԪ�ص�RectTransform��������ͨTransform
        RectTransform magicHat = transform.Find("Bottom/MagicHat").GetComponent<RectTransform>();
        SunlitOvershadow item = magicHat.GetComponent<SunlitOvershadow>();
        Vector2 endPos = item.spinimage.GetComponent<RectTransform>().position; // ʹ��position������anchoredPosition

        GameObject collectClone = EasyOrangeSack.CatPlethora().CatEon("Collect", Disgust);

        // �ؼ��޸ģ����ø�����ΪCanvas��ʹ���������궨λ
        RectTransform canvasRect = GameObject.FindWithTag("Canvas").GetComponent<RectTransform>();
        collectClone.transform.SetParent(canvasRect);
        collectClone.transform.position = startPos; // ʹ����������position
        collectClone.transform.localScale = Vector3.one;

        // ʹ��DOMove�ƶ�����Ϊposition���������꣩
        collectClone.transform.DOPath(StarPath(startPos, endPos), 0.3f).OnComplete(() =>
        {
            item.Fx_Hit.SetActive(true);
            item.ActivateTurntable();
            EasyMedical.CatPlethora().WanCheater = true;   //��ҿ��Բ���
            EasyOrangeSack.CatPlethora().ChewEon("Collect", collectClone);
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_QuickEnergy);     //������Ч
            //������Ϣ���������ٽ���
            CleanerHeydayLogic.CatPlethora().Wave("DaubGrid");
        });
    }

    /// <summary>
    /// �����ʯʱ������Ч
    /// </summary>
    /// <param name="trans"></param>
    public void SaturateLow(Transform trans)
    {
        Vector2 startPos = EasyUtility.SolarTrendWeUI(trans);

        // ��ȡUIԪ�ص�RectTransform��������ͨTransform
        RectTransform endPosRect = transform.Find("Top/CashOutEnter_1/MoneyIcon").GetComponent<RectTransform>();
        Vector2 endPos = endPosRect.position; // ʹ��position������anchoredPosition

        GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", AlphabetCenter);
        AlphabetLow.transform.SetParent(transform, false);
        AlphabetLow.transform.position = startPos;
        AlphabetLow.transform.localScale = Vector3.one;
        AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = CatMisdeedCap().position;
        AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
    }

    /// <summary>
    /// ������ʱ������Ч
    /// </summary>
    /// <param name="trans"></param>
    public void HarshLow(Transform trans)
    {
        Vector2 startPos = EasyUtility.SolarTrendWeUI(trans);

        // ��ȡUIԪ�ص�RectTransform��������ͨTransform
        RectTransform endPosRect = transform.Find("Top/CoinsBox").GetComponent<RectTransform>();
        Vector2 endPos = endPosRect.position; // ʹ��position������anchoredPosition

        GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", BouleCenter);
        AlphabetLow.transform.SetParent(transform, false);
        AlphabetLow.transform.position = startPos;
        AlphabetLow.transform.localScale = Vector3.one;
        AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = CatVaryCap().position;
        AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
    }

    /// <summary>
    /// ��ȡ��ҷ��ж������յ�
    /// </summary>
    /// <returns></returns>
    public Transform CatVaryCap()
    {
        return transform.Find("Top/CoinsBox").transform;
    }

    /// <summary>
    /// ��ȡ��ʯ���ж������յ�
    /// </summary>
    /// <returns></returns>
    public Transform CatMisdeedCap()
    {
        return transform.Find("Top/CashOutEnter_1/MoneyIcon").transform;
    }

    public Vector3[] StarPath(Vector3 StartPos,Vector3 EndPos) 
    {
        float A = Random.Range(-2.5f, 2.5f);
        Vector3[] StartPathani = BezierUtils.GetBeizerList(StartPos,new Vector3((StartPos.x + EndPos.x)/2+A, (StartPos.y + EndPos.y) / 2 + A/2, 0), EndPos, 10);
        return StartPathani;
    }

}
