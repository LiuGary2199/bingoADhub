using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Bingo������ݲ�
/// </summary>
[Serializable]
public class FocusIncaStore:Imbalance<FocusIncaStore>
{
    private int AgeIncaRumen;   //������Ϸ���ۼƳ��ֵ�Bingo�������
    private int AgeActiveIncaRumen;     //������Ϸ���ͬʱ���ڵ�Bingo�������

    private List<int> IrishAttach;  //ȫ����������Bingo������֣�Ϊ1��75��ȫ������
    private List<int> GramNumbers;    //���п�Ƭ�ϵ����֣��������ɱ��׿�Ƭ��

    private List<int> AkinEasyAttach;   //������Ϸ�����֣�����Ǳ��ֻ���ֵ�Bingo��
    private int AkinIncaBoule;      //����λ�ڵڼ���Bingo��

    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        //������ʼֵ
        IrishAttach = new List<int>();
        for (int i = 1; i <= 75; i++)
        {
            IrishAttach.Add(i);
        }
        AkinIncaBoule = -1;

        //��ʼ������
        AgeIncaRumen = ThriveEarn.gameConfigData.ballCountInAGame;
        AgeActiveIncaRumen = ThriveEarn.gameConfigData.maxActiveBallCount + 1;
    }

    /// <summary>
    /// ���ÿ�Ƭ����
    /// �����еĿ�Ƭ�ϵ����ֶ����������������ɱ�����Ϸ������
    /// </summary>
    /// <param name="cardNumbers">һ�ſ�Ƭ�ϵ���������</param>
    public void BetEasyAcademy(List<int> cardNumbers)
    {
        this.GramNumbers = cardNumbers;

        //��ȡ������Ϸ������
        AkinEasyAttach = CatEasyAcademy();

        //������Ϣ��֪ͨ�����Ѿ�׼���ã����Կ�������FocusInca��ѭ����
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.EasyEarn_Viewer);
    }

    /// <summary>
    /// ��ȡ������Ϸ������
    /// </summary>
    /// <returns></returns>
    private List<int> CatEasyAcademy()
    {
        List<int> gameNumbers = new List<int>();
        int Lover;
        switch (ThriveEarn.cardCount)
        {
            case 1:
                Lover = ThriveEarn.gameConfigData.minNumberInBalls["1ball"];
                break;
            case 2:
                Lover = ThriveEarn.gameConfigData.minNumberInBalls["2ball"];
                break;
            case 4:
                Lover = ThriveEarn.gameConfigData.minNumberInBalls["4ball"];
                break;
            default:
                Debug.LogError("��Ƭ��������");
                Lover = 0;
                break;
        }

        Lover = Lover > GramNumbers.Count ? GramNumbers.Count : Lover;  //��ָֹ��27������ʵ������ֻ��һ�ſ�25�������±��������

        //�ѱ��׵�����ѡ����
        for (int i = 0; i < Lover; i++)
        {
            int index = UnityEngine.Random.Range(0, GramNumbers.Count);
            gameNumbers.Add(GramNumbers[index]);
            IrishAttach.Remove(GramNumbers[index]);
            GramNumbers.RemoveAt(index);
        }
        //��ʣ����������ѡ����
        for (int i = 0; i < AgeIncaRumen - Lover; i++)
        {
            int index = UnityEngine.Random.Range(0, IrishAttach.Count);
            gameNumbers.Add(IrishAttach[index]);
            IrishAttach.RemoveAt(index);
        }

        //����˳��
        return gameNumbers.OrderBy(x => Guid.NewGuid()).ToList();
    }

    /// <summary>
    /// �����һ���������
    /// </summary>
    /// <returns>��һ���������</returns>
    public int CatPipeInca()
    {
        AkinIncaBoule++;
        return AkinEasyAttach[AkinIncaBoule];
    }

    /// <summary>
    /// ��ȡ����Bingo�������б�
    /// </summary>
    /// <returns></returns>
    public List<int> CatFocusKnead()
    {
        List<int> activeBallsNumber = new List<int>();
        for(int i = AkinIncaBoule; i > AkinIncaBoule-AgeActiveIncaRumen; i--)
        {
            if (i < 0) break;
            activeBallsNumber.Add(AkinEasyAttach[i]);
        }

        return activeBallsNumber;
    }

    /// <summary>
    /// ��Ϸ�Ƿ����
    /// ���Ѿ�ȫ������
    /// </summary>
    /// <returns></returns>
    public bool MyEasyBath()
    {
        return AkinIncaBoule + 1 >= AgeIncaRumen;
    }

    /// <summary>
    /// ���Ӽ�����
    /// </summary>
    /// <param name="count"></param>
    public void MudFeeIncaRumen(int count)
    {
        if(count > GramNumbers.Count) count = GramNumbers.Count;

        AgeIncaRumen += count;

        //������ɼ�����
        List<int> gameNumbers = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int index = UnityEngine.Random.Range(0, GramNumbers.Count);
            gameNumbers.Add(GramNumbers[index]);
            Debug.Log("������" + GramNumbers[index]);
            GramNumbers.RemoveAt(index);
        }

        AkinEasyAttach.AddRange(gameNumbers);
    }

    /// <summary>
    /// �õ�ʣ���������
    /// </summary>
    /// <returns></returns>
    public int CatBiographyKnead()
    {
        return AgeIncaRumen - AkinIncaBoule - 1;
    }

    /// <summary>
    /// �����ʱ�������ֱ��Ϊ�ѱ�ʹ��
    /// </summary>
    /// <param name="number"></param>
    public void Stop(int number)
    {
        if (GramNumbers.Contains(number))
        {
            GramNumbers.Remove(number);
        }
    }
}
