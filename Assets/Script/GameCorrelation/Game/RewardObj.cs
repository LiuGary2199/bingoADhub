using DG.Tweening;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 转盘奖励物体
/// </summary>
public class RewardObj : MonoBehaviour
{
    private string type;
    private int value;
    public GameObject daubMovePrefab;

    /// <summary>
    /// 设置奖励
    /// </summary>
    /// <param name="type">奖励类型</param>
    /// <param name="value">奖励数量</param>
    public void SetReward(string type, int value)
    {
        this.type = type;
        this.value = value;
        AddReward();
    }

    void AddReward()
    {

        EasyOrangeSack.CatPlethora().ChewEon(gameObject.name, gameObject);

        EasyBlink gamePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>();  //游戏界面
        switch (type)
        {
            case "Coins":
                ContendEarn.CatPlethora().Harsh += value;
                TallCouldFungal.CatPlethora().WaveCould("1008", "0", value.ToString());     //触发抽牌奖励：金币
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetCoin);     //播放音效
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                //金币飞动效
                EasyMedical.CatPlethora().flyCoinIsFromWheel = true;
                GameObject coinsFly = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", gamePanel.BouleCenter);
                coinsFly.transform.SetParent(transform.parent, false);
                coinsFly.transform.position = transform.position;
                coinsFly.transform.localScale = Vector3.one;
                coinsFly.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatVaryCap().position;
                coinsFly.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                break;
            //    case "Diamonds":
            //        rewardObj.Find("RewardImage").GetComponent<Image>().sprite = diamondsSprite;
            //        //如果是钻石奖励，打开奖励弹窗
            //        int rewardValue = GameUtility.DiamondsValue(rewardNum * rewardMultiple);    //计算奖励数量
            //        rewardObj.Find("RewardNumber").GetComponent<Text>().text = rewardValue.ToString();
            //        rewardObj.Find("RewardImage").GetComponent<Image>().SetNativeSize(); //设置图片大小
            //        rewardObj.GetComponent<Animator>().Play("Reward_in");
            //        StartCoroutine(OpenRewardPanel(rewardName, rewardValue));
            //        break;
            case "Daub":
                TallCouldFungal.CatPlethora().WaveCould("1008", "2", value.ToString());     //触发抽牌奖励：Daub
                //Daub移动
                List<EasyWake> daubGrids = EasyMedical.CatPlethora().ContractorMedical.CatStopChant(value);
                Debug.Log("Daub移动 数量：" + daubGrids.Count);
                for (int i = 0; i < daubGrids.Count; i++)
                {
                    int index = i;
                    Transform daub = EasyOrangeSack.CatPlethora().CatEon("DaubMove", daubMovePrefab).transform;
                    daub.SetParent(transform.parent, false);
                    daub.position = transform.position;
                    daub.localScale = Vector3.one;
                    //将要飞到的格子转换为UI坐标
                    Vector3 endPos = EasyUtility.SolarTrendWeUI(daubGrids[i].transform);
                    daub.DOMove(endPos, 0.5f).OnComplete(() =>
                    {
                        daubGrids[index].GetComponent<EasyWake>().Stop();
                        EasyMedical.CatPlethora().FocusIncaOvershadow.Stop(daubGrids[index].Attach);
                        EasyOrangeSack.CatPlethora().ChewEon(daub.name, daub.gameObject);

                        //好评弹窗
                        if (PlayerPrefs.GetInt("appraise", 0) == 0 && !SpinalAnew.OrPanic())
                        {
                            PlayerPrefs.SetInt("appraise", 1);
                            UIMedical.CatPlethora().AvidUITroop(nameof(VeryOrHaunt)).GetComponent<VeryOrHaunt>();
                        }

                        EasyMedical.CatPlethora().isWheeling = false;
                        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Show_Revive_Panel);   //展示复活页面
                        Debug.Log("QQ_转盘后弹窗RoundOver页面" + EasyMedical.CatPlethora().isSlots);
                        EasyMedical.CatPlethora().ShowRoundOverPanel();   //显示roundover界面
                    });
                }
                break;
            default:
                Debug.LogError("奖励类型错误");
                break;
        }
    }
}
