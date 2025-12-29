using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

/// <summary>
/// Bingo��ı��ֲ�
/// </summary>
public class FocusIncaTear : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("currBall")]    public BoilInca AkinInca;    //��ǰ����ʱ����
[UnityEngine.Serialization.FormerlySerializedAs("timeBar")]    public Image EarnMad;       //����ʱ��
[UnityEngine.Serialization.FormerlySerializedAs("ballsLeftText")]    public Text IrishLeftRope;   //ʣ��������ʾ
[UnityEngine.Serialization.FormerlySerializedAs("magBtn")]    public Button magSad;       //���ٰ�ť
[UnityEngine.Serialization.FormerlySerializedAs("timeMagSprs")]    
    public Sprite[] EarnKeyWork;    //���ٰ�ť��ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("ballsAtlas")]    public SpriteAtlas IrishGrand;   //Bingo���ͼ��

    private int EarnKey= 1;    //����
    

    private List<FocusInca> DressKnead;     //����Bingo�����

    private int AgeActiveIncaRumen;     //������Ϸ���ͬʱ���ڵ�Bingo�������

    /// ����Bingo��λ��
    private Vector2[] YolkNecessity= new Vector2[]
    {
        new Vector2(-368.7f, 0),//����������ɵ�
        new Vector2(-243.3998f, 0),
        new Vector2(-121.5f, 0),
        new Vector2(-0.8f,0),
        new Vector2(120.7f, 0),
        new Vector2(243.4f, 0),
        new Vector2(370.8f, 0),//�������������Ļ��յ�   
    };

    private void Start()
    {
        magSad.GetComponent<ButtonsOrbit>().WeSword += CandidRookKey;  //Ϊ���ٰ�ť���ӵ���¼�
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        CleanerHeydayLogic.CatPlethora().TethysLay(CleanerTulip.Candid_RookKey);    //�Ƴ�֮ǰ����Ϣ����
        AgeActiveIncaRumen = ThriveEarn.gameConfigData.maxActiveBallCount + 1;
        UnmatchedLayKnead();   //����������
        //Ĭ�ϱ���
        EarnKey = 1;
        transform.Find("TimeMagBtn").GetComponent<Image>().sprite = EarnKeyWork[0];
        DressKnead = new List<FocusInca>();
    }

    /// <summary>
    /// �޸ı���
    /// </summary>
    void CandidRookKey()
    {
        EarnKey++;
        if (EarnKey > 3) EarnKey = 1;

        transform.Find("TimeMagBtn").GetComponent<Image>().sprite = EarnKeyWork[EarnKey - 1];

        //������Ϣ��֪ͨ�Ѿ��޸ĳ�����
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_RookKey, new CleanerEarn(EarnKey));
    }

    /// <summary>
    /// �����µ�Bingo��
    /// </summary>
    /// <param name="number"></param>
    public void FightFocusInca(int number)
    {
        GameObject ball = EasyOrangeSack.CatPlethora().CatEon("FocusInca", EasyMedical.CatPlethora().DressIncaCenter);
        FocusInca bingoBall = ball.GetComponent<FocusInca>();
        string ballName = "UI_Ball" + ((number - 1) / 15 + 1);
        bingoBall.Flue(number, IrishGrand.GetSprite(ballName));
        bingoBall.transform.SetParent(transform.Find("BingoBallMask"), false);
        bingoBall.transform.SetAsFirstSibling();    //����������
        bingoBall.transform.localPosition = YolkNecessity[0];
        DressKnead.Add(bingoBall);
    }

    /// <summary>
    /// ��������Bingo��
    /// </summary>
    private void UnmatchedLayKnead()
    {
        if(DressKnead == null || DressKnead.Count == 0) return;
        for (int i = 0; i < DressKnead.Count; i++)
        {
            EasyOrangeSack.CatPlethora().ChewEon(DressKnead[i].gameObject.name, DressKnead[i].gameObject);
        }
    }

    /// <summary>
    /// Bingo��������λ
    /// </summary>
    public void IbexInca()
    {
        int Lover= DressKnead.Count;   //��ǰ����Bingo������
        if (Lover == 0) return;

        for (int i = 0; i < DressKnead.Count; i++)
        {
            DressKnead[i].transform.DOLocalMove(YolkNecessity[DressKnead.Count - i], 0.5f).onComplete += () =>
            {
                if (DressKnead.Count == AgeActiveIncaRumen)
                {
                    //���յ�һ����
                    EasyOrangeSack.CatPlethora().ChewEon(DressKnead[0].gameObject.name, DressKnead[0].gameObject);
                    DressKnead.RemoveAt(0);

                    CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Bland_Bingo_Inca);    //�л�����Bingo�������ر��Ѿ����ܵ������ʾ
                }
            };
        }
    }

    /// <summary>
    /// ���¼�ʱ��
    /// </summary>
    /// <param name="ballTimeInterval"> ��ʼ��ʱ���� </param>
    public void BubbleRookMad(float ballTimeInterval)
    {
        DOTween.Kill(EarnMad);
        EarnMad.fillAmount = 1;
        EarnMad.DOFillAmount(0, ballTimeInterval / EarnKey).SetEase(Ease.Linear);   //����s
    }

    /// <summary>
    /// �޸�ʱ�䱶��
    /// </summary>
    /// <param name="ballTimeInterval">��ʼ��ʱ����</param>
    /// <returns>����õ���ʱ��</returns>
    public float BubbleRookKey(float ballTimeInterval)
    {
        DOTween.Kill(EarnMad);  //ɱ�˴˴ζ���������ʣ��ʱ��ʱʹ������ֵ
        float theRest = EarnMad.fillAmount;   //ʣ��ı���
        float newTime = ballTimeInterval / EarnKey * theRest;   //�µ�ʱ��
        
        EarnMad.DOFillAmount(0, newTime).SetEase(Ease.Linear);   //����
        return (ballTimeInterval / EarnKey) - newTime;   //�������ü�ʱ��
    }

    /// <summary>
    /// ���µ�ǰ��
    /// ��Ҫ�����и��Ӷ�������Ϻ����
    /// </summary>
    /// <returns> ��ǰ������� </returns>
    public void BubbleBoilInca(int number)
    {
        string ballName = "UI_Ball" + ((number - 1) / 15 + 1);
        AkinInca.Flue(number, IrishGrand.GetSprite(ballName));

        //����һ����Ϣ
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Wake_Mix_Avid, new CleanerEarn(number));
    }

    /// <summary>
    /// ����ʣ������
    /// </summary>
    /// <param name="count">ʣ������</param>
    public void BubblePearRope(int count)
    {
        int countLeft = count - 1;
        IrishLeftRope.text = countLeft > 0 ? countLeft.ToString() : "0";
    }

    public void BetTreadCrash(bool isRun)
    {
        if (!isRun)
        {
            DOTween.Pause(EarnMad);
        }
        else
        {
            DOTween.Play(EarnMad);
        }
    }
}
