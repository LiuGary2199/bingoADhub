using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System.Globalization;


/// <summary> 提现入口 </summary>
public class CashOutEnter : MonoBehaviour
{
    public Button OpenPanelBtn;
    public Image FlyStart; // 飞入的起点
    public Image FlyEnd; // 飞入的终点
    public Image[] FlyImages;
    public Text MoneyText; // 余额显示
    public Text CashText; // 提现金额显示
    public Text LeftTimeText; // 剩余时间显示
    public Image[] MaxMoneyFills;
    Tweener MoneyTextAnim;
    Tweener CashTextAnim;
    Tweener[] MaxMoneyFillAnims;


    void Start()
    {
        if (gameObject.name == "CashOutEnter_1")
            CashOutManager.CatPlethora()._CashOutEnter1 = this;
        else if (gameObject.name == "CashOutEnter_2")
            CashOutManager.CatPlethora()._CashOutEnter2 = this;
        OpenPanelBtn.onClick.AddListener(() => { UIMedical.CatPlethora().AvidUITroop(nameof(CashOutPanel)); });
        MaxMoneyFillAnims = new Tweener[MaxMoneyFills.Length];
        UpdateMoney();
    }

    public void UpdateTime(string timeStr) //更新剩余时间
    {
        LeftTimeText.text = timeStr;
    }

    public void UpdateMoney()
    {
        MoneyTextAnim?.Kill(true);
        CashTextAnim?.Kill(true);
        for (int i = 0; i < MaxMoneyFillAnims.Length; i++)
            MaxMoneyFillAnims[i]?.Kill(true);
        float MoneyStart = float.Parse(MoneyText.text, CultureInfo.CurrentCulture);
        MoneyTextAnim = DOTween.To(() => MoneyStart, x => MoneyText.text = x.ToString("F2"), CashOutManager.CatPlethora().Money, 1f);
        CashText.text = CashOutManager.CatPlethora().Data.Cash.ToString("F2");
        //处理3个进度条的逻辑，实现平滑衔接
        float MoneyEnd = CashOutManager.CatPlethora().Money;
        if (WhySiltKea.instance?.NeckOut_Earn?.convert_goal != null && WhySiltKea.instance.NeckOut_Earn.convert_goal.Length >= MaxMoneyFills.Length)
        {
            float[] goalValues = new float[MaxMoneyFills.Length];
            for (int i = 0; i < MaxMoneyFills.Length; i++)
                goalValues[i] = float.Parse(WhySiltKea.instance.NeckOut_Earn.convert_goal[i], CultureInfo.CurrentCulture);
            float remainingMoney = MoneyEnd;
            StartChainAnimation(0, remainingMoney, goalValues);
        }
    }

    // 进度条动画
    private void StartChainAnimation(int barIndex, float Money, float[] goalValues)
    {
        if (barIndex >= MaxMoneyFills.Length || Money <= 0)
            return; // 所有进度条处理完毕或没有剩余金额
        float TargetFill;
        float currentFillAmount = MaxMoneyFills[barIndex].fillAmount;
        float Start = barIndex > 0 ? goalValues[barIndex - 1] : 0;
        float Target = goalValues[barIndex];
        if (Start > Money)
            return;
        if (Money >= Target)
            TargetFill = 1f;
        else
        {
            TargetFill = Money / Target;
            if (TargetFill > 1)
                TargetFill = 1f;
        }
        //print("++++++++++++++++++++++++ barIndex: " + barIndex + "  TargetFill: " + TargetFill + "  Target: " + Target + "  LeftMoney: " + Money);
        DOTween.To(() => currentFillAmount, x => MaxMoneyFills[barIndex].fillAmount = x, TargetFill, 0.4f).SetEase(Ease.Linear).OnComplete(() =>
        {
            // 当前进度条动画完成后，启动下一个进度条的动画
            StartChainAnimation(barIndex + 1, Money, goalValues);
        });
    }

    public void MoneyToCashAnim(bool IconFly)
    {
        MoneyTextAnim?.Kill(true);
        CashTextAnim?.Kill(true);
        if (MaxMoneyFillAnims != null)
        {
            for (int i = 0; i < MaxMoneyFillAnims.Length; i++)
                MaxMoneyFillAnims[i]?.Kill(true);
        }
        float MoneyStart = float.Parse(MoneyText.text, CultureInfo.CurrentCulture);
        float CashOutStart = float.Parse(CashText.text, CultureInfo.CurrentCulture);
        float CashOutEnd = CashOutManager.CatPlethora().Data.Cash;
        MoneyTextAnim = DOTween.To(() => MoneyStart, x => MoneyText.text = x.ToString("F2"), 0, 1f);
        CashTextAnim = DOTween.To(() => CashOutStart, x => CashText.text = x.ToString("F2"), CashOutEnd, 1f).SetDelay(.7f);
        StartChainResetAnimation(MaxMoneyFills.Length - 1); // 从最后一个进度条开始归零

        if (IconFly)
        {
            for (int i = 0; i < FlyImages.Length; i++)
            {
                Image img = FlyImages[i];
                img.gameObject.SetActive(true);
                img.sprite = FlyStart.sprite;
                img.transform.DOKill();
                img.transform.position = FlyStart.transform.position;
                img.transform.DOMove(FlyEnd.transform.position, .7f).SetEase(Ease.Linear).SetDelay(i * 0.1f).OnComplete(() =>
                {
                    img.gameObject.SetActive(false);
                    PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.Sound_GoldCoin);
                });
            }
        }
    }

    // 递归实现进度条的顺序归零动画
    private void StartChainResetAnimation(int barIndex)
    {
        if (barIndex < 0 || barIndex >= MaxMoneyFills.Length)
            return; // 所有进度条处理完毕

        // 为当前进度条设置归零动画，完成后启动前一个进度条的动画
        MaxMoneyFillAnims[barIndex] = DOTween.To(() => MaxMoneyFills[barIndex].fillAmount,
                                               x => MaxMoneyFills[barIndex].fillAmount = x,
                                               0, 0.3f).SetEase(Ease.Linear)
                                               .OnComplete(() =>
                                               {
                                                   // 当前进度条动画完成后，启动前一个进度条的动画
                                                   StartChainResetAnimation(barIndex - 1);
                                               });
    }
}