/*
 *     主题： 事件触发监听      
 *    Description: 
 *           功能： 实现对于任何对象的监听处理。
 * 
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CouldElementGraceful : UnityEngine.EventSystems.EventTrigger
{
    public delegate void VoidDelegate(GameObject go);
    public VoidDelegate WeSword;
    public VoidDelegate WeEnvy;
    public VoidDelegate WeShade;
    public VoidDelegate WeStem;
    public VoidDelegate WeUp;
    public VoidDelegate WeRecoil;
    public VoidDelegate WeBubbleRecoil;

    /// <summary>
    /// 得到监听器组件
    /// </summary>
    /// <param name="go">监听的游戏对象</param>
    /// <returns></returns>
    public static CouldElementGraceful Cat(GameObject go)
    {
        CouldElementGraceful listener = go.GetComponent<CouldElementGraceful>();
        if (listener == null)
        {
            listener = go.AddComponent<CouldElementGraceful>();
        }
        return listener;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (WeSword != null)
        {
            WeSword(gameObject);
        }
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (WeEnvy != null)
        {
            WeEnvy(gameObject);
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (WeShade != null)
        {
            WeShade(gameObject);
        }
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (WeStem != null)
        {
            WeStem(gameObject);
        }
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (WeUp != null)
        {
            WeUp(gameObject);
        }
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (WeRecoil != null)
        {
            WeRecoil(gameObject);
        }
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (WeBubbleRecoil != null)
        {
            WeBubbleRecoil(gameObject);
        }
    }
}
