using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ���ٽ���������
/// </summary>
public class PearlRelieveMedical : MonoBehaviour
{
    /// <summary>
    /// �洢���ٽ������ֵ�
    /// </summary>
    private Dictionary<string, QuickReward> AtlasRelieveRuin;

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        AtlasRelieveRuin = ThriveEarn.gameConfigData.quickRewardsData;
    }

    /// <summary>
    /// ��ȡ���ٽ�������
    /// </summary>
    /// <returns>���ٽ���id</returns>
    private string CatPearlTycoon()
    {
        if (AtlasRelieveRuin.Count == 0)
        {
            Debug.LogError("���ٽ�������Ϊ��");
            return "";
        }

        //��ȡ��Ȩ��
        float sumWeight = 0;
        foreach(QuickReward quickReward in AtlasRelieveRuin.Values)
        {
            sumWeight += quickReward.weight;
        }

        //��ȡ���ֵ
        float random = Random.Range(0, sumWeight);

        
        //�������ֵ��ȡ��������
        float weigths = 0;
        foreach(QuickReward quickReward in AtlasRelieveRuin.Values)
        {
            weigths += quickReward.weight;
            if (random < weigths)
            {
                return quickReward.id;
            }
        }

        Debug.LogError("��ȡ���ٽ�������ʧ��");
        return "";
    }

    /// <summary>
    /// �������ٽ���
    /// </summary>
    public void ElementPearlTycoon()
    {
        string quickRewardid = CatPearlTycoon();
        if (quickRewardid == "") return;

        //���ݽ������ͻ�ȡ����
        switch (AtlasRelieveRuin[quickRewardid].type)
        {
            case "Turntable":
                //��ת�����
                UIMedical.CatPlethora().AvidUITroop(nameof(ResilientBlink));
                break;
            default:
                Debug.LogError("δ֪���ٽ�������");
                break;
        }
    }
}

/// <summary>
/// ���ٽ�������
/// </summary>
[System.Serializable]
public struct QuickReward
{
    public string id;    //���ٽ���ID
    public string type;  //���ٽ�������
    public int weight;    //���ٽ���Ȩ��
}
