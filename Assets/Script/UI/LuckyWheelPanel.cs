using DG.Tweening;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 转盘页面
/// </summary>
public class LuckyWheelPanel : LastUITroop
{
    public Transform bigWheel;  // 大转盘
    public Transform bigLight; // 大灯带
    public Transform smallWheel; // 小转盘
    public Transform smallLight; // 小灯带

    public Sprite coinsSprite; // 奖励金币的图片
    public Sprite diamondsSprite; // 奖励球的图片
    public Sprite daubsSprite; // 奖励Daubs的图片

    public AnimationCurve curve; // 转动曲线

    public GameObject rewardPrefab;     //奖励预制体

    public GameObject Fx_Spin;

    public GameObject FX_Light_1;

    public GameObject FX_Light_2;

    public GameObject Point;

    /// <summary>
    /// 初始化，直接旋转
    /// </summary>
    public void Init()
    {
        FX_Light_1.SetActive(false);
        FX_Light_2.SetActive(false);

        Fx_Spin.SetActive(false);
        EasyMedical.CatPlethora().TraceEasy();
        int bigRewardIndex = Random.Range(13, 18);  //大转盘奖励的索引
        float bigRotation = -(bigRewardIndex * 11.25f + 5.625f) - 3 * 360;   // 大转盘旋转角度
        int smallRewardIndex = Random.Range(0, 5);   // 小转盘奖励的索引
        Debug.LogWarning("大转盘奖励下标：" + bigRewardIndex + " 小转盘奖励下标：" + smallRewardIndex);
        float smallRotation = (smallRewardIndex * 11.25f + 5.625f) + 3 * 360;   // 小转盘旋转角度

        //转盘和灯带复位
        bigWheel.localRotation = Quaternion.Euler(0, 0, 0);
        bigLight.localRotation = Quaternion.Euler(0, 0, 0);
        smallWheel.localRotation = Quaternion.Euler(0, 0, 0);
        smallLight.localRotation = Quaternion.Euler(0, 0, 0);
        Point.transform.eulerAngles = new Vector3(0, 0, 0);

        //生成大转盘的奖励
        foreach (Transform child in bigWheel)
        {
            Image spriteRenderer = child.GetComponent<Image>();
            int number = 0;     //奖励数量
            //正式模式有钻石
            if (!SpinalAnew.OrPanic())
            {
                int rewardType = Random.Range(0, 3);
                if (rewardType == 0)
                {
                    spriteRenderer.sprite = coinsSprite;
                    number = Random.Range(1, 5) * 100;
                }
                else if (rewardType == 1)
                {
                    spriteRenderer.sprite = diamondsSprite;
                    number = Random.Range(1, 5) * 10;
                }
                else if (rewardType == 2)
                {
                    spriteRenderer.sprite = daubsSprite;
                    number = Random.Range(1, 3);
                }
            }
            //审核模式没有钻石
            else
            {
                int rewardType = Random.Range(0, 2);
                if (rewardType == 0)
                {
                    spriteRenderer.sprite = coinsSprite;
                    number = Random.Range(1, 5) * 100;
                }
                else if (rewardType == 1)
                {
                    spriteRenderer.sprite = daubsSprite;
                    number = Random.Range(1, 3);
                }
            }
            spriteRenderer.SetNativeSize(); //设置图片大小
            child.GetComponentInChildren<Text>().text = number.ToString(); //设置奖励数量
        }
        //生成小转盘的奖励
        foreach (Transform child in smallWheel)
        {
            int number = Random.Range(1, 6);
            child.GetComponent<Text>().text = "x" + number.ToString(); //设置奖励数量
        }
        //修改真实奖励显示
        string rewardName;
        int rewardNum;
        int rewardMultiple;
        EasyMedical.CatPlethora().ResilientMedical.ResilientTycoon(out rewardName, out rewardNum, out rewardMultiple);
        //如果是审核模式，则钻石变成金币
        if (SpinalAnew.OrPanic() && rewardName == "Diamonds")
        {
            rewardName = "Coins";
            rewardNum = 100;
            rewardMultiple = 1;
        }
        //如果是正式模式，则钻石需要经过计算
        else if(!SpinalAnew.OrPanic() && rewardName == "Diamonds")
        {
            rewardNum = EasyUtility.SaturateToxic(rewardNum * rewardMultiple);  
        }
        Debug.Log("奖励：" + rewardName + " 数量：" + rewardNum + " 倍数：" + rewardMultiple);
        //显示真实奖励
        if(rewardName == "Coins") bigWheel.GetChild(bigRewardIndex).GetComponent<Image>().sprite = coinsSprite;
        else if (rewardName == "Diamonds") bigWheel.GetChild(bigRewardIndex).GetComponent<Image>().sprite = diamondsSprite;
        else if (rewardName == "Daub") bigWheel.GetChild(bigRewardIndex).GetComponent<Image>().sprite = daubsSprite;
        bigWheel.GetChild(bigRewardIndex).GetComponent<Image>().SetNativeSize();
        bigWheel.GetChild(bigRewardIndex).GetComponentInChildren<Text>().text = rewardNum.ToString();
        smallWheel.GetChild(32 - smallRewardIndex - 1).GetComponentInChildren<Text>().text = "x" + rewardMultiple.ToString();
        StartCoroutine(Rotate(bigRotation, smallRotation, rewardName, rewardNum, rewardMultiple, bigRewardIndex));
    }

    /// <summary>
    /// 开始旋转
    /// </summary>
    /// <returns></returns>
    /// <param name="bigRotation">大转盘旋转角度</param>
    /// <param name="smallRotation">小转盘旋转角度</param>
    /// <param name="rewardName">奖励名称</param>
    /// <param name="rewardNum">奖励数量</param>
    /// <param name="rewardMultiple">奖励倍数</param>
    /// <param name="bigRewardIndex">大转盘奖励索引</param>
    IEnumerator Rotate(float bigRotation, float smallRotation, string rewardName, int rewardNum, int rewardMultiple, int bigRewardIndex)
    {
        yield return new WaitForSeconds(1);
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_LuckyWheelRoll);    //播放转盘转动音效
        BoastMedical.CatPlethora().Boast(ShakeType.Continue, 4.9f, 0.3f, 0.7f);     //震动
        Fx_Spin.SetActive(true);
        //转动大转盘和小转盘
        Sequence pointani = DOTween.Sequence();
        pointani.Append(Point.transform.DOLocalRotate(new Vector3(0, 0, 15), 0.05f));
        pointani.Append(Point.transform.DOLocalRotate(new Vector3(0, 0, 0), 0.05f));
        Tween ani = pointani.SetLoops(40);
        ani.SetEase(curve);
        bigWheel.DOLocalRotate(new Vector3(0, 0, bigRotation), 4.5f, RotateMode.FastBeyond360).SetEase(curve);
        bigLight.DOLocalRotate(new Vector3(0, 0, bigRotation), 4.5f, RotateMode.FastBeyond360).SetEase(curve);
        smallWheel.DOLocalRotate(new Vector3(0, 0, smallRotation), 4.5f, RotateMode.FastBeyond360).SetEase(curve);
        smallLight.DOLocalRotate(new Vector3(0, 0, smallRotation), 4.5f, RotateMode.FastBeyond360).SetEase(curve).OnComplete(()=> 
        {
            FX_Light_1.SetActive(true);
            FX_Light_2.SetActive(true);
        });

        yield return new WaitForSeconds(4.9f);
        
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_LuckyWheelGet);    //播放转盘获得奖励音效
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);   //获得奖励震动
        yield return new WaitForSeconds(0.9f);

        if (rewardName == "Coins" || rewardName == "Daub")
        {
            //生成奖励预制体
            GameObject rewardObj = EasyOrangeSack.CatPlethora().CatEon("RewardObj", rewardPrefab);
            rewardObj.transform.SetParent(transform.parent, false);
            rewardObj.transform.position = bigWheel.GetChild(bigRewardIndex).position;
            if (rewardName == "Coins") rewardObj.GetComponent<Image>().sprite = coinsSprite;
            else if (rewardName == "Diamonds") rewardObj.GetComponent<Image>().sprite = diamondsSprite;
            else if (rewardName == "Daub") rewardObj.GetComponent<Image>().sprite = daubsSprite;
            rewardObj.GetComponent<Image>().SetNativeSize(); //设置图片大小
            rewardObj.GetComponentInChildren<Text>().text = (rewardNum * rewardMultiple).ToString();
            rewardObj.GetComponent<RewardObj>().SetReward(rewardName, rewardNum * rewardMultiple);    //设置奖励
            Close();
            EasyMedical.CatPlethora().IodineEasy();     //继续游戏      
        }
        else if(rewardName == "Diamonds")
        {
            //如果是钻石奖励，打开奖励弹窗
            GameObject trPopup = UIMedical.CatPlethora().AvidUITroop(nameof(ResilientTycoonHaunt));    //打开奖励弹窗
            Debug.Log("打开奖励弹窗" + rewardNum * rewardMultiple);
            trPopup.GetComponent<ResilientTycoonHaunt>().AvidTycoon(rewardName, rewardNum * rewardMultiple);
            Close();
            //EasyMedical.CatPlethora().IodineEasy();     //继续游戏
        }
    }

    void Close()
    {
        GetComponent<CanvasGroup>().DOFade(0, 0.5f).OnComplete(() => 
        {
            RoostUICord(nameof(LuckyWheelPanel));
            GetComponent<CanvasGroup>().alpha = 1.0f;
        });
    }
}
