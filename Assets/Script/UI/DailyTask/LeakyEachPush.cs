using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ÿ��������
/// </summary>
public class LeakyEachPush : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn")]    /// <summary>
    /// ��ȡ������ť
    /// </summary>
    public Button YewTycoonSad;
[UnityEngine.Serialization.FormerlySerializedAs("cantReceive")]
    public Sprite PumpSolidly;         //������ȡͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("canReceive")]    public Sprite WanSolidly;          //����ȡͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("reward_BingoCard")]
    public Sprite Impose_FocusEasy;     //bingo������ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("reward_Coins")]    public Sprite Impose_Harsh;         //��ҽ���ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("reward_Diamonds")]    public Sprite Impose_Saturate;      //��ʯ����ͼƬ

    /// <summary>
    /// ��������
    /// </summary>
    private DailyTask Line;

    void Start()
    {
        YewTycoonSad.GetComponent<ButtonsOrbit>().WeSword += CatTycoon;
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    /// <param name="task"></param>
    public void Flue(DailyTask task)
    {
        this.Line = task;

        //���ý���ͼƬ
        Image rewardImage = transform.Find("RewardImage").GetComponent<Image>();
        switch (task.rewardType)
        {
            case "Coins":
                rewardImage.sprite = Impose_Harsh;
                break;
            case "Diamonds":
                rewardImage.sprite = Impose_Saturate;
                break;
            case "BingoCard":
                rewardImage.sprite = Impose_FocusEasy;
                break;
        }
        rewardImage.SetNativeSize();
        //���ý�������
        rewardImage.transform.Find("RewardNumber").GetComponent<Text>().text = "+" + task.rewardCount.ToString();

        //������������
        Text taskDescription = transform.Find("TaskDescription").GetComponent<Text>();
        switch (task.taskType)
        {
            case "WatchAds":
                taskDescription.text = "Watch " + task.taskCount + " ads!";
                break;
            case "FinishBingos":
                taskDescription.text = "Finish " + task.taskCount + " bingos!";
                break;
            case "PlayCards":
                taskDescription.text = "Play " + task.taskCount + " bingo\n cards!";
                break;
        }

        BubbleAvid();   //������ʾ
    }

    /// <summary>
    /// ��ȡ����
    /// </summary>
    void CatTycoon()
    {
        SpeckMedical.CatPlethora().SolidlyTycoon(Line.taskType, transform.Find("RewardImage"));
        BubbleAvid();   //������ʾ
    }

    /// <summary>
    /// ������ʾ
    /// </summary>
    public void BubbleAvid()
    {
        //���ý�������
        transform.Find("ProgressBar/ProgressTxt").GetComponent<Text>().text = Line.finishCount + "/" + Line.taskCount;
        //���ý�����
        transform.Find("ProgressBar/Background/Bar").GetComponent<Image>().fillAmount = (float)Line.finishCount / Line.taskCount;
        //��ȡ������ť
        if (Line.finishCount >= Line.taskCount)
        {
            YewTycoonSad.GetComponent<Image>().sprite = WanSolidly;
        }
        else
        {
            YewTycoonSad.GetComponent<Image>().sprite = PumpSolidly;
        }
        //�����Ƿ�����ȡ
        YewTycoonSad.gameObject.SetActive(!Line.isReceive);
        transform.Find("Mask").gameObject.SetActive(Line.isReceive);
    }
}
