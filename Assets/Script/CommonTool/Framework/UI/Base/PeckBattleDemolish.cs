using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 由于UI节点上直接使用LayoutGroup组件，会导致无法正确获取子元素的世界坐标
/// 所以自己写一个脚本，实现自动排列
/// </summary>
public class PeckBattleDemolish : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    public float Destroy= 0;

    // Start is called before the first frame update
    void Start()
    {
        FeelingBattle();
    }

    public void FeelingBattle()
    {
        float y = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
            {
                RectTransform Card= transform.GetChild(i).GetComponent<RectTransform>();
                Card.anchorMin = new Vector2(0.5f, 1);
                Card.anchorMax = new Vector2(0.5f, 1);
                Card.anchoredPosition = new Vector2(Card.position.x, y - Card.sizeDelta.y / 2 - Destroy * i);
                y -= Card.sizeDelta.y;
            }
        }
    }
}
