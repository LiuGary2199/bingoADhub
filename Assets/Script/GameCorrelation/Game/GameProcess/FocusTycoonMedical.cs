using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bingo����������
/// </summary>
public class FocusTycoonMedical : MonoBehaviour
{
    /// <summary>
    /// �洢Bingo�������ֵ�
    /// </summary>
    private Dictionary<string, BingoReward> DressRelieveRuin;

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        DressRelieveRuin = ThriveEarn.gameConfigData.bingoRewardData;
    }

    /// <summary>
    /// ��ȡBingo����
    /// </summary>
    /// <returns>Bingo����id</returns>
    private string CatFocusTycoon()
    {
        //��ȡ��Ȩ��
        float sumWeight = 0;
        foreach (BingoReward bingoReward in DressRelieveRuin.Values)
        {
            sumWeight += bingoReward.weight;
        }

        //��ȡ���ֵ
        float random = Random.Range(0, sumWeight);

        //�������ֵ��ȡ��������
        float weigths = 0;
        foreach (BingoReward bingoReward in DressRelieveRuin.Values)
        {
            weigths += bingoReward.weight;
            if (random < weigths)
            {
                return bingoReward.id;
            }
        }

        Debug.LogError("��ȡBingo��������ʧ��");
        return "";
    }

    /// <summary>
    /// ����Bingo����
    /// </summary>
    public void ElementFocusTycoon()
    {
        string bingoRewardid = CatFocusTycoon();
        if (bingoRewardid == "") return;
 
        //��Bingo��������
        GameObject bingoRewardPopup = UIMedical.CatPlethora().AvidUITroop(nameof(FocusTycoonHaunt));

        bingoRewardPopup.GetComponent<FocusTycoonHaunt>().Flue(DressRelieveRuin[bingoRewardid].type, DressRelieveRuin[bingoRewardid].number);
    }
}

/// <summary>
/// Bingo��������
/// </summary>
[System.Serializable]
public struct BingoReward
{
    public string id;    //bingo����id
    public string type;  //bingo��������
    public int number;   //bingo��������
    public int weight;    //bingo����Ȩ��
}