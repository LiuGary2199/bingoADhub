using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ��ͣ����
/// �Ƿ񷵻ص�����
/// </summary>
public class TraceBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("backBtn")]    public Button BarbSad;      // ���ش�����ť
[UnityEngine.Serialization.FormerlySerializedAs("cancelBtn")]    public Button AbsurdSad;    // ȡ����ť

    private void Start()
    {
        BarbSad.GetComponent<ButtonsOrbit>().WeSword += TopiWeNick;
        AbsurdSad.GetComponent<ButtonsOrbit>().WeSword += Beacon;
    }

    private void OnEnable()
    {
        // ��ͣ��Ϸ
        EasyMedical.CatPlethora().TraceEasy();
        Debug.Log("Ҫ�˳�������Ϸ��ͣ");
    }

    /// <summary>
    /// ���ش���
    /// </summary>
    void TopiWeNick()
    {
        TallCouldFungal.CatPlethora().WaveCould("1013", PlayerPrefs.GetInt("PlaysNumber").ToString(), EasyMedical.CatPlethora().FocusIncaOvershadow.CatPearIncaRumen().ToString());  //��;�˳���Ϸ
        EasyMedical.CatPlethora().CapEasy();
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }

    /// <summary>
    /// ȡ��
    /// </summary>
    void Beacon()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        // ������Ϸ
        EasyMedical.CatPlethora().IodineEasy();
    }
}
