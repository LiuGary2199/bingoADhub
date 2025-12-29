using DG.Tweening;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ת�����
/// </summary>
public class ResilientBlink : LastUITroop
{
[UnityEngine.Serialization.FormerlySerializedAs("qiziYou")]    public SkeletonGraphic HelpFit; //�ұߵ����Ӷ���
[UnityEngine.Serialization.FormerlySerializedAs("qiziZuo")]    public SkeletonGraphic HelpJay; //��ߵ����Ӷ���
[UnityEngine.Serialization.FormerlySerializedAs("chouka")]    public SkeletonGraphic Easily; //�鿨����
[UnityEngine.Serialization.FormerlySerializedAs("coinsSprite")]
    public Sprite BouleSmooth;  //��ҽ���ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("diamondsSprite")]    public Sprite AlphabetSmooth;   //��ʯ����ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("daubSprite")]    public Sprite LinkSmooth;   //Daub����ͼƬ
[UnityEngine.Serialization.FormerlySerializedAs("daubMovePrefab")]
    public GameObject LinkIbexCenter;   //Daub�ƶ�Ԥ����

    private void Start()
    {
        //�ұߵ����Ӳ������볡������תΪ����idle����ѭ��
        HelpFit.AnimationState.Complete += (track) =>
        {
            if(track.Animation.Name == "in")
            {
                HelpFit.AnimationState.SetAnimation(0, "idle", true);
            }
        };
        //��ߵ����Ӳ������볡������תΪ����idle����ѭ��
        HelpJay.AnimationState.Complete += (track) =>
        {
            if (track.Animation.Name == "in")
            {
                HelpJay.AnimationState.SetAnimation(0, "idle", true);
            }
        };
    }

    public void Flue()
    {
        //��ת��ʱ��Ϸ��ͣ
        EasyMedical.CatPlethora().TraceEasy();
        Debug.Log("��ת��");

        //���㽱��
        string rewardName;
        int ImposeBut;
        int rewardMultiple;
        EasyMedical.CatPlethora().ResilientMedical.ResilientTycoon(out rewardName, out ImposeBut, out rewardMultiple);

        HelpFit.gameObject.SetActive(true);
        HelpJay.gameObject.SetActive(true);
        Easily.gameObject.SetActive(true);
        transform.GetComponent<Image>().color = new Color32(0, 0, 0, 146);

        //�÷��ƶ������ڵ�1֡
        Easily.AnimationState.SetAnimation(0, "purple_1", false);
        Easily.timeScale = 0;
        StartCoroutine(SuitCopyright(rewardName, ImposeBut, rewardMultiple));
    }

    private void OnDisable()
    {
        //�ر�ת��ʱ��Ϸ�ָ�
        EasyMedical.CatPlethora().IodineEasy();
        Debug.Log("�ر�ת�̣���Ϸ����");
        transform.Find("RewardObj/Reward").gameObject.SetActive(false); //���ؽ���
    }

    /// <summary>
    /// ���Ŷ���
    /// </summary>
    IEnumerator SuitCopyright(string rewardName, int rewardNum, int rewardMultiple)
    {
        //���������볡
        HelpFit.AnimationState.SetAnimation(0, "in", false);
        HelpJay.AnimationState.SetAnimation(0, "in", false);
        yield return new WaitForSeconds(0.7f);
        //���ų鿨����
        Easily.timeScale = 1;
        Debug.Log("���ų鿨����");
        yield return new WaitForSeconds(1.4f);
        PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_PickPoker);     //������Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
        //��ʾ����
        Transform rewardObj = transform.Find("RewardObj/Reward");
        transform.Find("Hit_1_Yellow").GetComponent<ParticleSystem>().Play();
        rewardObj.gameObject.SetActive(true); //��ʾ����

        EasyBlink gamePanel = UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>();  //������

        switch (rewardName)
        {
            case "Coins":
                rewardObj.Find("RewardImage").GetComponent<Image>().sprite = BouleSmooth;
                ContendEarn.CatPlethora().Harsh += rewardNum * rewardMultiple;
                TallCouldFungal.CatPlethora().WaveCould("1008", "0", (rewardNum * rewardMultiple).ToString());     //�������ƽ��������
                rewardObj.Find("RewardNumber").GetComponent<Text>().text = (rewardNum * rewardMultiple).ToString();
                rewardObj.Find("RewardImage").GetComponent<Image>().SetNativeSize(); //����ͼƬ��С
                rewardObj.GetComponent<Animator>().Play("Reward_in");
                PinonKea.CatPlethora().SuitHalite(PinonZone.UIMusic.SFX_GetCoin);     //������Ч
                BoastMedical.CatPlethora().Boast(ShakeType.Hard);
                //�ر�ҳ��
                yield return new WaitForSeconds(1f);
                StartCoroutine(RoostBlink());
                yield return new WaitForSeconds(1.2f);
                //��ҷɶ�Ч
                GameObject coinsFly = EasyOrangeSack.CatPlethora().CatEon("FlyCoins", gamePanel.BouleCenter);
                coinsFly.transform.SetParent(transform.parent, false);
                coinsFly.transform.position = transform.position;
                coinsFly.transform.localScale = Vector3.one;
                coinsFly.transform.Find("SkeletonUtility-SkeletonRoot/root/control").position = gamePanel.CatVaryCap().position;
                coinsFly.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
                
                break;
            case "Diamonds":
                rewardObj.Find("RewardImage").GetComponent<Image>().sprite = AlphabetSmooth;
                //�������ʯ�������򿪽�������
                int rewardValue = EasyUtility.SaturateToxic(rewardNum * rewardMultiple);    //���㽱������
                rewardObj.Find("RewardNumber").GetComponent<Text>().text = rewardValue.ToString();
                rewardObj.Find("RewardImage").GetComponent<Image>().SetNativeSize(); //����ͼƬ��С
                rewardObj.GetComponent<Animator>().Play("Reward_in");
                StartCoroutine(MoatTycoonBlink(rewardName, rewardValue));
                break;
            case "Daub":
                rewardObj.Find("RewardImage").GetComponent<Image>().sprite = LinkSmooth;
                rewardObj.Find("RewardNumber").GetComponent<Text>().text = (rewardNum * rewardMultiple).ToString();
                TallCouldFungal.CatPlethora().WaveCould("1008", "2", (rewardNum * rewardMultiple).ToString());     //�������ƽ�����Daub
                rewardObj.Find("RewardImage").GetComponent<Image>().SetNativeSize(); //����ͼƬ��С
                rewardObj.GetComponent<Animator>().Play("Reward_in");
                //�ر�ҳ��
                yield return new WaitForSeconds(1f);
                StartCoroutine(RoostBlink());
                yield return new WaitForSeconds(1.2f);
                //Daub�ƶ�
                List<EasyWake> daubGrids = EasyMedical.CatPlethora().ContractorMedical.CatStopChant(rewardNum);
                Debug.Log("Daub�ƶ� ������" + daubGrids.Count);
                for (int i = 0; i < daubGrids.Count; i++)
                {
                    int index = i;
                    Transform daub = EasyOrangeSack.CatPlethora().CatEon("DaubMove", LinkIbexCenter).transform;
                    daub.SetParent(transform.parent, false);
                    daub.position = transform.Find("RewardObj/Reward/RewardImage").position;
                    daub.localScale = Vector3.one;
                    //��Ҫ�ɵ��ĸ���ת��ΪUI����
                    Vector3 endPos = EasyUtility.SolarTrendWeUI(daubGrids[i].transform);
                    daub.DOMove(endPos, 0.5f).OnComplete(() =>
                    {
                        daubGrids[index].GetComponent<EasyWake>().Stop();
                        EasyMedical.CatPlethora().FocusIncaOvershadow.Stop(daubGrids[index].Attach);
                        EasyOrangeSack.CatPlethora().ChewEon(daub.name, daub.gameObject);
                    });
                }
                break;
            default:
                Debug.LogError("�������ʹ���");
                break;
        }
        
    }

    /// <summary>
    /// �ر�ҳ��
    /// </summary>
    IEnumerator RoostBlink()
    {
        HelpFit.AnimationState.SetAnimation(0, "end", false);
        HelpJay.AnimationState.SetAnimation(0, "end", false);
        Easily.AnimationState.SetAnimation(0, "purple_end", false);

        transform.GetComponent<Image>().DOFade(0, 0.5f);
        yield return new WaitForSeconds(1f);

        //Close();
        Haul();
        yield return new WaitForSeconds(0.2f);
        Roost();
    }

    public void Roost()
    {
        UIMedical.CatPlethora().RoostOrInsectUITroop(gameObject.name);

        //����ǵ�һ�ξ���ʾ����
        if (PlayerPrefs.GetInt("appraise", 0) == 0 && !SpinalAnew.OrPanic())
        {
            PlayerPrefs.SetInt("appraise", 1);
            UIMedical.CatPlethora().AvidUITroop(nameof(VeryOrHaunt)).GetComponent<VeryOrHaunt>();
        }
    }

    /// <summary>
    /// �ӳٴ򿪽������
    /// </summary>
    /// <param name="rewardName"></param>
    /// <param name="rewardValue"></param>
    /// <returns></returns>
    IEnumerator MoatTycoonBlink(string rewardName, int rewardValue)
    {
        yield return new WaitForSeconds(0.8f);
        GameObject trPopup = UIMedical.CatPlethora().AvidUITroop(nameof(ResilientTycoonHaunt));    //�򿪽�������
        trPopup.GetComponent<ResilientTycoonHaunt>().AvidTycoon(rewardName, rewardValue);
    }

    void Haul()
    {
        HelpFit.gameObject.SetActive(false);
        HelpJay.gameObject.SetActive(false);
        Easily.gameObject.SetActive(false);
    }
}
