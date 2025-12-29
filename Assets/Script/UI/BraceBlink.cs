using DG.Tweening;
using FastColoredTextBoxNS;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// �ϻ������
/// </summary>
public class BraceBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("pole")]    public SkeletonGraphic Cute;    //������
[UnityEngine.Serialization.FormerlySerializedAs("animator")]    public Animator Listener;   //����
[UnityEngine.Serialization.FormerlySerializedAs("line1")]
    /// <summary>
    /// �ϻ�������������
    /// </summary>
    public Transform Twin1;
[UnityEngine.Serialization.FormerlySerializedAs("line2")]    public Transform Twin2;
[UnityEngine.Serialization.FormerlySerializedAs("line3")]    public Transform Twin3;
[UnityEngine.Serialization.FormerlySerializedAs("rewardPrefab")]
    public GameObject ImposeCenter;     //�ϻ����Ľ���Ԥ����
[UnityEngine.Serialization.FormerlySerializedAs("turnTable")]
    public Transform BardPrize;     //�ϻ�������ת��
[UnityEngine.Serialization.FormerlySerializedAs("resultTxt")]
    public Text SampleMat;   //�����ʾ

    private int _Twin1Boule= 22;   //��һ����������
    private int _Twin2Boule= 33;   //�ڶ�����������
    private int _Twin3Boule= 44;   //��������������
    private int _Eke;   //�����ж�ת����ת����

    int Sample= 0;   //���

    float Earn= 1f;   //ת����תʱ��

    int[] _Confine;   //��������
    int _Innocent;   //��������

    private void Start()
    {
        Cute.AnimationState.Complete += (track) =>
        {
            if (track.Animation.Name == "Change")
            {
                Cute.AnimationState.SetAnimation(0, "stay", true);
            }
        };
    }

    public void Flue()
    {
        PlayerPrefs.SetInt("EventSlots", PlayerPrefs.GetInt("EventSlots", 0) + 1);   //��¼ͨ�ش���Slots�Ĵ���
        CashOutManager.CatPlethora().AddTaskValue("finishcard", 1);
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsOpen);   //������Ч

        SampleMat.text = "0";

        FlueBlink(); 
        StartCoroutine(Of());
    }

    /// <summary>
    /// ��������
    /// </summary>
    /// <returns></returns>
    IEnumerator Of()
    {
        Listener.Play("SlotsPanel_in");
        yield return new WaitForSeconds(1f);
        Cute.AnimationState.SetAnimation(0, "change", false);
        yield return new WaitForSeconds(0.6f);
        Painter(Earn);
        Listener.Play("SlotsPanel_start");
        yield return new WaitForSeconds(Earn + 2f);
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsGetReward);
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
        yield return new WaitForSeconds(2f);
        Roost();
        UIMedical.CatPlethora().AvidUITroop(nameof(CouldLeaveBlink)).GetComponent<CouldLeaveBlink>().Flue(Sample);
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    private void FlueBlink()
    {
        //�õ�Slots��������
        int sum;
        int[] numbers = EasyMedical.CatPlethora().BraceMedical.CatLung(out sum);
        _Confine = numbers;
        //��������
        int multiple = EasyMedical.CatPlethora().BraceMedical.CatLungEmigration();
        _Innocent = multiple;
        Debug.Log("����������" + multiple);

        Sample = sum * multiple;   //������
        Debug.Log("�����" + Sample);

        Twin1.localPosition = new Vector3(-181, 0, 0);
        Twin2.localPosition = new Vector3(0, 0, 0);
        Twin3.localPosition = new Vector3(181, 0, 0);
        FlueAcademy(numbers, sum);   //��ʼ�����ֵ���ʾ
        
        int rot = Random.Range(0, 2);
        rot = 1;
        Debug.Log("ת����ת������" + rot);
        _Eke = rot;
        BardPrize.rotation = Quaternion.identity;   //��ת��0
        FluePortrait(multiple, rot);
    }

    /// <summary>
    /// ��ʼ�����ֵ���ʾ
    /// </summary>
    /// <param name="numbers"></param>
    void FlueAcademy(int[] numbers, int sum)
    {
        //���ɵ�һ�е�����, ��21�������ǽ���
        for (int i = 0; i < _Twin1Boule + 2; i++) 
        {
            GameObject reward = EasyOrangeSack.CatPlethora().CatEon("SlotsReward" + i, ImposeCenter);
            reward.transform.SetParent(Twin1, false);
            if (i == _Twin1Boule)
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = numbers[0].ToString();
            }
            else
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = Random.Range(sum / 3, sum / 3 * 2).ToString();
            }   
        }
        //���ɵڶ��е�����, ��23�������ǽ���
        for (int i = 0; i < _Twin2Boule + 2; i++)
        {
            GameObject reward = EasyOrangeSack.CatPlethora().CatEon("SlotsReward" + i, ImposeCenter);
            reward.transform.SetParent(Twin2, false);
            if (i == _Twin2Boule)
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = numbers[1].ToString();
            }
            else
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = Random.Range(sum / 3, sum / 3 * 2).ToString();
            }
        }
        //���ɵ����е�����, ��22�������ǽ���
        for (int i = 0; i < _Twin3Boule + 2; i++)
        {
            GameObject reward = EasyOrangeSack.CatPlethora().CatEon("SlotsReward" + i, ImposeCenter);
            reward.transform.SetParent(Twin3, false);
            if (i == _Twin3Boule)
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = numbers[2].ToString();
            }
            else
            {
                reward.transform.Find("DiamondTxt").GetComponent<Text>().text = Random.Range(sum / 3, sum / 3 * 2).ToString();
            }
        }
    }

    /// <summary>
    /// ��ʼ�����ʵ���ʾ
    /// </summary>
    /// <param name="multiple">����</param>
    void FluePortrait(int multiple, int rot)
    {
        foreach(Transform child in BardPrize)
        {
            if(rot == 0)
            {
                if(child.name == "Text4") child.GetComponent<Text>().text = multiple.ToString() + "X";
                else child.GetComponent<Text>().text = Random.Range(1, 6).ToString() + "X";
            }
            else
            {
                if (child.name == "Text3") child.GetComponent<Text>().text = multiple.ToString() + "X";
                else child.GetComponent<Text>().text = Random.Range(1, 6).ToString() + "X";
            }
        }
    }

    /// <summary>
    /// �����ϻ���
    /// </summary>
    void Painter(float time)
    {
        int Serene= 0;

        //��תת��
        if(_Eke == 0)
        {
            BardPrize.DOLocalRotate(new Vector3(0, 0, -180 + (-360 * 14)), time + 3, RotateMode.FastBeyond360).SetEase(Ease.OutCirc).OnComplete(() =>
            {
                Serene *= _Innocent;
                SampleMat.text = Serene.ToString();
            });
        }
        else
        {
            BardPrize.DOLocalRotate(new Vector3(0, 0, -120 + (-360 * 14)), time + 3, RotateMode.FastBeyond360).SetEase(Ease.OutCirc).OnComplete(() =>
            {
                Serene *= _Innocent;
                SampleMat.text = Serene.ToString();
            });
        }

        StartCoroutine(SuitBraceDivinePinon());

        //�ƶ������б�
        Twin1.DOLocalMoveY(Mathf.Abs(Twin1.GetChild(_Twin1Boule).localPosition.y + 50), time).OnComplete(() =>
        {
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsGetReward);
            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
            Serene += _Confine[0];
            SampleMat.text = Serene.ToString();
        });
        Twin2.DOLocalMoveY(Mathf.Abs(Twin2.GetChild(_Twin2Boule).localPosition.y + 50), time + 1).OnComplete(() =>
        {
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsGetReward);
            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
            Serene += _Confine[1];
            SampleMat.text = Serene.ToString();
        });
        Twin3.DOLocalMoveY(Mathf.Abs(Twin3.GetChild(_Twin3Boule).localPosition.y + 50), time + 2).OnComplete(() => 
        {
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsGetReward);
            BoastMedical.CatPlethora().Boast(ShakeType.Hard);
            Serene += _Confine[2];
            SampleMat.text = Serene.ToString();
        });
    }

    /// <summary>
    /// �ر�ҳ��
    /// </summary>
    public void Roost()
    {
        StartCoroutine(RoostCommodity());
    }

    IEnumerator RoostCommodity()
    {
        Listener.Play("SlotsPanel_end");
        yield return new WaitForSeconds(0.7f);
        UIMedical.CatPlethora().RoostOrInsectUITroop(nameof(BraceBlink));
    }

    /// <summary>
    /// �����ϻ���ת������
    /// </summary>
    IEnumerator SuitBraceDivinePinon()
    {
        float clipLength = 2.9f;
        float Lover= (Earn + 2)/clipLength - 1;
        for(int i = 0; i < Lover; i++)
        {
            PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_SlotsRotate);
            BoastMedical.CatPlethora().Boast(ShakeType.Medium);
            Debug.Log("������Ч" + i);
            yield return new WaitForSeconds(clipLength);
        }
    }
}
