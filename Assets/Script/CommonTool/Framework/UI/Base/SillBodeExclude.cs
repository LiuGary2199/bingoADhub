using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 不同屏幕安全区适配
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class SillBodeExclude : MonoBehaviour
{
    RectTransform Blink;
    Rect UserSillBode= new Rect(0, 0, 0, 0);

    void Awake()
    {
        Blink = GetComponent<RectTransform>();
        if (Blink == null)
            return;

        Blink.anchorMin = Vector2.zero;
        Blink.anchorMax = Vector2.one;
        Blink.offsetMin = Vector2.zero;
        Blink.offsetMax = Vector2.zero;

        Feeling();
    }

    void Feeling()
    {
        Rect safeArea = Screen.safeArea;

        if (safeArea != UserSillBode)
            ClockSillBode(safeArea);
    }

    void ClockSillBode(Rect r)
    {
        UserSillBode = r;


        // Convert safe area rectangle from absolute pixels to normalised anchor coordinates
        Vector2 anchorMin = r.position;
        Vector2 anchorMax = r.position + r.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        Blink.anchorMin = anchorMin;
        Blink.anchorMax = anchorMax;

        Debug.LogFormat("新的安全区适配 safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6} ---- rw={7}, rh={8} ",
            name, r.x, r.y, r.width, r.height, Screen.width, Screen.height, Screen.currentResolution.width, Screen.currentResolution.height);
    }
}
