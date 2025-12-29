using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreItemsData
{
    public List<StoreItemData> storeItems= new List<StoreItemData>
    {
        new StoreItemData{itemType = "CardBunch", number = 10, currencyType = "Free", price = 0},
        new StoreItemData{itemType = "CardBunch", number = 1, currencyType = "WatchAd", price = 0},
        new StoreItemData{itemType = "CardBunch", number = 3, currencyType = "Coins", price = 500},
        new StoreItemData{itemType = "CardBunch", number = 10, currencyType = "Coins", price = 1500},
        new StoreItemData{itemType = "CardBunch", number = 10, currencyType = "Monry", price = 50},
    };  //�̵���������б�
}

/// <summary>
/// �̵����
/// </summary>
public class StoreItemData
{
    public string itemType; //�������ͣ���Ƭ��)
    public int number;  //��������
    public string currencyType;  //��������
    public int price;  //�۸�
}
