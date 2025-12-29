using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// �������
/// </summary>
public class WelfareBlink : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("sliderImage")]    public Image NegateHobby;    //������ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("progressText")]    public Text StrictlyRope;       //����������
[UnityEngine.Serialization.FormerlySerializedAs("mushroom")]    public RectTransform Severity;      //Ģ��

    void Start()
    {
        NegateHobby.fillAmount = 0;
        StrictlyRope.text = "LOADING... 0%";
        Severity.anchoredPosition = new Vector2(NegateHobby.fillAmount * NegateHobby.rectTransform.sizeDelta.x, 33);

        CashOutManager.CatPlethora().StartTime = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        //������Ϸ�������
        TallCouldFungal.CatPlethora().WaveOrDoomCould("1001");

        //Debug.Log(GameConfig.ToJson());
        //���Ŵ�����������
        PinonKea.CatPlethora().SuitMy(PinonZone.UIMusic.BGM_Main);

    }

    void Update()
    {
        if (NegateHobby.fillAmount <= 0.8f || (WhySiltKea.instance.Towel && CashOutManager.CatPlethora().Ready))
        {
            NegateHobby.fillAmount += Time.deltaTime / 3f;
            StrictlyRope.text = "LOADING... " + (int)(NegateHobby.fillAmount * 100) + "%";
            Severity.anchoredPosition = new Vector2(NegateHobby.fillAmount * NegateHobby.rectTransform.sizeDelta.x, 33);
            if (NegateHobby.fillAmount >= 1)
            {
                // ��׿ƽ̨�������ι��� �����������ʾ��ʾ ��ֹ����
                if (SpinalAnew.MelangeCharyStint())
                {
                    gameObject.SetActive(false);
                    return;
                }
                    
                // ��������һ��IsApple �ж��Ƿ�������ι���
                SpinalAnew.OrPanic();

                Destroy(transform.parent.gameObject);
                AlgaMedical.instance.BackFlue();

                CashOutManager.CatPlethora().ReportEvent_LoadingTime();
            }
        }
    }
}
