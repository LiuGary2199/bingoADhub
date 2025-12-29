using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ReadyGoҳ��
/// </summary>
public class PendantBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("ready")]    public Transform Towel;
[UnityEngine.Serialization.FormerlySerializedAs("go")]    public Transform My;

    public void Flue()
    {
        Towel.localScale = Vector3.zero;
        My.localScale = Vector3.zero;
        

        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_ReadyGo);   //������Ч
        StartCoroutine(Avid());
    }

    public IEnumerator Avid()
    {
        yield return null;
        EasyMedical.CatPlethora().TraceEasy(); //��ͣ��Ϸ

        AvidSmite();
        yield return new WaitForSeconds(1f);
        HaulSmite();
        yield return new WaitForSeconds(0.2f);
        AvidHe();
        yield return new WaitForSeconds(1f);
        EasyMedical.CatPlethora().IodineEasy(); //������Ϸ
        EasyMedical.CatPlethora().FocusIncaOvershadow.UncarvedUsable(); //��ʾ��һ����
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
    }

    private void AvidSmite()
    {
       Towel.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.4f).OnComplete(() =>
       {
           Towel.DOScale(Vector3.one, 0.3f);
       });
    }

    private void HaulSmite()
    {
        Towel.DOScale(Vector3.zero, 0.1f);
    }

    private void AvidHe()
    {
        My.DOScale(Vector3.one, 0.3f);
    }


    
}
