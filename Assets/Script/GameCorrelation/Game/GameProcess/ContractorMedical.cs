using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ��Ƭ�ܹ�����
/// </summary>
public class ContractorMedical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("cardPrefab")]    /// <summary>
    /// ��ƬԤ����
    /// </summary>
    public GameObject GramCenter;

    /// <summary>
    /// ���п�Ƭ
    /// </summary>
    private List<Separable> Roost;
[UnityEngine.Serialization.FormerlySerializedAs("a")]
    public Transform a;
    /// <summary>
    /// ��ʼ�����п�Ƭ
    /// </summary>
    public void Flue()
    {
        //������Ƭ
        List<Transform> gridsTransform = new List<Transform>();
        Roost = new List<Separable>();
        Transform cardParent = GameObject.Find("CardsParent").transform;

        for (int i = 0; i < ThriveEarn.cardCount; i++)
        {
            GameObject card = EasyOrangeSack.CatPlethora().CatEon("Separable", GramCenter);
            card.transform.SetParent(cardParent, false);
            gridsTransform.Add(card.transform);
            Roost.Add(card.GetComponent<Separable>());
        }
        //���ÿ�Ƭ��λ��
        switch (gridsTransform.Count)
        {
            case 1:
                a = gridsTransform[0];
                gridsTransform[0].position = ThriveEarn.singleCardPos;
                break;
            case 2:
                gridsTransform[0].position = ThriveEarn.doubleCardPos[0];
                gridsTransform[1].position = ThriveEarn.doubleCardPos[1];
                break;
            case 4:
                gridsTransform[0].position = ThriveEarn.fourCardPos[0];
                gridsTransform[1].position = ThriveEarn.fourCardPos[1];
                gridsTransform[2].position = ThriveEarn.fourCardPos[2];
                gridsTransform[3].position = ThriveEarn.fourCardPos[3];
                break;
            default:
                Debug.LogError("��Ƭ��������");
                break;
        }

        //ע������֮ǰ����ע����¼�
        CleanerHeydayLogic.CatPlethora().TethysLay(CleanerTulip.Wake_Mix_Avid);
        //��ʼ����Ƭ
        for (int i = 0; i < gridsTransform.Count; i++)
        {
            gridsTransform[i].GetComponent<Separable>().Flue();
        }
    }

    /// <summary>
    /// ���տ�Ƭ
    /// </summary>
    public void UnmatchedEasy()
    {
        foreach (Separable card in Roost)
        {
            EasyOrangeSack.CatPlethora().ChewEon(card.gameObject.name, card.gameObject);
        }
    }

    /// <summary>
    /// ��ȡ���п�Ƭ�����֣����ظ�
    /// </summary>
    public List<int> CatLayAcademy()
    {
        List<int> GramNumbers= new List<int>();
        foreach (Separable card in Roost) 
        {
            GramNumbers.AddRange(card.CatLayAcademy());
        }

        //ȥ��
        GramNumbers = GramNumbers.DistinctBy(x => x).ToList(); 
        return GramNumbers;
    }

    /// <summary>
    /// һ���ж���Bingo��
    /// </summary>
    /// <returns></returns>
    public int CatFocusAttach()
    {
        int bingoNumber = 0;
        foreach (Separable card in Roost)
        {
            bingoNumber += card.CatFocusAttach();
        }
        return bingoNumber;
    }

    /// <summary>
    /// ��ȡ��ѡ�и�������������
    /// </summary>
    /// <param name="number">��Ƕ��ٸ�����</param>
    public List<EasyWake> CatStopChant(int number)
    {
        List<EasyWake> cardGrids = new List<EasyWake>();
        List<EasyWake> cardGridsToDaub = new List<EasyWake>();

        foreach (Separable card in Roost)
        {
            cardGrids.AddRange(card.CatIntenseChant());
        }

        if (cardGrids.Count < number)
        {
            number = cardGrids.Count;
        }

        for (int i = 0; i < number; i++)
        {
            int index = Random.Range(0, cardGrids.Count);
            cardGridsToDaub.Add(cardGrids[index]);
        }
        return cardGridsToDaub;
    }
}
