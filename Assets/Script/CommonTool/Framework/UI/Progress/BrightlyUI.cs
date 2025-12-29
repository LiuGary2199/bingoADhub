using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI ;

public class BrightlyUI : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("ProgressImage")]    public Image BrightlyHobby;
[UnityEngine.Serialization.FormerlySerializedAs("ProgressText")]    public Text BrightlyRope;

    

    public void FeelingBrightly(int progress, int total, bool animation = true, System.Action cb = null)
    {
        BrightlyRope.text = progress + "/" + total;

        float newProgress = (float)progress / total;
        if (animation)
        {
            BrightlyHobby.DOFillAmount(newProgress, 0.8f).OnComplete(() => {
                cb?.Invoke();
            });
        } else
        {
            BrightlyHobby.fillAmount = newProgress;
            cb?.Invoke();
        }
    }
}
