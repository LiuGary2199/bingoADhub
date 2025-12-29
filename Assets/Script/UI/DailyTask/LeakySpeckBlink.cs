using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ÿ���������
/// </summary>
public class LeakySpeckBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AmazeSad; //�رհ�ť
[UnityEngine.Serialization.FormerlySerializedAs("taskItemPrefab")]    public GameObject LinePushCenter; //ÿ��������Ԥ����

    private Transform Benefit;  //ÿ����������õ�����

    List<DailyTask> Valve= null;   //ÿ�������б�

    void Start()
    {
        Benefit = transform.Find("ScrollView").GetComponent<ScrollRect>().content;
        AmazeSad.GetComponent<ButtonsOrbit>().WeSword += () => { UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name); };
        AvidLeakySpeck();   //��ʾÿ������

    }

    void OnEnable()
    {
        if (Valve != null)
        {
            BubbleEachItem();
        }
    }

    /// <summary>
    /// ��ʾÿ������
    /// </summary>
    public void AvidLeakySpeck()
    {
        Valve = SpeckMedical.CatPlethora().CatLeakySpeck();
        foreach (var task in Valve)
        {
            GameObject item = Instantiate(LinePushCenter, Benefit);
            item.GetComponent<LeakyEachPush>().Flue(task);
        }
    }

    /// <summary>
    /// ����������ʾ
    /// </summary>
    public void BubbleEachItem()
    {
        Debug.Log("ˢ����ʾ");
        foreach (Transform child in Benefit)
        {
            child.GetComponent<LeakyEachPush>().BubbleAvid();
        }
    }
}
