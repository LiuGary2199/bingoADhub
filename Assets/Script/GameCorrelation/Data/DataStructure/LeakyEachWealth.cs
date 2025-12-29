using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ��������
/// </summary>
public class LeakyEachWealth
{
    /// <summary>
    /// ��������
    /// </summary>
    public int dailyTasksCount = 3;

    /// <summary>
    /// ����������
    /// </summary>
    public Dictionary<string, DailyTaskRewardConfig> dailyTasksRewardType = new Dictionary<string, DailyTaskRewardConfig>()
    {
        {"Coins", new DailyTaskRewardConfig() {rewardType = "Coins", minRewardCount = 10, maxRewardCount = 20, weight = 1}},
        {"Diamonds", new DailyTaskRewardConfig() {rewardType = "Diamonds", minRewardCount = 5, maxRewardCount = 10, weight = 1}},
        {"BingoCard", new DailyTaskRewardConfig() {rewardType = "BingoCard", minRewardCount = 1, maxRewardCount = 3, weight = 1}},
    };

    /// <summary>
    /// ������������
    /// </summary>
    public Dictionary<string, DailyTaskNumberConfig> dailyTasksNumber = new Dictionary<string, DailyTaskNumberConfig>()
    {
        {"PlayCards", new DailyTaskNumberConfig() {minDailyTasksCount = 1, maxDailyTasksCount = 3}},
        {"FinishBingos", new DailyTaskNumberConfig() {minDailyTasksCount = 2, maxDailyTasksCount = 5}},
        {"WatchAds", new DailyTaskNumberConfig() {minDailyTasksCount = 1, maxDailyTasksCount = 3}},
    };
}

/// <summary>
/// ��������
/// </summary>
public class DailyTaskRewardConfig
{
    /// <summary>
    /// ��������
    /// </summary>
    public string rewardType;
    /// <summary>
    /// ���ٽ�������
    /// </summary>
    public int minRewardCount;
    /// <summary>
    /// ���������
    /// </summary>
    public int maxRewardCount;
    /// <summary>
    /// Ȩ��
    /// </summary>
    public int weight;
}

/// <summary>
/// ������������
/// </summary>
public class DailyTaskNumberConfig
{
    /// <summary>
    /// ��С��������
    /// </summary>
    public int minDailyTasksCount;
    /// <summary>
    /// �����������
    /// </summary>
    public int maxDailyTasksCount;
}
