using UnityEngine;
using UnityEngine.UI;

/// <summary> 屏蔽界面 阻止玩家操作 退出游戏 </summary>
public class CharyBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("InfoText")]    public Text SiltRope;
[UnityEngine.Serialization.FormerlySerializedAs("QuitBtn")]    public Button OozeSad;

    private void Start()
    {
        OozeSad.onClick.AddListener(Application.Quit);
    }

    public void AvidSilt(string info)
    {
        SiltRope.text = info;
    }
}
