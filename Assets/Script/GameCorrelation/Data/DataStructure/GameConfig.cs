using LitJson;
using UnityEngine;

/// <summary>
/// ��Ϸ���õ���������
/// </summary>
public class GameConfig
{
    public double showNoAdBtnTimeDelay;

    //��Ϸ��������
    public GameConfigData gameConfigData;
    //�ιο�����
    public AscribeEasyEarn scratchCardData;
    //�̳�����
    public StoreItemsData storeItemsData;
    //��������
    public LeakyEachWealth dailyTaskData;

    public static string ToJson()
    {
        GameConfig gameConfig = new GameConfig();
        gameConfig.gameConfigData = new GameConfigData();
        gameConfig.scratchCardData = new AscribeEasyEarn();
        gameConfig.storeItemsData = new StoreItemsData();
        gameConfig.dailyTaskData = new LeakyEachWealth();

        string json = JsonMapper.ToJson(gameConfig);
        return json;
    }
}
