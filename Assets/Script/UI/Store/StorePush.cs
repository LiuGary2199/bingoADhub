using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// �̵����
/// </summary>
public class StorePush : MonoBehaviour
{
    /// <summary>
    /// ��������
    /// </summary>
    private StoreItemData Weld;
[UnityEngine.Serialization.FormerlySerializedAs("get_watchAds_Btn")]
    public Button Yew_StonyOre_Sad; //�ۿ���水ť
[UnityEngine.Serialization.FormerlySerializedAs("get_coin_Sprite")]    public Button Yew_Cart_Smooth;  //��һ�ȡ��ť
[UnityEngine.Serialization.FormerlySerializedAs("card1Sprite")]
    public Sprite Gram1Smooth; //1�ſ�Ƭ
[UnityEngine.Serialization.FormerlySerializedAs("card3Sprite")]    public Sprite Gram3Smooth; //3�ſ�Ƭ
[UnityEngine.Serialization.FormerlySerializedAs("card4Sprite")]    public Sprite Gram4Smooth; //4�ſ�Ƭ

    /// <summary>
    /// ��ʼ��
    /// </summary>
    /// <param name="data">��������</param>
    public void Flue(StoreItemData data)
    {
        this.Weld = data;
        // ��ʾ��������
        switch (data.itemType)
        {
            case "CardBunch":
                //��Ƭ��
                break;
        }

        //��ʾ��������
        transform.Find("ItemNumber").GetComponent<Text>().text = "X" + data.number;
        //��ʾ����ͼƬ
        BetHobbySmooth(data.number);

        //��ʾ���߻�÷�ʽ
        switch (data.currencyType)
        {
            //��ҹ���
            case "Coins":
                Yew_StonyOre_Sad.gameObject.SetActive(false);
                Yew_Cart_Smooth.gameObject.SetActive(true);
                Yew_Cart_Smooth.transform.Find("Text").GetComponent<Text>().text = data.price.ToString();
                Yew_Cart_Smooth.GetComponent<ButtonsOrbit>().WeSword += CatSadSwordHueHarsh;
                break;
            //�ۿ����
            case "WatchAd":
                Yew_StonyOre_Sad.gameObject.SetActive(true);
                Yew_Cart_Smooth.gameObject.SetActive(false);
                Yew_StonyOre_Sad.GetComponent<ButtonsOrbit>().WeSword += CatSadSwordSlideTo;
                break;
        }
    }

    /// <summary>
    /// ����湺����߰�ť���
    /// </summary>
    void CatSadSwordSlideTo()
    {
        // �ۿ���湺������߼�
        ADMedical.Plethora.CuteTycoonSouth((b) =>
        {
            if (b)
            {
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetBingoCard);  //��Ч
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                AirstreamWispy.CatPlethora().CandidAirstreamWispy(Weld.number);
                TallCouldFungal.CatPlethora().WaveCould("1004", PlayerPrefs.GetInt("PlaysNumber").ToString(), "0");     //�ɹ�����Bingo��Ƭ
            }
        }, "1");    //����Ϊ����Bingo����λ
    }

    /// <summary>
    /// ��ҹ�����߰�ť���
    /// </summary>
    void CatSadSwordHueHarsh()
    {
        if(ContendEarn.CatPlethora().Harsh >= Weld.price)
        {
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetBingoCard);  //��Ч
            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
            AirstreamWispy.CatPlethora().CandidAirstreamWispy(Weld.number);
            ContendEarn.CatPlethora().Harsh -= Weld.price;
            TallCouldFungal.CatPlethora().WaveCould("1004", PlayerPrefs.GetInt("PlaysNumber").ToString(), Weld.price.ToString());     //�ɹ�����Bingo��Ƭ
        }
        else
        {
            DeathMedical.CatPlethora().AvidDeath("You don't have enough coins.");
        }
    }

    /// <summary>
    /// ���õ���ͼƬ
    /// </summary>
    /// <param name="number"></param>
    void BetHobbySmooth(int number)
    {
        if(Weld.itemType == "CardBunch")
        {
            Image itemImage = transform.Find("ItemImage").GetComponent<Image>();
            switch (number)
            {
                case 1:
                case 2:
                    itemImage.sprite = Gram1Smooth;
                    break;
                case 3:
                    itemImage.sprite = Gram3Smooth;
                    break;
                default:
                    itemImage.sprite = Gram4Smooth;
                    break;
            }
            itemImage.SetNativeSize();
        }
    }
}
