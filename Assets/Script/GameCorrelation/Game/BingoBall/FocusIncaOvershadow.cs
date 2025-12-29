using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Bingo����Ʋ�
/// </summary>
public class FocusIncaOvershadow : MonoBehaviour
{
    /// <summary>
    /// ���ݲ�
    /// </summary>
    private FocusIncaStore Fluke;

    /// <summary>
    /// ���ֲ�
    /// </summary>
    private FocusIncaTear Hike;

    private float Ranch;         //��ʱ��
    private bool MyTrace;    //��ѭ���Ƿ���ͣ
    private float YolkRookShortage;    //Bingo�����ɵ�ʱ����
    private float EarnKey= 1;    //ʱ�䱶��


    /// <summary>
    /// ��ʼ��
    /// </summary>
    public void Flue()
    {
        //��ʼ�����ݲ�
        Fluke = FocusIncaStore.CatPlethora();
        Fluke.Flue();
        //��ʼ�����ֲ�
        Hike = GetComponent<FocusIncaTear>();
        Hike.Flue();

        transform.Find("TimeBarBG").localScale = Vector3.zero;
        transform.Find("CurrBall").localScale = Vector3.zero;

        MyTrace = false;
        EarnKey = 1;

        //ע����Ϣ����
        CleanerHeydayLogic.CatPlethora().TethysLay(CleanerTulip.EasyEarn_Viewer);   //�Ƴ��ɵļ���
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.EasyEarn_Viewer, (m) =>
        {
            StartCoroutine(FocusIncaAlgaFund(true));
        });

        //Bingo�����ɵ�ʱ����
        YolkRookShortage = (float)ThriveEarn.gameConfigData.ballTimeIntervalForSeconds;

        //����ʱ�䱶���޸�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_RookKey, CandidRookKey);
    }

    /// <summary>
    /// ��ѭ��������bingo���һϵ�в���
    /// </summary>
    /// <returns></returns>
    IEnumerator FocusIncaAlgaFund(bool isFirst = false)
    {
        if (isFirst)
        {
            yield return new WaitForSeconds(2.3f);
        }
        else
        {
            yield return null;
        }

        while (true)
        {
            if (!MyTrace)
            {
                //��ʾʣ������
                Hike.BubblePearRope(Fluke.CatBiographyKnead());
                //�ж���Ϸ�Ƿ����
                if (Fluke.MyEasyBath())
                {
                    //��Ϸ����
                    EasyMedical.CatPlethora().EasyBath();
                    yield break;
                }

                int AkinInca= Fluke.CatPipeInca();
                Hike.BubbleBoilInca(AkinInca);   //���ɵ�ǰ���ڵ���ʱ����
                                                    //���µ���ʱ��
                Hike.BubbleRookMad(YolkRookShortage);

                //�ȴ�ʱ��
                Ranch = 0;
                while (Ranch < YolkRookShortage / EarnKey)
                {
                    if (!MyTrace)
                    {
                        Ranch += Time.deltaTime;
                    }
                    yield return null;
                }
                //�����µ�Bingo��
                Hike.FightFocusInca(AkinInca);

                //�������ƶ�
                Hike.IbexInca();
            }
            else
            {
                yield return null;
            }
        }
    }

    /// <summary>
    /// ��ͣ��ѭ��
    /// ��������ʱ����
    /// </summary>
    public void Trace()
    {
        MyTrace = true;
        Hike.BetTreadCrash(false);
    }

    /// <summary>
    /// ������ѭ��
    /// �رմ���ʱ����
    /// </summary>
    public void Iodine()
    {
        MyTrace = false;
        Hike.BetTreadCrash(true);
    }

    /// <summary>
    /// �޸�ʱ�䱶��
    /// </summary>
    private void CandidRookKey(CleanerEarn m)
    {
        EarnKey = m.AlloyInt;

        Ranch = Hike.BubbleRookKey(YolkRookShortage);
    }

    /// <summary>
    /// ���ÿ�Ƭ����
    /// </summary>
    /// <param name="numbers"></param>
    public void BetEasyAcademy(List<int> numbers)
    {
        Fluke.BetEasyAcademy(numbers);
    }

    /// <summary>
    /// �õ����ڵ�Bingo��
    /// </summary>
    /// <returns></returns>
    public List<int> CatFocusKnead()
    {
        return Fluke.CatFocusKnead();
    }

    /// <summary>
    /// ���Ӽ�����
    /// </summary>
    /// <param name="count"></param>
    public void MudKnead(int count)
    {
        Fluke.MudFeeIncaRumen(count);   //�����ɼ�����
        StartCoroutine(FocusIncaAlgaFund());
    }

    /// <summary>
    /// �������ʱ Ӳ�ѱ���ǵ�����Ų��
    /// </summary>
    public void Stop(int ball)
    {
        Fluke.Stop(ball);
    }

    /// <summary>
    /// �õ�ʣ�������
    /// </summary>
    /// <returns></returns>
    public int CatPearIncaRumen()
    {
        return Fluke.CatBiographyKnead();
    }

    /// <summary>
    /// ���������
    /// </summary>
    public void UncarvedUsable()
    {
        transform.Find("TimeBarBG").DOScale(1, 0.2f);
        transform.Find("CurrBall").DOScale(1, 0.2f);
    }
}
