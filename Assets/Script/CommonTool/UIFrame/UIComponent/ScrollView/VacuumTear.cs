/**
 * 
 * 支持上下滑动的scroll view
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class VacuumTear : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("itemCell")]    //预支单体
    public VacuumTearPush VestBury;
[UnityEngine.Serialization.FormerlySerializedAs("scrollRect")]    //scrollview
    public ScrollRect LonelyBarn;
[UnityEngine.Serialization.FormerlySerializedAs("content")]
    //content
    public RectTransform Benefit;
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    //间隔
    public float Destroy= 10;
[UnityEngine.Serialization.FormerlySerializedAs("totalWidth")]    //总的宽
    public float SolidJules;
[UnityEngine.Serialization.FormerlySerializedAs("totalHeight")]    //总的高
    public float SolidSafely;
[UnityEngine.Serialization.FormerlySerializedAs("visibleCount")]    //可见的数量
    public int DiagramRumen;
[UnityEngine.Serialization.FormerlySerializedAs("isClac")]    //初始数据完成是否检测计算
    public bool MyTown= false;
[UnityEngine.Serialization.FormerlySerializedAs("startIndex")]    //开始的索引
    public int IndexBoule;
[UnityEngine.Serialization.FormerlySerializedAs("lastIndex")]    //结尾的索引
    public int OnceBoule;
[UnityEngine.Serialization.FormerlySerializedAs("itemHeight")]    //item的高
    public float VestSafely= 50;
[UnityEngine.Serialization.FormerlySerializedAs("itemList")]
    //缓存的itemlist
    public List<VacuumTearPush> VestItem;
[UnityEngine.Serialization.FormerlySerializedAs("visibleList")]    //可见的itemList
    public List<VacuumTearPush> DiagramItem;
[UnityEngine.Serialization.FormerlySerializedAs("allList")]    //总共的dataList
    public List<int> allItem;

    void Start()
    {
        SolidSafely = this.GetComponent<RectTransform>().sizeDelta.y;
        SolidJules = this.GetComponent<RectTransform>().sizeDelta.x;
        Benefit = LonelyBarn.content;
        FlueEarn();

    }
    //初始化
    public void FlueEarn()
    {
        DiagramRumen = Mathf.CeilToInt(SolidSafely / GramSafely) + 1;
        for (int i = 0; i < DiagramRumen; i++)
        {
            this.MudPush();
        }
        IndexBoule = 0;
        OnceBoule = 0;
        List<int> numberList = new List<int>();
        //数据长度
        int dataLength = 20;
        for (int i = 0; i < dataLength; i++)
        {
            numberList.Add(i);
        }
        BetEarn(numberList);
    }
    //设置数据
    void BetEarn(List<int> list)
    {
        allItem = list;
        IndexBoule = 0;
        if (EarnRumen <= DiagramRumen)
        {
            OnceBoule = EarnRumen;
        }
        else
        {
            OnceBoule = DiagramRumen - 1;
        }
        //Debug.Log("ooooooooo"+lastIndex);
        for (int i = IndexBoule; i < OnceBoule; i++)
        {
            VacuumTearPush obj = RotPush();
            if (obj == null)
            {
                Debug.Log("获取item为空");
            }
            else
            {
                obj.gameObject.name = i.ToString();

                obj.gameObject.SetActive(true);
                obj.transform.localPosition = new Vector3(0, -i * GramSafely, 0);
                DiagramItem.Add(obj);
                BubblePush(i, obj);
            }

        }
        Benefit.sizeDelta = new Vector2(SolidJules, EarnRumen * GramSafely - Destroy);
        MyTown = true;
    }
    //更新item
    public void BubblePush(int index, VacuumTearPush obj)
    {
        int d = allItem[index];
        string str = d.ToString();
        obj.name = str;
        //更新数据 todo
    }
    //从itemlist中取出item
    public VacuumTearPush RotPush()
    {
        VacuumTearPush obj = null;
        if (VestItem.Count > 0)
        {
            obj = VestItem[0];
            obj.gameObject.SetActive(true);
            VestItem.RemoveAt(0);
        }
        else
        {
            Debug.Log("从缓存中取出的是空");
        }
        return obj;
    }
    //item进入itemlist
    public void ChewPush(VacuumTearPush obj)
    {
        VestItem.Add(obj);
        obj.gameObject.SetActive(false);
    }
    public int EarnRumen    {
        get
        {
            return allItem.Count;
        }
    }
    //每一行的高
    public float GramSafely    {
        get
        {
            return VestSafely + Destroy;
        }
    }
    //添加item到缓存列表中
    public void MudPush()
    {
        GameObject obj = Instantiate(VestBury.gameObject);
        obj.transform.SetParent(Benefit);
        RectTransform Card= obj.GetComponent<RectTransform>();
        Card.anchorMin = new Vector2(0.5f, 1);
        Card.anchorMax = new Vector2(0.5f, 1);
        Card.pivot = new Vector2(0.5f, 1);
        obj.SetActive(false);
        obj.transform.localScale = Vector3.one;
        VacuumTearPush o = obj.GetComponent<VacuumTearPush>();
        VestItem.Add(o);
    }



    void Update()
    {
        if (MyTown)
        {
            Vacuum();
        }
    }
    /// <summary>
    /// 计算滑动支持上下滑动
    /// </summary>
    void Vacuum()
    {
        float vy = Benefit.anchoredPosition.y;
        float rollUpTop = (IndexBoule + 1) * GramSafely;
        float rollUnderTop = IndexBoule * GramSafely;

        if (vy > rollUpTop && OnceBoule < EarnRumen)
        {
            //上边界移除
            if (DiagramItem.Count > 0)
            {
                VacuumTearPush obj = DiagramItem[0];
                DiagramItem.RemoveAt(0);
                ChewPush(obj);
            }
            IndexBoule++;
        }
        float rollUpBottom = (OnceBoule - 1) * GramSafely - Destroy;
        if (vy < rollUpBottom - SolidSafely && IndexBoule > 0)
        {
            //下边界减少
            OnceBoule--;
            if (DiagramItem.Count > 0)
            {
                VacuumTearPush obj = DiagramItem[DiagramItem.Count - 1];
                DiagramItem.RemoveAt(DiagramItem.Count - 1);
                ChewPush(obj);
            }

        }
        float rollUnderBottom = OnceBoule * GramSafely - Destroy;
        if (vy > rollUnderBottom - SolidSafely && OnceBoule < EarnRumen)
        {
            //Debug.Log("下边界增加"+vy);
            //下边界增加
            VacuumTearPush My= RotPush();
            DiagramItem.Add(My);
            My.transform.localPosition = new Vector3(0, -OnceBoule * GramSafely);
            BubblePush(OnceBoule, My);
            OnceBoule++;
        }


        if (vy < rollUnderTop && IndexBoule > 0)
        {
            //Debug.Log("上边界增加"+vy);
            //上边界增加
            IndexBoule--;
            VacuumTearPush My= RotPush();
            DiagramItem.Insert(0, My);
            BubblePush(IndexBoule, My);
            My.transform.localPosition = new Vector3(0, -IndexBoule * GramSafely);
        }

    }
}
