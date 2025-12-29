using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ��Ϸ���õ����ݽṹ
/// </summary>
public class GameConfigData
{
    /// <summary>
    /// һ�ſ�ƬFinish��Ҫ��ɵ�Bingo����
    /// </summary>
    public int cardFinishBingoCount = 4;

    /// <summary>
    /// һ����Ϸ�г��ֵ�Bingo�������
    /// </summary>
    public int ballCountInAGame = 27;

    /// <summary>
    /// ������Ϸ�����ͬʱ���ڵ�Bingo�������
    /// </summary>
    public int maxActiveBallCount = 5;

    /// <summary>
    /// Bingo��ĳ���ʱ��������λ��
    /// </summary>
    public double ballTimeIntervalForSeconds = 6;

    /// <summary>
    /// �ﵽ����Daub�ܻ��һ�ο��ٽ���
    /// �����������
    /// </summary>
    public int maxEnergyCounting = 5;

    /// <summary>
    /// 1�ſ�Ƭ������Ҫ��ɵ�Bingo����
    /// </summary>
    public int passGameNeedBingoCount_1card = 3;

    /// <summary>
    /// ���ſ�Ƭ������Ҫ��ɵ�Bingo����
    /// </summary>
    public int passGameNeedBingoCount_2card = 3;

    /// <summary>
    /// ���ſ�Ƭ������Ҫ��ɵ�Bingo����
    /// </summary>
    public int passGameNeedBingoCount_4card = 3;

    /// <summary>
    /// ��С��Slot����֮��
    /// </summary>
    public int minSlotsSum = 50;

    /// <summary>
    /// ����Slot����֮��
    /// </summary>
    public int maxSlotsSum = 100;

    /// <summary>
    /// 是否开启快速奖励10选项
    /// </summary>
    public string isQuickRewards10Percent = "false";

    /// <summary>
    /// ���ٽ�������
    /// </summary>
    public Dictionary<string, QuickReward> quickRewardsData = new Dictionary<string, QuickReward>
    {
        { "QuickReward_1", new QuickReward(){id = "QuickReward_1",type = "Turntable", weight = 1} },
    };

    /// <summary>
    /// Bingo��������
    /// </summary>
    public Dictionary<string, BingoReward> bingoRewardData = new Dictionary<string, BingoReward>
    {
        {"BingoReward_1", new BingoReward(){id = "BingoReward_1",type = "Coins", number = 1, weight = 1} },
        {"BingoReward_2", new BingoReward(){id = "BingoReward_2",type = "Diamonds", number = 1, weight = 1} },
        {"BingoReward_3", new BingoReward(){id = "BingoReward_3",type = "ScratchCard", number = 1, weight = 1} },
    };

    /// <summary>
    /// 1��2��4�ſ���ת�̽������ͺ�Ȩ��
    /// </summary>
    public Dictionary<string, Dictionary<string, TurntableReword>> turntableRewardType = new Dictionary<string, Dictionary<string, TurntableReword>>
    {
        {"1card", new Dictionary<string, TurntableReword>
            {
                { "TurntableReward_1", new TurntableReword(){rewardId = "TurntableReward_1", rewardType = "Coins", rewardNumber = 10, rewardWeight = 1} },
                { "TurntableReward_2", new TurntableReword(){rewardId = "TurntableReward_2", rewardType = "Diamonds", rewardNumber = 5, rewardWeight = 1} },
                { "TurntableReward_3", new TurntableReword(){rewardId = "TurntableReward_3", rewardType = "Daub", rewardNumber = 2, rewardWeight = 1} },
            }
        },
        {"2card", new Dictionary<string, TurntableReword>
            {
                { "TurntableReward_1", new TurntableReword(){rewardId = "TurntableReward_1", rewardType = "Coins", rewardNumber = 10, rewardWeight = 1} },
                { "TurntableReward_2", new TurntableReword(){rewardId = "TurntableReward_2", rewardType = "Diamonds", rewardNumber = 5, rewardWeight = 1} },
                { "TurntableReward_3",  new TurntableReword(){rewardId = "TurntableReward_3", rewardType = "Daub", rewardNumber = 2, rewardWeight = 1} },
            }
        },
        {"4card", new Dictionary<string, TurntableReword>
            {
                { "TurntableReward_1", new TurntableReword(){rewardId = "TurntableReward_1", rewardType = "Coins", rewardNumber = 10, rewardWeight = 1} },
                { "TurntableReward_2", new TurntableReword(){rewardId = "TurntableReward_2", rewardType = "Diamonds", rewardNumber = 5, rewardWeight = 1 } },
                { "TurntableReward_3", new TurntableReword(){rewardId = "TurntableReward_3", rewardType = "Daub", rewardNumber = 2, rewardWeight = 1} },
            }
        },
    };

    /// <summary>
    /// ת�̽����ı�����Ȩ��
    /// </summary>
    public Dictionary<string, TurntableMulti[]> turntableMultiData = new Dictionary<string, TurntableMulti[]>
    {
        { "Coins",
            new TurntableMulti[]
            {
                new TurntableMulti(){multi = 10, weight = 2},
                new TurntableMulti(){multi = 20, weight = 1},
            }
        },
        { "Diamonds",
            new TurntableMulti[]
            {
                new TurntableMulti(){multi = 2, weight = 1},
                new TurntableMulti(){multi = 1, weight = 2},
            }
        },
        { "Daub",
            new TurntableMulti[]
            {
                new TurntableMulti(){multi = 1, weight = 1},
            }
        },
    };

    /// <summary>
    /// ����������ӵ�Ȩ�أ��ٷֱ�
    /// ��0��Ԫ�� 1������ʱ����������ӵĸ���
    /// ��1��Ԫ�� 2������ʱ����������ӵĸ���
    /// ��2��Ԫ�� 4������ʱ����������ӵĸ���
    /// </summary>
    public int[] specialGridPercentage = new int[] { 25, 20, 15 };

    /// <summary>
    /// һ�ſ�Ƭ�����ſ�Ƭ�����ſ�Ƭ�ĸ����������Ȩ��
    /// ����Ϊ��ʯ����Һ͹ιο���Ȩ��
    /// </summary>
    public Dictionary<string,SpecialGridWeight> specialGridList = new Dictionary<string, SpecialGridWeight>
    {
        {"1card", new SpecialGridWeight() { diamondsWeight = 1, coinsWeight = 0, scratchCardWeight = 0 } },
        {"2card", new SpecialGridWeight() { diamondsWeight = 1, coinsWeight = 1, scratchCardWeight = 0 } },
        {"4card", new SpecialGridWeight() { diamondsWeight = 2, coinsWeight = 3, scratchCardWeight = 0 } }
    };

    /// <summary>
    /// ������ӽ���������
    /// </summary>
    public SpecialGridRewardData rewardsNumber = new SpecialGridRewardData()
    {
        diamondsRewardNumber = 1,
        coinsRewardNumber = 20,
        scratchCardRewardNumber = 1,
    };

    /// <summary>
    /// �����е�Bingo������
    /// </summary>
    public Dictionary<string, int> minNumberInBalls = new Dictionary<string, int>
    {
        {"1ball", 20},
        {"2ball", 23},
        {"4ball", 27},
    };

    /// <summary>
    /// �ϻ������ʼ�Ȩ��
    /// </summary>
    public Dictionary<string, SlotsMultiplier> slotsMultipliers = new Dictionary<string, SlotsMultiplier>
    {
        { "SlotsMultiplier_1", new SlotsMultiplier(){id = "SlotMultiplier_1", multi = 1, weight = 3} },
        { "SlotsMultiplier_2", new SlotsMultiplier(){id = "SlotMultiplier_2", multi = 2, weight = 2} },
        { "SlotsMultiplier_3", new SlotsMultiplier(){id = "SlotMultiplier_3", multi = 3, weight = 1} },
    };
}

/// <summary>
/// ������ӵĽ����Ľṹ��
/// �ֱ�Ϊ��ʯ����ҡ��ιο���Ȩ��
/// </summary>
public class SpecialGridWeight
{
    public int diamondsWeight;
    public int coinsWeight;
    public int scratchCardWeight;
}

/// <summary>
/// ����������ʱ����������
/// </summary>
public class SpecialGridRewardData
{
    public int diamondsRewardNumber;
    public int coinsRewardNumber;
    public int scratchCardRewardNumber;
}

