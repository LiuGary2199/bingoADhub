using System.Collections.Generic;

/// <summary>
/// �ιο����õ����ݽṹ
/// </summary>
public class AscribeEasyEarn
{
    /// <summary>
    /// �ιο���ౣ�����
    /// </summary>
    public int maxCount = 100;

    public Dictionary<string, ScratchCardReward> scratchCardRewards = new Dictionary<string, ScratchCardReward>()
    {
        { "ScratchCardRewards_1", new ScratchCardReward() { id = "ScratchCardRewards_1", type = "None", count = 0, weight = 5 } },
        { "ScratchCardRewards_2", new ScratchCardReward() { id = "ScratchCardRewards_2", type = "Diamonds", count = 1, weight = 1 } },
        { "ScratchCardRewards_3", new ScratchCardReward() { id = "ScratchCardRewards_3", type = "BingoCard", count = 2, weight = 1 } },
        { "ScratchCardRewards_4", new ScratchCardReward() { id = "ScratchCardRewards_4", type = "Coins", count = 10, weight = 3 } },
    };
}
