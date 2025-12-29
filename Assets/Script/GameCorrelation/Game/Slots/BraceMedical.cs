using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

/// <summary>
/// �ϻ���������
/// </summary>
public class BraceMedical : ExpoImbalance<BraceMedical>
{
    /// <summary>
    /// �Ƿ��Ѿ���ʼ��
    /// </summary>
    private bool MyFlue= false;

    private int GarAttach;  //�ϻ�������ֵ���������֮�͵���Сֵ
    private int AgeAttach;  //�ϻ�������ֵ���������֮�͵����ֵ

    private Dictionary<string, SlotsMultiplier> JadeRespiration;  //�ϻ�������

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        GarAttach = ThriveEarn.gameConfigData.minSlotsSum;
        AgeAttach = ThriveEarn.gameConfigData.maxSlotsSum;
        JadeRespiration = ThriveEarn.gameConfigData.slotsMultipliers;
        MyFlue = true;
    }

    /// <summary>
    /// �õ��ϻ�������������
    /// </summary>
    /// <param name="number">��������֮��</param>
    /// <returns>��������</returns>
    public int[] CatLung(out int sum)
    {
        //���û�г�ʼ�������ʼ��
        if (!MyFlue)
        {
            Flue();
        }

        sum = Random.Range(GarAttach, AgeAttach + 1);

        int[] slot = new int[3];
        sum = EasyUtility.SaturateToxic(sum);


        //��sum�ֽ�Ϊ3������
        int tempSum = sum;
        slot[0] = sum / 3 + Random.Range(-sum / 9, sum / 9);
        tempSum -= slot[0];
        slot[1] = sum / 3 + Random.Range(-sum / 9, sum / 9);
        tempSum -= slot[1];
        slot[2] = tempSum;

        return slot;
    }

    /// <summary>
    /// �õ��ϻ����ı���
    /// </summary>
    /// <returns></returns>
    public int CatLungEmigration()
    {
        //���û�г�ʼ�������ʼ��
        if (!MyFlue)
        {
            Flue();
        }

        //�õ�����ȫ����Ȩ��֮��
        int weightSum = 0;
        foreach (var item in JadeRespiration.Values)
        {
            weightSum += item.weight;
        }

        //����õ�һ��Ȩ��
        int randomWeight = Random.Range(1, weightSum + 1);

        //�������ʣ��õ����Ȩ�ض�Ӧ�ı���
        int Spiky= 1;
        foreach (var item in JadeRespiration.Values)
        {
            if (randomWeight <= item.weight)
            {
                Spiky = item.multi;
                break;
            }
            else
            {
                randomWeight -= item.weight;
            }
        }

        return Spiky;
    }
}

/// <summary>
/// �ϻ�������
/// </summary>
public struct SlotsMultiplier
{
    public string id;   //�ϻ�������id
    public int multi;  //�ϻ�������
    public int weight;      //�ϻ�������Ȩ��
}
