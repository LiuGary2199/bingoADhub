using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 事件渗透
/// </summary>
public class InsecureCouldAdversely : MonoBehaviour, ICanvasRaycastFilter
{
    private Image StriveHobby;
    public void BetDefeatHobby(Image target)
    {
        StriveHobby = target;
    }
    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (StriveHobby == null)
        {
            return true;
        }
        return !RectTransformUtility.RectangleContainsScreenPoint(StriveHobby.rectTransform, sp, eventCamera);
    }
}