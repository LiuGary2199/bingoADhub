/**
 * 
 * 左右滑动的页面视图
 * 
 * ***/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class MiteTear : MonoBehaviour,IBeginDragHandler,IEndDragHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("rect")]    //scrollview
    public ScrollRect Card;
    //求出每页的临界角，页索引从0开始
    List<float> TipItem= new List<float>();
[UnityEngine.Serialization.FormerlySerializedAs("isDrag")]    //是否拖拽结束
    public bool MyTusk= false;
    bool ThinIbex= true;
    //滑动的起始坐标  
    float StriveDistortion= 0;
    float IndexTuskDistortion;
    float startTime = 0f;
[UnityEngine.Serialization.FormerlySerializedAs("smooting")]    //滑动速度  
    public float Marriage= 1f;
[UnityEngine.Serialization.FormerlySerializedAs("sensitivity")]    public float Stimulation= 0.3f;
[UnityEngine.Serialization.FormerlySerializedAs("OnPageChange")]    //页面改变
    public Action<int> ItMiteCandid;
    //当前页面下标
    int CascadeMiteBoule= -1;
    void Start()
    {
        Card = this.GetComponent<ScrollRect>();
        float horizontalLength = Card.content.rect.width - this.GetComponent<RectTransform>().rect.width;
        TipItem.Add(0);
        for(int i = 1; i < Card.content.childCount - 1; i++)
        {
            TipItem.Add(GetComponent<RectTransform>().rect.width * i / horizontalLength);
        }
        TipItem.Add(1);
    }

    
    void Update()
    {
        if(!MyTusk && !ThinIbex)
        {
            startTime += Time.deltaTime;
            float t = startTime * Marriage;
            Card.horizontalNormalizedPosition = Mathf.Lerp(Card.horizontalNormalizedPosition, StriveDistortion, t);
            if (t >= 1)
            {
                ThinIbex = true;
            }
        }
        
    }
    /// <summary>
    /// 设置页面的index下标
    /// </summary>
    /// <param name="index"></param>
    void BetMiteBoule(int index)
    {
        if (CascadeMiteBoule != index)
        {
            CascadeMiteBoule = index;
            if (ItMiteCandid != null)
            {
                ItMiteCandid(index);
            }
        }
    }
    /// <summary>
    /// 开始拖拽
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        MyTusk = true;
        IndexTuskDistortion = Card.horizontalNormalizedPosition;
    }
    /// <summary>
    /// 拖拽结束
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        float posX = Card.horizontalNormalizedPosition;
        posX += ((posX - IndexTuskDistortion) * Stimulation);
        posX = posX < 1 ? posX : 1;
        posX = posX > 0 ? posX : 0;
        int index = 0;
        float offset = Mathf.Abs(TipItem[index] - posX);
        for(int i = 0; i < TipItem.Count; i++)
        {
            float temp = Mathf.Abs(TipItem[i] - posX);
            if (temp < offset)
            {
                index = i;
                offset = temp;
            }
        }
        BetMiteBoule(index);
        StriveDistortion = TipItem[index];
        MyTusk = false;
        startTime = 0f;
        ThinIbex = false;
    }
}
