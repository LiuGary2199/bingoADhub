using DG.Tweening;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

/// <summary>
/// ����������
/// </summary>
public class SunlitOvershadow : MonoBehaviour
{
    /// <summary>
    /// �������ֵ
    /// </summary>
    private int AgeSunlit;
[UnityEngine.Serialization.FormerlySerializedAs("energyCount")]
    /// <summary>
    /// ����ֵ
    /// </summary>
    public int FleshyRumen= 0;
[UnityEngine.Serialization.FormerlySerializedAs("hat")]
    public SkeletonGraphic Mat;   //ħ��ñ�Ӷ���
[UnityEngine.Serialization.FormerlySerializedAs("magicHitTimeLine")]    public PlayableDirector TotalEndRookLine;   //ħ��ñ��TimeLine


    // 旋转动画的Tween对象
    private Tween rotateTween;

    [Header("旋转设置")]
    [Tooltip("待机状态下的旋转速度 (度/秒)")]
    public float idleSpeed = 10f;

    [Tooltip("激活状态下的初始快速旋转速度 (度/秒)")]
    public float activeStartSpeed = 180f;

    [Tooltip("减速过程的持续时间 (秒)")]
    public float decelerationDuration = 5f;

    public GameObject spinimage;

    public GameObject Fx_Hit;

    public GameObject Fx_ChangeSpinAni;

    public GameObject Fx_Star;

    public List<GameObject> Spinimagelist;

    Vector3[] SpineStartPos;

    public SkeletonGraphic ChangeAni;


    private Vector3 FlowerGroupStartPos;

    private void Start()
    {
        FlowerGroupStartPos = spinimage.transform.position;
        SpineStartPos = new Vector3[Spinimagelist.Count];

        // 遍历列表，将每个物体的位置添加到数组
        for (int i = 0; i < Spinimagelist.Count; i++)
        {
            // 确保列表中的元素不为null
            if (Spinimagelist[i] != null)
            {
                SpineStartPos[i] = Spinimagelist[i].transform.position;
            }
            else
            {
                // 处理null元素的情况，这里使用默认值
                SpineStartPos[i] = Vector3.zero;
            }
        }

        Mat.AnimationState.Complete += (t) =>
        {
            if (t.Animation.Name == "click_1")
            {
                Mat.AnimationState.SetAnimation(0, "collect_1_idle", true);
            }
            if (t.Animation.Name == "click_2")
            {
                Mat.AnimationState.SetAnimation(0, "collect_2_idle", true);
            }
            if (t.Animation.Name == "click_3")
            {
                Mat.AnimationState.SetAnimation(0, "collect_3_idle", true);
            }
            if (t.Animation.Name == "click_4")
            {
                Mat.AnimationState.SetAnimation(0, "collect_4_idle", false);
            }
        };

    }

    public void Flue()
    {
        AgeSunlit = ThriveEarn.gameConfigData.maxEnergyCounting;
        FocusSunlit();

        //�Ƴ��ɼ���
        CleanerHeydayLogic.CatPlethora().TethysLay("DaubGrid");
        //ע���¼�
        CleanerHeydayLogic.CatPlethora().Farmland("DaubGrid", MudSunlit);
    }

    /// <summary>
    /// ��������
    /// </summary>
    public void FocusSunlit()
    {
        FleshyRumen = 0;
        EasyMedical.CatPlethora().PeepAvidResilient = false;
        Mat.AnimationState.SetAnimation(0, "collect_0_idle", true);
        if (SpineStartPos != null)
        {
            ReflashSpineImage(SpineStartPos);
        }
    }

    /// <summary>
    /// ��������
    /// </summary>
    private void MudSunlit(CleanerEarn data)
    {
        FleshyRumen++;  //����������

        if (FleshyRumen < AgeSunlit)
        {
            EasyMedical.CatPlethora().PeepAvidResilient = false;    //����Ҫ��ʾת��
            SpinLevelAni(FleshyRumen);
            //Mat.AnimationState.SetAnimation(0, $"click_{FleshyRumen}", false);     //���Ŷ���
        }
        else
        {
            EasyMedical.CatPlethora().PeepAvidResilient = true;     //��Ҫ��ʾת��
            SpinLevelAni(FleshyRumen, () => 
            {
                CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Avid_Resilient_Blink);
                ChangeAni.AnimationState.SetAnimation(1, "play", false);
            });
        }
    }


    public void ImageRotate() 
    {

    }

    /// <summary>
    /// 开始待机状态的缓慢旋转
    /// </summary>
    private void StartIdleRotation()
    {
        // 停止任何现有的旋转动画
        rotateTween?.Kill();

        // 创建一个无限循环的旋转动画，使用待机速度
        rotateTween = spinimage.transform.DORotate(Vector3.forward * 360, 360 / idleSpeed, RotateMode.LocalAxisAdd)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);
    }

    /// <summary>
    /// 激活转盘的快速旋转然后减速
    /// </summary>
    public void ActivateTurntable()
    {
        // 停止当前的旋转动画
        rotateTween?.Kill();
        rotateTween = spinimage.transform.DOScale(0.8f, 0.15f).OnComplete(() =>
        {
            spinimage.transform.DOScale(1.2f, 0.1f).OnComplete(()=> 
            {
                spinimage.transform.DOScale(1f, 0.08f);
            });

        });
    }


    public void SpinLevelAni(int i,System.Action finish=null) 
    {
        GameObject item = Spinimagelist[i-1];
        Vector3 StartPos = item.transform.position;
        Vector3 endPos = new Vector3(StartPos.x + Random.Range(-0.7f, 0.7f), StartPos.y - 1, StartPos.z);
        Vector3[] levelanipath = BezierUtils.GetBeizerList(StartPos, new Vector3((StartPos.x+ endPos.x)/2, StartPos.y+1, StartPos.z), endPos, 10);
        item.transform.DOPath(levelanipath, 0.8f).SetEase(Ease.Linear).OnComplete(()=> 
        {
            finish();
        });
        item.transform.DORotate(new Vector3(0, 0, 180), 0.7f);
        item.GetComponent<Image>().DOFade(0, 0.5f).SetDelay(0.5f);
    }

    public void ReflashSpineImage(Vector3[] startpos) 
    {
        for (int i = 0; i < Spinimagelist.Count; i++)
        {
            GameObject item = Spinimagelist[i];
            item.transform.position = startpos[i];
            item.transform.eulerAngles = new Vector3(0, 0, 0);
            item.GetComponent<Image>().color = new Color(1, 1, 1, 1);
        }    
    }


    public void Bigwinani(GameObject item,System.Action finish =null)
    {
        Fx_Star.SetActive(true);
        EasyMedical.CatPlethora().TraceEasy();  //游戏暂停 不允许再点了

        item.transform.DOScale(0.8f, 0.4f).OnComplete(() =>
        {
            item.transform.DOMoveY(FlowerGroupStartPos.y + 1f, 0.4f);
            item.transform.DOScale(1.2f, 0.3f).OnComplete(() =>
            {
                item.transform.DORotate(new Vector3(0, 0, 360), 0.4f, RotateMode.FastBeyond360).SetEase(Ease.Linear);
                item.transform.DOScale(1.3f, 0.3f).OnComplete(() =>
                {
                    item.transform.DOScale(0.6f, 0.1f).OnComplete(() =>
                    {
                        UIMedical.CatPlethora().AvidUITroop(nameof(TransitionPanel));
                        TransitionPanel.instance.TransitionScene(() =>
                        {
                            ReflashSpineImage(SpineStartPos);
                            finish();
                        });
                        Fx_ChangeSpinAni.SetActive(true);
                        item.transform.DOScale(1f, 0.1f).OnComplete(() =>
                        {
                            item.transform.DOMove(FlowerGroupStartPos, 0.1f).SetDelay(0.3f).OnComplete(() => 
                            {
                                ReflashSpineImage(SpineStartPos);
                            });
                            
                        });
                    });
                });
            });
        });


    }
}
