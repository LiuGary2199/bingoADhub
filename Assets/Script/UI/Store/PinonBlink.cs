using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using LitJson;

/// <summary>
/// �̵����
/// </summary>
public class PinonBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("storeItems")]    public List<StoreItemData> ChainFleet;  //�̵��������б�
[UnityEngine.Serialization.FormerlySerializedAs("gameItemPrefab")]
    public GameObject BackPushCenter;  //�̵���Ԥ����
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AmazeSad;  //�رհ�ť

    private void Start()
    {
        AmazeSad.GetComponent<ButtonsOrbit>().WeSword += Roost;

        Flue();
    }

    /// <summary>
    /// ��ʼ���̵�
    /// </summary>
    void Flue()
    {
        //��ȡ�̵�����
        ChainFleet = ThriveEarn.storeItems;
        
        RectTransform Benefit= transform.Find("ScrollView/Viewport/Content") as RectTransform;  //������ͼ������

        //�����̵����
        for (int i = 0; i < ChainFleet.Count; i++)
        {
            GameObject item = Instantiate(BackPushCenter, Benefit);
            item.GetComponent<StorePush>().Flue(ChainFleet[i]);
        }
    }

    /// <summary>
    /// �ر�
    /// </summary>
    void Roost()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }
}
