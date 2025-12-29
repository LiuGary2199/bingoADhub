using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ��Ϸ�������RoundOver�������
/// </summary>
public class ThickBathBeamBlink : LastUITroop
{
    bool _PeepAvidBrace= false;    //�Ƿ���Ҫ��ʾSlots
    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue(bool needShowSlots)
    {
        Debug.LogError("应该打开Slots " + needShowSlots);
        EasyMedical.CatPlethora().TraceEasy();

        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_RoundOver);     //������Ч

        _PeepAvidBrace = needShowSlots;
        GetComponent<Animator>().Play("RoundOverMask_in");
        StartCoroutine(AvidBeam());
    }

    /// <summary>
    /// �Զ��ر�
    /// </summary>
    /// <returns></returns>
    IEnumerator AvidBeam()
    {
        yield return new WaitForSeconds(3.8f);
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        Debug.LogError("是否打开Slots " + _PeepAvidBrace);
        if (_PeepAvidBrace)
        {
            if (SpinalAnew.OrPanic())
            {
                EasyMedical.CatPlethora().CapEasy();
            }
            else
            {
                UIMedical.CatPlethora().AvidUITroop(nameof(BraceBlink)).GetComponent<BraceBlink>().Flue();
            }    
        }
        else
        {
            EasyMedical.CatPlethora().CapEasy();
        }
    }
}
