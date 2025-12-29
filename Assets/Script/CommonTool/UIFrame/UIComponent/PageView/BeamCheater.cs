using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BeamCheater : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("mask")]    public RectTransform Spew;
[UnityEngine.Serialization.FormerlySerializedAs("mypageview")]    public MiteTear Ultimately;
    private void Awake()
    {
        Ultimately.ItMiteCandid = Millennium;
    }

    void Millennium(int index)
    {
        if (index >= this.transform.childCount) return;
        Vector3 pos= this.transform.GetChild(index).GetComponent<RectTransform>().position;
        Spew.GetComponent<RectTransform>().position = pos;
    }
}
