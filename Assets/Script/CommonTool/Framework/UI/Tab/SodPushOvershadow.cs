using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tab按钮样式脚本
/// </summary>

public class SodPushOvershadow : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Icon")]    public Image Deaf;
[UnityEngine.Serialization.FormerlySerializedAs("Title")]    public Text Shell;

    

    public void BetExciteUI(bool active, SodOvershadow controller, TabItem tabItem)
    {
        if (Shell != null && controller.ExcitePinch != null)
        {
            Shell.color = active ? controller.ExcitePinch : controller.DominatePinch;
        }
        if (gameObject.GetComponent<Image>() != null && controller.ExciteBG != null)
        {
            gameObject.GetComponent<Image>().sprite = active ? controller.ExciteBG : controller.DominateBG;
        }
        if (Deaf != null && tabItem.ExciteDeaf != null)
        {
            Deaf.sprite = active ? tabItem.ExciteDeaf : tabItem.DominateDeaf;
        }
    }
}
