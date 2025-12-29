using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// ���������
/// </summary>
public class SpeckMedical : Imbalance<SpeckMedical>
{
    private List<DailyTask> Valve = null;   //ÿ�������б�

    /// <summary>
    /// ��ȡ���������
    /// </summary>
    private string CatBoilChip()
    {
        string currDate = ChipMimetic.BoilRookOutlet();
        return currDate;
    }

    /// <summary>
    /// ��ȡÿ������
    /// </summary>
    public List<DailyTask> CatLeakySpeck()
    {
        //��ȡ���������
        string currDate = CatBoilChip();
        if (Valve == null)
        {
            //�����Ƿ��ǵ�һ�δ���Ϸ
            bool isFirstOpen = PortEarnMedical.CatRavine("IsFirstOpenForTasks") != currDate;
            if (isFirstOpen)
            {
                //����ǵ�һ�δ���Ϸ���򴴽�ÿ������
                Valve = FightLeakySpeck();

                PortEarnMedical.BetRavine("IsFirstOpenForTasks", currDate);
            }
            //������ǵ�һ�δ���Ϸ����Ӵ洢�������ж�ȡÿ����������
            else
            {
                Valve = YelpLeakySpeckEarn();
            }
        }

        return Valve;
    }

    /// <summary>
    /// ��ɼ�������
    /// </summary>
    /// <param name="eTask">��ɵ���������</param>
    /// <returns>���������Ƿ�ȫ�����</returns>
    public bool CapAPush(string eTask, int count = 1)
    {
        //�ڽ�����������ҵ���Ե�����
        List<DailyTask> Valve = CatLeakySpeck();
        for (int i = 0; i < Valve.Count; i++)
        {
            if (Valve[i].taskType == eTask)
            {
                Valve[i].finishCount += count; //�����������
                PortSpeck(Valve);

                //�ж���������Ƿ�ȫ�����
                if (Valve[i].finishCount >= Valve[i].taskCount)
                {
                    return true;
                }

                return false;
            }
        }
        return false;
    }

    /// <summary>
    /// ��ȡ����
    /// </summary>
    public bool SolidlyTycoon(string eTask, Transform startTrans)
    {
        //�ڽ�����������ҵ���Ե�����
        List<DailyTask> Valve = CatLeakySpeck();
        foreach(var dailyTask in Valve)
        {
            Debug.Log("QQ" + dailyTask.rewardType);
        }

        HomeBlink homePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(HomeBlink)).GetComponent<HomeBlink>();  //������
        for (int i = 0; i < Valve.Count; i++)
        {
            if (Valve[i].taskType == eTask)
            {
                if (Valve[i].isReceive)
                {
                    Debug.Log("�����Ѿ���ȡ���ˣ������ظ���ȡ��");
                    return false;
                }
                else if (Valve[i].finishCount >= Valve[i].taskCount)
                {
                    //������ȡ����
                    Debug.Log(Valve[i].rewardType + " AA");
                    switch (Valve[i].rewardType)
                    {
                        
                        //��������Ϊ���ʱ
                        case "Coins":
                            ContendEarn.CatPlethora().Harsh += Valve[i].rewardCount;
                            Valve[i].isReceive = true;  //����ȡ����
                            TallCouldFungal.CatPlethora().WaveCould("1005", eTask, "Coins");  //������ȡ�����¼�
                            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetCoin);  //��Ч
                            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                            //���Ž�ҷ���
                            //GameObject coinsFly = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", homePanel.BouleCenter);
                            //coinsFly.transform.SetParent(startTrans.parent, false);
                            //coinsFly.transform.localScale = Vector3.one;
                            //coinsFly.transform.position = startTrans.position;
                            //coinsFly.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = homePanel.CatVaryCap().position;
                            //coinsFly.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                            //Debug.Log("�������" + Valve[i].rewardCount + "����ȡ��");
                            break;
                        //��������Ϊ��ʯʱ
                        case "Diamonds":
                            ContendEarn.CatPlethora().Saturate += Valve[i].rewardCount;
                            Valve[i].isReceive = true;  //����ȡ����
                            TallCouldFungal.CatPlethora().WaveCould("1005", eTask, "Diamonds");  //������ȡ�����¼�
                            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetDiamond);  //��Ч
                            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                            //������ʯ����
                            //GameObject AlphabetLow = EasyOrangeSack.CatPlethora().CatEon("FlyDiamonds", homePanel.AlphabetCenter);
                            //AlphabetLow.transform.SetParent(startTrans.parent, false);
                            //AlphabetLow.transform.localScale = Vector3.one;
                            //AlphabetLow.transform.position = startTrans.position;
                            //AlphabetLow.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = homePanel.CatMisdeedCap().position;
                            //AlphabetLow.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                            CashOutManager.CatPlethora().AddMoney(Valve[i].rewardCount);    //�����ֽ�
                            //Debug.Log("������ʯ" + Valve[i].rewardCount + "����ȡ��");
                            break;
                        //��������Ϊ�ιο�ʱ
                        case "BingoCard":
                            ContendEarn.CatPlethora().AscribeEasy += Valve[i].rewardCount;
                            TallCouldFungal.CatPlethora().WaveCould("1005", eTask, "BingoCard");  //������ȡ�����¼�
                            Valve[i].isReceive = true;  //����ȡ����
                            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetBingoCard);  //��Ч
                            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                            Debug.Log("����Bingo��" + Valve[i].rewardCount + "����ȡ��");
                            break;
                        default:
                            break;
                    }
                    PortSpeck(Valve);
                    return true;
                }
                else
                {
                    Debug.Log("����δ��ɣ��޷���ȡ������");
                    return false;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// �Ӵ洢�������ж�ȡÿ����������
    /// </summary>
    /// <returns>ÿ����������</returns>
    private List<DailyTask> YelpLeakySpeckEarn()
    {
        List<DailyTask> Valve = new List<DailyTask>();
        string Net = "DailyTasks";

        for (int i = 0; i < ThriveEarn.dailyTaskConfigs.dailyTasksCount; i++)
        {
            DailyTask DailyTask = new DailyTask();
            DailyTask.taskType = PortEarnMedical.CatRavine(Net + "TaskType" + i);
            DailyTask.taskCount = PortEarnMedical.CatLow(Net + "TaskCount" + i);
            DailyTask.finishCount = PortEarnMedical.CatLow(Net + "FinishCount" + i);
            DailyTask.rewardType = PortEarnMedical.CatRavine(Net + "RewardType" + i);
            DailyTask.rewardCount = PortEarnMedical.CatLow(Net + "RewardCount" + i);
            DailyTask.isReceive = PortEarnMedical.CatYean(Net + "IsReceive" + i);
            Valve.Add(DailyTask);
        }
        return Valve;
    }

    /// <summary>
    /// ����ÿ������
    /// </summary>
    /// <returns></returns>
    private List<DailyTask> FightLeakySpeck()
    {
        //����ÿ������
        List<DailyTask> Valve = new List<DailyTask>();
        foreach (var dailyTasksNumber in ThriveEarn.dailyTaskConfigs.dailyTasksNumber)
        {
            DailyTask dailyTask = new DailyTask();
            dailyTask.taskType = dailyTasksNumber.Key; //��������
            dailyTask.taskCount = UnityEngine.Random.Range(dailyTasksNumber.Value.minDailyTasksCount, dailyTasksNumber.Value.maxDailyTasksCount + 1);   //Ŀ������
            dailyTask.finishCount = 0;  //�������
            dailyTask.rewardType = CatTycoonZone();   //��������
            int GarTycoonRumen, AgeTycoonRumen;
            CatFeeAgeRedTycoonRumen(dailyTask.rewardType, out GarTycoonRumen, out AgeTycoonRumen);
            dailyTask.rewardCount = UnityEngine.Random.Range(GarTycoonRumen, AgeTycoonRumen + 1);  //��������
            dailyTask.isReceive = false;  //�����Ƿ���ȡ

            Valve.Add(dailyTask);
        }
        PortSpeck(Valve);

        return Valve;
    }

    /// <summary>
    /// ��ȡ��������
    /// </summary>
    /// <returns></returns>
    private string CatTycoonZone()
    {
        //�õ�sumֵ
        int sum = 0;
        foreach (var item in ThriveEarn.dailyTaskConfigs.dailyTasksRewardType)
        {
            sum += item.Value.weight;
        }
        //���һ������
        int index = UnityEngine.Random.Range(0, sum);
        //���������õ���������
        int tempSum = 0;
        foreach (var item in ThriveEarn.dailyTaskConfigs.dailyTasksRewardType)
        {
            tempSum += item.Value.weight;
            if (tempSum > index)
            {
                return item.Key;
            }
        }

        Debug.LogError("����Ľ������ͣ�");
        return "";
    }

    /// <summary>
    /// �洢��������
    /// </summary>
    /// <returns></returns>
    private void PortSpeck(List<DailyTask> tasks)
    {
        string Net = "DailyTasks";
        for (int i = 0; i < tasks.Count; i++)
        {
            PortEarnMedical.BetRavine(Net + "TaskType" + i, tasks[i].taskType);
            PortEarnMedical.BetLow(Net + "TaskCount" + i, tasks[i].taskCount);
            PortEarnMedical.BetLow(Net + "FinishCount" + i, tasks[i].finishCount);
            PortEarnMedical.BetRavine(Net + "RewardType" + i, tasks[i].rewardType);
            PortEarnMedical.BetLow(Net + "RewardCount" + i, tasks[i].rewardCount);
            PortEarnMedical.BetYean(Net + "IsReceive" + i, tasks[i].isReceive);
        }
    }

    /// <summary>
    /// ��ȡ�������������ֵ����Сֵ
    /// </summary>
    /// <param name="rewardType">��������</param>
    /// <param name="minRewardCount">��С������</param>
    /// <param name="maxRewardCount">�������</param>
    private void CatFeeAgeRedTycoonRumen(string rewardType, out int minRewardCount, out int maxRewardCount)
    {
        minRewardCount = ThriveEarn.dailyTaskConfigs.dailyTasksRewardType[rewardType].minRewardCount;
        maxRewardCount = ThriveEarn.dailyTaskConfigs.dailyTasksRewardType[rewardType].maxRewardCount;
    }
}

/// <summary>
/// ��������
/// </summary>
public enum ETaskType
{
    //���N����Ƭ
    PlayCards = 0,
    //���N��Bingo
    FinishBingos = 1,
    //�ۿ�N�����
    WatchAds = 2
}

/// <summary>
/// ÿ������
/// </summary>
public class DailyTask
{
    //��������
    public string taskType;
    //Ŀ������
    public int taskCount;
    //�Ѿ��������
    public int finishCount;
    //��������
    public string rewardType;
    //��������
    public int rewardCount;
    //������Ƿ��Ѿ���ȡ
    public bool isReceive;
}