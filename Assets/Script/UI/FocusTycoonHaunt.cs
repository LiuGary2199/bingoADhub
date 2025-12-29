using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bingo��������
/// </summary>
public class FocusTycoonHaunt : LastUITroop
{
    private string _ImposeCook;  //��影�����������
    private int _ImposeBut;  //��影��������
[UnityEngine.Serialization.FormerlySerializedAs("rewardText")]
    public Text ImposeRope;  //���������ı�
[UnityEngine.Serialization.FormerlySerializedAs("doubleRewardBtn")]    public Button SchemeTycoonSad;  //˫��������ť
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn")]    public Button YewTycoonSad;  //ȷ�Ͻ�����ť
[UnityEngine.Serialization.FormerlySerializedAs("rewardCoins")]
    public Sprite ImposeHarsh;      //��ҽ���
[UnityEngine.Serialization.FormerlySerializedAs("rewardDiamonds")]    public Sprite ImposeSaturate;   //��ʯ����
[UnityEngine.Serialization.FormerlySerializedAs("rewardScratchCard")]    public Sprite ImposeAscribeEasy;  //�ιο�����

    bool MyArduous= false;

    private void Start()
    {
        SchemeTycoonSad.GetComponent<ButtonsOrbit>().WeSword += CatZigzagTycoonSadSword;
        YewTycoonSad.GetComponent<ButtonsOrbit>().WeSword += CatTycoonSadSword;
    }

    private void OnEnable()
    {
        EasyMedical.CatPlethora().TraceEasy();
        Debug.Log("Bingo��������������Ϸ��ͣ");
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    /// <param name="rewardName">��������</param>
    /// <param name="rewardNum">��������</param>
    public void Flue(string rewardName, int rewardNum)
    {
        //不看广告的按钮 延迟出现
        YewTycoonSad.gameObject.SetActive(false);
        StartCoroutine(ShowNoAdBtn());

        MyArduous = false;

        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_Rewards);
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);

        _ImposeCook = rewardName;
        _ImposeBut = rewardNum;

        if(_ImposeCook == "Diamonds")
        {
            _ImposeBut = EasyUtility.SaturateToxic(rewardNum);
        }

        if(SpinalAnew.OrPanic() && (rewardName == "Diamonds" || rewardName == "ScratchCard"))
        {
            _ImposeCook = "Coins";
            _ImposeBut = 100;
        }
           

        switch (_ImposeCook)
        {
            case "Coins":
                transform.Find("RewardIcon").GetComponent<Image>().sprite = ImposeHarsh;
                ImposeRope.text = "+ " + _ImposeBut;
                break;
            case "Diamonds":
                transform.Find("RewardIcon").GetComponent<Image>().sprite = ImposeSaturate;
                ImposeRope.text = "+ " + _ImposeBut;
                break;
            case "ScratchCard":
                transform.Find("RewardIcon").GetComponent<Image>().sprite = ImposeAscribeEasy;
                ImposeRope.text = "+ " + _ImposeBut;
                break;
            default:
                Debug.Log("�������ʹ���");
                break;
        }
        transform.Find("RewardIcon").GetComponent<Image>().SetNativeSize();  //����ͼƬ��С
    }

    IEnumerator ShowNoAdBtn()
    {
        yield return new WaitForSeconds((float)ThriveEarn.showNoAdBtnTimeDelay);
        YewTycoonSad.gameObject.SetActive(true);
    }

    /// <summary>
    /// ˫��������ť���
    /// </summary>
    void CatZigzagTycoonSadSword()
    {
        if (MyArduous) return;
        ADMedical.Plethora.CuteTycoonSouth((b) =>
        {
            if (b)
            {
                CatTycoon(2);
            }
        }, "3");    //Bingo���������ʯ
    }

    /// <summary>
    /// ȷ�Ͻ�����ť���
    /// </summary>
    void CatTycoonSadSword()
    {
        if (MyArduous) return;
        ADMedical.Plethora.NoNarrowMudRumen();  //����������
        Debug.Log("增加广告次数");
        CatTycoon(1);
    }

    /// <summary>
    /// ��ȡ����
    /// </summary>
    /// <param name="multi">����</param>
    void CatTycoon(int multi)
    {
        
        MyArduous = true;

        EasyBlink gamePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>();  //������
        switch (_ImposeCook)
        {
            case "Coins":
                ContendEarn.CatPlethora().Harsh += _ImposeBut * multi;
                TallCouldFungal.CatPlethora().WaveCould("1009", "0", (_ImposeBut * multi).ToString(), (multi == 2 ? "1" : "0"));  //bingo��������¼�
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetCoin);  //��Ч
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                //���Ž�ҷ���
                GameObject coinsFly = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", gamePanel.BouleCenter);
                coinsFly.transform.SetParent(transform.parent, false);
                coinsFly.transform.position = transform.position;
                coinsFly.transform.localScale = Vector3.one;
                coinsFly.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatVaryCap().position;
                coinsFly.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                break;
            case "Diamonds":
                ContendEarn.CatPlethora().Saturate += _ImposeBut * multi;
                TallCouldFungal.CatPlethora().WaveCould("1009", "1", (_ImposeBut * multi).ToString(), (multi == 2 ? "1" : "0"));  //bingo��������¼�
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);  //��Ч
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                //������ʯ����
                GameObject AlphabetLow= EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", gamePanel.AlphabetCenter);
                AlphabetLow.transform.SetParent(transform.parent, false);
                AlphabetLow.transform.position = transform.position;
                AlphabetLow.transform.localScale = Vector3.one;
                AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatMisdeedCap().position;
                AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                CashOutManager.CatPlethora().AddMoney(_ImposeBut * multi);  //�����ֽ�
                break;
            case "ScratchCard":
                ContendEarn.CatPlethora().AscribeEasy += _ImposeBut * multi;
                TallCouldFungal.CatPlethora().WaveCould("1009", "2", (_ImposeBut * multi).ToString(), (multi == 2 ? "1" : "0"));  //bingo��������¼�
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetScratch);  //��Ч
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                //EasyMedical.CatPlethora().IodineEasy();     //������Ϸ
                //CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Avid_Resilient_Blink);   //������Ϣ
                break;
            default:
                Debug.Log("�������ʹ���");
                break;
        }

        StartCoroutine(CatTycoonRoost());
    }

    /// <summary>
    /// ��ȡ��Һ���ʯ��رս�������
    /// </summary>
    /// <returns></returns>
    IEnumerator CatTycoonRoost()
    {
        yield return null;
        EasyMedical.CatPlethora().IodineEasy();     //������Ϸ   
        Debug.Log("继续游戏");
        EasyMedical.CatPlethora().MyAchingly = false;  //�ر�Bingo
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Avid_Resilient_Blink);   //������Ϣ
        Debug.Log("Bingo后弹窗复活页面");
        EasyMedical.CatPlethora().PeepAvidResilient = false;
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Show_Revive_Panel);   //展示复活页面
        Debug.Log("QQ_Bingo后弹窗roundover界面" + EasyMedical.CatPlethora().isSlots);
        EasyMedical.CatPlethora().ShowRoundOverPanel();   //显示roundover界面
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);  //�رս�������
    }
}
