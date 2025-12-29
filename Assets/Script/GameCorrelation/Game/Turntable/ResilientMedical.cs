using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ת�̹�����
/// </summary>
public class ResilientMedical : MonoBehaviour
{
    /// <summary>
    /// �洢ת�̽���������
    /// </summary>
    private Dictionary<string, TurntableReword> EmphasizeRelieve;
    /// <summary>
    /// �洢ת�̽�Ʒ���ʵ��ֵ�
    /// </summary>
    private Dictionary<string, TurntableMulti[]> EmphasizePestRuin;

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        //��ʼ������
        //�ҵ�����������Ӧ��TurntableMultiCard
        int GramRumen= ThriveEarn.cardCount;
        EmphasizeRelieve = ThriveEarn.gameConfigData.turntableRewardType[ThriveEarn.cardCount + "card"];

        //��ʼ��ת�̽�Ʒ����
        EmphasizePestRuin = ThriveEarn.gameConfigData.turntableMultiData;
    }

    /// <summary>
    /// ��ȡת�̽�������
    /// </summary>
    /// <returns>ת�̽���id</returns>
    private string CatResilientTo()
    {
        //��ȡ��Ȩ��
        float sumWeight = 0;
        foreach (TurntableReword turnTableReward in EmphasizeRelieve.Values)
        {
            sumWeight += turnTableReward.rewardWeight;
        }

        //��ȡ���ֵ
        float random = Random.Range(0, sumWeight);

        //�������ֵ��ȡ��������
        float weigths = 0;
        foreach (TurntableReword turnTableReward in EmphasizeRelieve.Values)
        {
            weigths += turnTableReward.rewardWeight;
            if (random < weigths)
            {
                return turnTableReward.rewardId;
            }
        }

        Debug.LogError("��ȡת�̽�������ʧ��");
        return "";
    }

    /// <summary>
    /// ��ȡת�̽�������
    /// </summary>
    /// <param name="rewardId">��������id</param>
    /// <returns>����</returns>
    private int CatResilientSlime(string rewardId)
    {
        //�������ͽ�����Ӧ�ı���ȡ��
        TurntableMulti[] turntableMulti = EmphasizePestRuin[rewardId];

        //��ȡ��Ȩ��
        float sumWeight = 0;
        foreach (TurntableMulti turnTableMulti in turntableMulti)
        {
            sumWeight += turnTableMulti.weight;
        }

        //��ȡ���ֵ
        float random = Random.Range(0, sumWeight);

        //�������ֵ��ȡ����
        float weigths = 0;
        foreach (TurntableMulti turnTableMag in turntableMulti)
        {
            weigths += turnTableMag.weight;
            if (random < weigths)
            {
                return (int)turnTableMag.multi;
            }
        }

        Debug.LogError("��ȡת�̽�������ʧ��");
        return -1;
    }

    /// <summary>
    /// ת�̽���
    /// </summary>
    /// <param name="rewardType">��������</param>
    /// <param name="rewardNumber">��������</param>
    /// <param name="rewardMulti">��������</param>
    public void ResilientTycoon(out string rewardType, out int rewardNumber, out int rewardMulti)
    {
        string turntableRewardId = CatResilientTo();    //��ȡ����id
        int turntableMulti = CatResilientSlime(EmphasizeRelieve[turntableRewardId].rewardType); //��ȡ��������
        rewardType = EmphasizeRelieve[turntableRewardId].rewardType;
        rewardNumber = EmphasizeRelieve[turntableRewardId].rewardNumber;
        rewardMulti = turntableMulti;
    }
}

/// <summary>
/// ת�̽�Ʒ�ṹ��
/// </summary>
[System.Serializable]
public struct TurntableReword
{
    public string rewardId;      //��Ʒid
    public string rewardType;     //��Ʒ����
    public int rewardNumber;      //��Ʒ����
    public int rewardWeight;    //��ƷȨ��
}

/// <summary>
/// �࿨�ƽ�Ʒ�ṹ��
/// </summary>
[System.Serializable]
public struct TurntableMultiCard
{
    public TurntableReword[] turntableRewords;  //ת�̽���
}

/// <summary>
/// ת�̽�Ʒ���ʽṹ��
/// </summary>
[System.Serializable]
public struct TurntableMulti
{
    public int multi;     //����
    public int weight;    //����Ȩ��
}