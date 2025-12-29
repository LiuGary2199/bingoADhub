using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 评价引导弹窗
/// </summary>
public class VeryOrHaunt : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("Stars")]    public Button[] Store;      //星星按钮
[UnityEngine.Serialization.FormerlySerializedAs("star1Sprite")]    public Sprite Slop1Smooth;  //点亮星星的图片
[UnityEngine.Serialization.FormerlySerializedAs("star2Sprite")]    public Sprite Slop2Smooth;  //未点亮星星的图片
[UnityEngine.Serialization.FormerlySerializedAs("BGBtn")]    public Button BGSad;           //背景按钮

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button star in Store)
        {
            star.onClick.AddListener(() =>
            {
                int index = star.transform.GetSiblingIndex();
                DrainBeard(index);
            });
        }

        BGSad.onClick.AddListener(() =>
        {
            UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);
        });

        EasyMedical.CatPlethora().TraceEasy();  //暂停游戏
    }

    /// <summary>
    /// 点亮星星
    /// </summary>
    /// <param name="index"></param>
    private void DrainBeard(int index)
    {
        for (int i = 0; i < 5; i++)
        {
            Store[i].gameObject.GetComponent<Image>().sprite = i <= index ? Slop1Smooth : Slop2Smooth;
        }
        //TallCouldFungal.GetInstance().SendEvent("1301", (index + 1).ToString());
        if (index < 3)
        {
            StartCoroutine(AmazeBlink());
        } else
        {
            // 跳转到应用商店
            VeryUsMedical.instance.MoatAPDigMarket();
            StartCoroutine(AmazeBlink());
        }
        
        // 打点
        TallCouldFungal.CatPlethora().WaveCould("1014", (index + 1).ToString());
    }

    /// <summary>
    /// 延迟关闭弹窗
    /// </summary>
    /// <param name="waitTime"></param>
    /// <returns></returns>
    IEnumerator AmazeBlink(float waitTime = 0.5f)
    {
        yield return new WaitForSeconds(waitTime);
        UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(VeryOrHaunt));
        EasyMedical.CatPlethora().IodineEasy();
    }
}
