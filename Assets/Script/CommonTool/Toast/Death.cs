using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Death : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("ToastText")]    public Text DeathRope;

    

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);

        DeathRope.text = uiFormParams.ToString();
        StartCoroutine(nameof(HeatRoostDeath));
    }

    private IEnumerator HeatRoostDeath()
    {
        yield return new WaitForSeconds(2);
        RoostUICord(GetType().Name);
    }

}
