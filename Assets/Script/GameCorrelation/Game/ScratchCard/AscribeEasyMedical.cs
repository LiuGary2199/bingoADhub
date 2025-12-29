using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// �ιο�������
/// </summary>
public class AscribeEasyMedical : Imbalance<AscribeEasyMedical>
{
    private int AgeRumen;    //���ιο�����

    private bool MyFlue= false;   //�Ƿ��ʼ��
    /// <summary>
    /// �ιο������ֵ�
    /// </summary>
    private Dictionary<string, ScratchCardReward> StepperEasyRelieveArc;
    /// <summary>
    /// ��ʼ��
    /// </summary>
    private void Flue()
    {
        AgeRumen = ThriveEarn.scratchCardData.maxCount; //��ȫ�������л�ȡ���ιο�����
        StepperEasyRelieveArc = ThriveEarn.scratchCardData.scratchCardRewards;  //��ȫ�������л�ȡ�ιο������ֵ�
        foreach (string key in StepperEasyRelieveArc.Keys)
        {
            Debug.Log("StepperEasyRelieveArc:" + key + "  " + StepperEasyRelieveArc[key].type + "  " + StepperEasyRelieveArc[key].count + "  " + StepperEasyRelieveArc[key].weight);
        }
    }

    /// <summary>
    /// ��ȡ����ιο�����
    /// </summary>
    /// <returns>�ιο�������ID</returns>
    private string CatWhenceTycoon()
    {
        //��ȡ��Ȩ��
        float sumWeight = 0;
        foreach (ScratchCardReward scratchCardReward in StepperEasyRelieveArc.Values)
        {
            sumWeight += scratchCardReward.weight;
        }
        Debug.Log("��Ȩ�أ�" + sumWeight);

        //��ȡ���ֵ
        float random = UnityEngine.Random.Range(0, sumWeight);

        //�������ֵ��ȡ��������
        float weigths = 0;
        foreach (ScratchCardReward scratchCardReward in StepperEasyRelieveArc.Values)
        {
            weigths += scratchCardReward.weight;
            if (random < weigths)
            {
                return scratchCardReward.id;
            }
        }

        Debug.LogError("��ȡ�ιο���������ʧ��");
        return "";
    }

    /// <summary>
    /// ��ȡ�ιο�9��ͼ������
    /// �н�������Ϊ���ţ��������͸�����
    /// </summary>
    /// <param name="type">��������</param>
    /// <param name="count">��������</param>
    /// <returns>�ιο�������������</returns>
    public string[] CatTycoonUnify(out string type, out int count)
    {
        //û��ʼ���ͳ�ʼ��һ��
        if (!MyFlue)
        {
            Flue();
            MyFlue = true;
        }

        string rewradId = CatWhenceTycoon();

        type = StepperEasyRelieveArc[rewradId].type;    //��������
        Debug.Log("奖励类型" + type + " 奖励数量" + StepperEasyRelieveArc[rewradId].count);
        if(type == "Diamonds")
        {
            count = EasyUtility.SaturateToxic(StepperEasyRelieveArc[rewradId].count);  //��������
        }
        else
        {
            count = StepperEasyRelieveArc[rewradId].count;  //��������
        }
        
        string[] types = new string[9];
        //ÿ�����ͷ�������ͼ��
        types[0] = "None";
        types[1] = "None";
        types[2] = "Diamonds";
        types[3] = "Diamonds";
        types[4] = "BingoCard";
        types[5] = "BingoCard";
        types[6] = "Coins";
        types[7] = "Coins";
        types[8] = StepperEasyRelieveArc[rewradId].type;  //�н�������

        //����˳��
        return types.OrderBy(x => Guid.NewGuid()).ToArray();
    }
}

/// <summary>
/// �ιο�����
/// </summary>
[System.Serializable]
public struct ScratchCardReward
{
    public string id;    //�ιο�����ID
    public string type;  //�ιο���������
    public int count;    //�ιο���������
    public int weight;    //�ιο�����Ȩ��
}