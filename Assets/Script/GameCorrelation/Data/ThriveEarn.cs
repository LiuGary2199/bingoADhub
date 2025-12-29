using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ȫ������
/// </summary>
public class ThriveEarn
{
    /// <summary>
    /// ������Ϸ�Ŀ�Ƭ����
    /// </summary>
    public static int cardCount= 1;

    /// <summary>
    /// ���ſ�Ƭ��λ��
    /// </summary>
    public static Vector2 singleCardPos= new Vector2(-1.68f, -0.805f);

    /// <summary>
    /// ���ſ�Ƭ��λ��
    /// </summary>
    public static Vector2[] doubleCardPos= new Vector2[] 
    { 
        new Vector2(-1.68f, 2.83f),
        new Vector2(-1.68f, -4.44f),
    };

    /// <summary>
    /// ���ſ�Ƭ��λ��
    /// </summary>
    public static Vector2[] fourCardPos= new Vector2[]
    {
        new Vector2(-1.68f, 2.83f),
        new Vector2(-1.68f, -4.44f),
        new Vector2(9.12f, 2.83f),
        new Vector2(9.12f, -4.44f),
    };

    public static double showNoAdBtnTimeDelay;  //不看广告的按钮延迟弹出时间

    /// <summary>
    /// ��Ϸ��������
    /// </summary>
    public static GameConfigData gameConfigData;

    /// <summary>
    /// �ιο�����
    /// </summary>
    public static AscribeEasyEarn scratchCardData;

    /// <summary>
    /// �̵��������
    /// </summary>
    public static List<StoreItemData> storeItems;

    /// <summary>
    /// ÿ��������������
    /// </summary>
    public static LeakyEachWealth dailyTaskConfigs;
}
