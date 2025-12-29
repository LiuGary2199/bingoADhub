using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardsParentScale : ExpoImbalance<CardsParentScale>
{
    private const float TARGET_ASPECT = 17f / 9f;

    public static float moveDistance = -10.8f;
    public void UpdateScale()
    {
        float aspectRatio = (float)Screen.height / Screen.width;
        bool isBelowTarget = aspectRatio < TARGET_ASPECT;
        Debug.Log("Aspect Ratio: " + aspectRatio + " TARGET_ASPECT: " + TARGET_ASPECT);
        if (isBelowTarget && (ThriveEarn.cardCount == 2 || ThriveEarn.cardCount == 4))
        {
            transform.localScale = new Vector3(0.86f, 0.86f, 0.87f);
            transform.position = Vector3.zero;
            moveDistance = -9.25f;
        }
        else if(ThriveEarn.cardCount == 1)
        {
            transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            moveDistance = -10.8f;
        }
        else
        {
            transform.localScale = Vector3.one;
            moveDistance = -10.8f;
        }
    }

    public void BackScale()
    {
        transform.position = Vector3.zero;
        transform.localScale = Vector3.one;
        moveDistance = -10.8f;
    }
}
