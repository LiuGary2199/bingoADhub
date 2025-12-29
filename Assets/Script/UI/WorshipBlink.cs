using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ����ҳ��
/// </summary>
public class WorshipBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AmazeSad;     //�رհ�ť
[UnityEngine.Serialization.FormerlySerializedAs("musicBtn")]    public Button StampSad;     //����
[UnityEngine.Serialization.FormerlySerializedAs("soundBtn")]    public Button ChafeSad;     //��Ч
[UnityEngine.Serialization.FormerlySerializedAs("vibrationBtn")]    public Button NorthwardSad; //��
[UnityEngine.Serialization.FormerlySerializedAs("privacyBtn")]    public Button TobaccoSad;  //��˽
[UnityEngine.Serialization.FormerlySerializedAs("TermsOfUseBtn")]    public Button FloutAxHueSad;  //��������
[UnityEngine.Serialization.FormerlySerializedAs("onSprite")]
    public Sprite WeSmooth;    //���ı���ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("offSprite")]    public Sprite BogSmooth;   //�صı���ͼƬ

    private bool MyPinonIt;
    private bool MyVigorIt;
    private bool MyChronicleIt;

    void Start()
    {
        AmazeSad.GetComponent<ButtonsOrbit>().WeSword += Roost;
        StampSad.onClick.AddListener(Pinon);
        ChafeSad.onClick.AddListener(Vigor);
        NorthwardSad.onClick.AddListener(Chronicle);
        TobaccoSad.onClick.AddListener(AvidPrivacy);
        FloutAxHueSad.onClick.AddListener(AvidFloutAxHue);

        MyPinonIt = PinonKea.CatPlethora().BgPinonWillow;
        MyVigorIt = PinonKea.CatPlethora().HalitePinonWillow;
        MyChronicleIt = BoastMedical.CatPlethora().OrBoastMoat();

        BetItOrRoe(StampSad, MyPinonIt);
        BetItOrRoe(ChafeSad, MyVigorIt);
        BetItOrRoe(NorthwardSad, MyChronicleIt);
    }

    /// <summary>
    /// �رմ���
    /// </summary>
    void Roost()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }

    /// <summary>
    /// ��������
    /// </summary>
    void Pinon()
    {   
        MyPinonIt = !MyPinonIt;
        BetItOrRoe(StampSad, MyPinonIt);
        Debug.Log("�����Ƿ������" + MyPinonIt);
        PinonKea.CatPlethora().BgPinonWillow = MyPinonIt;
    }

    /// <summary>
    /// ������Ч
    /// </summary>
    void Vigor()
    {
        MyVigorIt = !MyVigorIt;
        BetItOrRoe(ChafeSad, MyVigorIt);
        PinonKea.CatPlethora().HalitePinonWillow = MyVigorIt;
    }

    /// <summary>
    /// ������
    /// </summary>
    void Chronicle() 
    {
        MyChronicleIt = !MyChronicleIt;
        BetItOrRoe(NorthwardSad, MyChronicleIt);
        BoastMedical.CatPlethora().BetEnterMoat(MyChronicleIt);
    }

    /// <summary>
    /// ��ʾ��˽Э��
    /// </summary>
    void AvidPrivacy()
    {
        Debug.Log("��ʾ��˽Э��");
    }

    void AvidFloutAxHue()
    {
        Debug.Log("��ʾ��������");
    }

    /// <summary>
    /// ����һ�����ذ�ť��״̬
    /// </summary>
    /// <param name="btn">����</param>
    /// <param name="isOn">�Ƿ���</param>
    void BetItOrRoe(Button btn, bool isOn)
    {
        Vector2 onPos = new Vector2(41, 5.6f);
        Vector2 offPos = new Vector2(-44.6f, 5.6f);

        if (isOn)
        {
            btn.transform.Find("Blocks").localPosition = onPos;
            btn.GetComponent<Image>().sprite = WeSmooth;
        }
        else
        {
            btn.transform.Find("Blocks").localPosition = offPos;
            btn.GetComponent<Image>().sprite = BogSmooth;
        }
    }
}
