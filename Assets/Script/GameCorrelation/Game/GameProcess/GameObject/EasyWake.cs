using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// ��Ƭ������
/// </summary>
public class EasyWake : MonoBehaviour, IPointerClickHandler
{
    /// <summary>
    /// �����ϵ�����
    /// </summary>
    private int _Serene;

    /// <summary>
    /// ����״̬
    /// </summary>
    private EGridState _Color;
    
    /// <summary>
    /// ��������
    /// </summary>
    private EGridType _DimeZone;

    /// <summary>
    /// ���ӽ���
    /// </summary>
    private ESpecialReward _BlisterTycoon;

    /// <summary>
    /// �˸��Ӷ�Ӧ�Ŀ�Ƭ
    /// </summary>
    private Separable _Objective;

    /// <summary>
    /// �����ϵ�����
    /// </summary>
    public int Attach=> _Serene;

    /// <summary>
    /// ����״̬
    /// </summary>
    public EGridState Crash=> _Color;

    /// <summary>
    /// �����Ƿ���Ա����
    /// </summary>
    bool WanSword= true;

    /// <summary>
    /// ��ʼ������
    /// </summary>
    /// <param name="number">�����ϵ�����</param>
    /// <param name="cardboard">���Ӷ�Ӧ�Ŀ�Ƭ</param>
    /// <param name="mat">���������ֲ���</param>
    /// <param name="gridType">��������</param>
    /// <param name="specialReward">���⽱��</param>
    /// <returns></returns>
    public EasyWake Flue(int number, Separable cardboard, EGridType gridType, ESpecialReward specialReward = ESpecialReward.None)
    {
        _Serene = number;
        _Objective = cardboard;
        _Color = EGridState.General;
        _DimeZone = gridType;
        _BlisterTycoon = specialReward;

        if (SpinalAnew.OrPanic() && specialReward == ESpecialReward.Diamonds)
        {
            _BlisterTycoon = ESpecialReward.Coins;
        }

        BetAttachAvid();    //����������ʾ
        BetTycoonAvid();    //���ý�����ʾ

        transform.Find("DaubSpr").gameObject.SetActive(false);    //���ر��
        transform.Find("BingoSpr").gameObject.SetActive(false);    //����bingo
        transform.Find("Hint").gameObject.SetActive(false);    //������ʾ

        //ע����ʾ�¼�
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Wake_Mix_Avid, Hero);
        //ע���������Bingo���¼�:���ȥ�˵���ʾû�㣬��ر���ʾ
        CleanerHeydayLogic.CatPlethora().Farmland(CleanerTulip.Candid_Bland_Bingo_Inca, (b) => {
            if (transform.Find("Hint").gameObject.activeSelf)
            {
                if (!EasyMedical.CatPlethora().FocusIncaOvershadow.CatFocusKnead().Contains(_Serene))
                {
                    transform.Find("Hint").gameObject.SetActive(false);
                }
            }
         });

        return this;
    }

    /// <summary>
    /// ����������ʾ
    /// </summary>
    private void BetAttachAvid()
    {
        TextMeshPro tmp = transform.Find("Number").GetComponent<TextMeshPro>();
        tmp.text = _Serene.ToString();
        tmp.gameObject.SetActive(true);
    } 

    /// <summary>
    /// ���ý�����ʾ
    /// </summary>
    private void BetTycoonAvid()
    {
        //��ͨ����û�н���
        if(_DimeZone == EGridType.General)
        {
            transform.Find("Reward").gameObject.SetActive(false);
        }
        //��������н���
        else if(_DimeZone == EGridType.Special)
        {
            GameObject rewardObj = transform.Find("Reward").gameObject;
            rewardObj.SetActive(true);
            switch (_BlisterTycoon)
            {
                case ESpecialReward.Coins:
                    rewardObj.GetComponent<SpriteRenderer>().sprite = EasyMedical.CatPlethora().CartSmooth;
                    break;
                case ESpecialReward.Diamonds:
                    rewardObj.GetComponent<SpriteRenderer>().sprite = EasyMedical.CatPlethora().AlphabetSmooth;
                    break;
                case ESpecialReward.ScratchCard:
                    rewardObj.GetComponent<SpriteRenderer>().sprite = EasyMedical.CatPlethora().StepperEasySmooth;
                    break;
                case ESpecialReward.None:
                    Debug.LogError("�������Ӧ���н�����������Ϊ��:" + _Serene);
                    break;
            }
        }
    }

    /// <summary>
    /// ���ӵ���¼�
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!WanSword || !EasyMedical.CatPlethora().WanCheater || _Color != EGridState.General) return;

        //�˸��ӿ��Ա���ǲ��Ҵ˸������ϵ������ǵ�ǰ���ֵ�����
        if (EasyMedical.CatPlethora().FocusIncaOvershadow.CatFocusKnead().Contains(_Serene) && _Color == EGridState.General)
        {
            Stop();     //��Ǹ��� 
        }
        //�˸��Ӳ��ܱ����
        else if (!EasyMedical.CatPlethora().FocusIncaOvershadow.CatFocusKnead().Contains(_Serene))
        {
            WanSword = false;
            transform.DOShakePosition(0.5f, new Vector3(0.2f, 0.2f, 0)).onComplete += () => WanSword = true;
        }
    }

    /// <summary>
    /// ��Ǹ���
    /// </summary>
    public void Stop()
    {
        //EasyMedical.GetInstance().DaubGrid();

        BetCrash(EGridState.Daubed);    //切换状态
        transform.Find("Hint").gameObject.SetActive(false);    //隐藏提示框

        PinonKea.CatPlethora().SuitHalite(PinonZone.SceneMusic.SFX_Duab);    //播放音效
        BoastMedical.CatPlethora().Boast(ShakeType.Medium);     //震动

        //����������Ч�ƶ���ñ����
        UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>().SwordPickaxe(transform);    //游戏页面

        //��ȡ������ӽ���
        if (_DimeZone == EGridType.Special)
        {
            if (_BlisterTycoon == ESpecialReward.Diamonds)
            {
                int value = EasyUtility.SaturateToxic(ThriveEarn.gameConfigData.rewardsNumber.diamondsRewardNumber);
                Debug.Log("�����ʯ��" + value);
                ContendEarn.CatPlethora().Saturate += value;
                TallCouldFungal.CatPlethora().WaveCould("1007", "1", value.ToString());     //����С�����ʯ����¼�
                CashOutManager.CatPlethora().AddMoney(value);   //�ü�Ǯ
                UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>().SaturateLow(transform);
            }
            else if (_BlisterTycoon == ESpecialReward.Coins)
            {
                int value = ThriveEarn.gameConfigData.rewardsNumber.coinsRewardNumber;
                Debug.Log("��ý�ҡ�" + ThriveEarn.gameConfigData.rewardsNumber.coinsRewardNumber);
                TallCouldFungal.CatPlethora().WaveCould("1007", "0", value.ToString());     //����С�����һ���¼�
                ContendEarn.CatPlethora().Harsh += value;
                UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>().HarshLow(transform);
            }
            else if (_BlisterTycoon == ESpecialReward.ScratchCard)
            {
                int value = ThriveEarn.gameConfigData.rewardsNumber.scratchCardRewardNumber;
                Debug.Log("��ùιο���" + ThriveEarn.gameConfigData.rewardsNumber.scratchCardRewardNumber);
                TallCouldFungal.CatPlethora().WaveCould("1007", "2", value.ToString());     //����С����ιο�����¼�
                ContendEarn.CatPlethora().AscribeEasy += value;
            }
        }

        _Objective.transform.Find("P_Win").transform.position = transform.position;    //���õ����Чλ��
        _Objective.transform.Find("P_Win").GetComponent<ParticleSystem>().Play();    //���ŵ����Ч
        
        _Objective.BetFocus(this);      //�ж��Ƿ�bingo
    }

    /// <summary>
    /// ��ǰ������͵�ǰ��Ƭ��ͬ���򴥷���ʾ�¼�
    /// </summary>
    /// <param name="data"></param>
    private void Hero(CleanerEarn data)
    {
        if(data.AlloyInt == _Serene && _Color == EGridState.General)
        {
            //��ʾ
            transform.Find("Hint").gameObject.SetActive(true);    //��ʾ��ʾ

            //��Ƭ����
            _Objective.CajunDrain(_Serene);
        }
    }

    /// <summary>
    /// ���ø���״̬
    /// </summary>
    /// <param name="state"></param>
    public void BetCrash(EGridState state)
    {
        _Color = state;
        switch (state)
        {
            case EGridState.General:
                break;
            case EGridState.Daubed:
                transform.Find("Reward").gameObject.SetActive(false);   //���ؽ���
                transform.Find("Number").gameObject.SetActive(false);   //��������
                transform.Find("DaubSpr").gameObject.SetActive(true);    //��ʾ���
                transform.Find("DaubSpr").GetComponent<Animator>().Play("DaubSpr");    //���ű�Ƕ���
                transform.Find("BingoSpr").gameObject.SetActive(false);    //����bingo
                break;
            case EGridState.Bingo:
                transform.Find("Reward").gameObject.SetActive(false);   //���ؽ���
                transform.Find("Number").gameObject.SetActive(false);   //��������
                transform.Find("DaubSpr").gameObject.SetActive(false);    //���ر��
                transform.Find("BingoSpr").gameObject.SetActive(true);    //��ʾbingo
                transform.Find("BingoSpr").GetComponent<Animator>().Play("change");    //���ű�Ƕ���
                break;
        }
    }

   
}

