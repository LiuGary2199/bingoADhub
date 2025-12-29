using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ������������
/// </summary>
public class AgoRarefyBeamBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("newPlayerButton")]   public Button ZooRarefySenior;

    private void Start()
    {
        ZooRarefySenior = transform.Find("ClickBtn").GetComponent<Button>();
        ZooRarefySenior.onClick.AddListener(OnNewPlayerButtonClick);
    }

    /// <summary>
    /// ����Ұ�ť����¼�
    /// </summary>
    private void OnNewPlayerButtonClick()
    {
        PortEarnMedical.BetYean("IsNewPlayer", false);
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        UIMedical.CatPlethora().AvidUITroop(nameof(CashOutPanel));
    }
}
