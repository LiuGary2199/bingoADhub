using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// ��Ƭ��
/// </summary>
public class Separable : MonoBehaviour
{
    /// <summary>
    /// ��Ƭ�����ݽṹ
    /// </summary>
    private EasyWake[,] Among;

    /// <summary>
    /// ��Ƭ���ֳ�
    /// </summary>
    private Dictionary<int, List<int>> SereneSack;

    private int DressRumen;  //Bingo������

    private Animator WhoseLight;  //ɨ�⶯��
[UnityEngine.Serialization.FormerlySerializedAs("collectEffectPrefab")]
    public GameObject DisgustHaliteCenter;  //Daub��Ч
[UnityEngine.Serialization.FormerlySerializedAs("bingoWinAnim")]    public PlayableDirector DressWinInch;  //Bingo����

    private void Start()
    {
        //bingo����������Ϻ���ʾ�������
        DressWinInch.stopped += (d) =>
        {
            EasyMedical.CatPlethora().FocusRelieveMedical.ElementFocusTycoon();
            DressWinInch.gameObject.SetActive(false);
        };
    }

    /// <summary>
    /// �������
    /// </summary>
    /// <param name="materialIndex"></param>
    public void Flue()
    {
        WhoseLight = GetComponent<Animator>();

        //Ϊ������ֵ
        Among = new EasyWake[5, 5];
        SereneSack = new Dictionary<int, List<int>>()
        {
            {0, new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 } },
            {1, new List<int>() { 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 } },
            {2, new List<int>() { 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45 } },
            {3, new List<int>() { 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60 } },
            {4, new List<int>() { 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75 } },
        };
        DressRumen = 0;  //Bingo������

        //��Ҫ��ʾ�Ķ������س�ʼ״̬
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).name != "EasyWake") continue;
            transform.GetChild(i).Find("Reward").gameObject.SetActive(true);  
            transform.GetChild(i).Find("Number").gameObject.SetActive(true);
        }

        FlueChant();
    }

    /// <summary>
    /// ��ʼ����Ƭ����
    /// </summary>
    private void FlueChant()
    {
        int childCount = transform.childCount;  //�õ������������
        for (int i = 0; i < childCount; i++)
        {
            if (transform.GetChild(i).GetComponent<EasyWake>())
            {
                int Serene= CatWhenceAttach(i % 5);  //��ȡ�������
                //��ʼ����Ƭ����
                EGridType gridType = WakeZoneAxVarnish();  //���ݰٷֱȻ�ȡ���ӵ�����
                ESpecialReward specialReward = gridType == EGridType.Special ? MimeticTycoonAxSatire() : ESpecialReward.None;  //����Ȩ�ػ�ȡ���ӽ�������
                Among[i / 5, i % 5] = transform.GetChild(i).GetComponent<EasyWake>().Flue(Serene, this, gridType, specialReward);
            }
        }
    }

    /// <summary>
    /// ��ȡ�������
    /// </summary>
    /// <param name="col">��</param>
    /// <returns></returns>
    private int CatWhenceAttach(int col)
    {
        int index = Random.Range(0, SereneSack[col].Count);
        int Serene= SereneSack[col][index];
        SereneSack[col].RemoveAt(index);    //�Ƴ��Ѿ�ʹ�õ�����
        return Serene;
    }

    /// <summary>
    /// ���ݰٷֱȻ�ȡ���ӵ�����
    /// </summary>
    /// <returns></returns>
    private EGridType WakeZoneAxVarnish()
    {
        float percent = Random.Range(0f, 100f);
        switch (ThriveEarn.cardCount)
        {
            case 1:
                if(percent < ThriveEarn.gameConfigData.specialGridPercentage[0])
                    return EGridType.Special;
                else
                    return EGridType.General;
            case 2:
                if (percent < ThriveEarn.gameConfigData.specialGridPercentage[1])
                    return EGridType.Special;
                else
                    return EGridType.General;
            case 4:
                if (percent < ThriveEarn.gameConfigData.specialGridPercentage[2])
                    return EGridType.Special;
                else
                    return EGridType.General;
            default:
                Debug.LogError("��Ƭ��������");
                return EGridType.General;
        }
    }

    /// <summary>
    /// ����Ȩ�ػ�ȡ���ӽ�������
    /// </summary>
    /// <returns></returns>
    private ESpecialReward MimeticTycoonAxSatire()
    {
        SpecialGridWeight Before;
        switch (ThriveEarn.cardCount)
        {
            case 1:
                Before = ThriveEarn.gameConfigData.specialGridList["1card"];
                break;
            case 2:
                Before = ThriveEarn.gameConfigData.specialGridList["2card"];
                break;
            case 4:
                Before = ThriveEarn.gameConfigData.specialGridList["4card"];
                break;
            default:
                Debug.LogError("��Ƭ��������");
                return ESpecialReward.None;
        }
        float allWeight = Before.diamondsWeight + Before.coinsWeight+ Before.scratchCardWeight;
        float randomWeight = Random.Range(0f, allWeight);
        if (randomWeight < Before.diamondsWeight)
            return ESpecialReward.Diamonds;
        else if (randomWeight < Before.diamondsWeight + Before.coinsWeight)
            return ESpecialReward.Coins;
        else if (randomWeight < Before.diamondsWeight + Before.coinsWeight + Before.scratchCardWeight)
            return ESpecialReward.ScratchCard;
        else
            Debug.LogError("����, ������ӱ���Ҫ�н���");
            return ESpecialReward.None;
    }

    /// <summary>
    /// �ж��Ƿ�Bingo
    /// </summary>
    /// <param name="currentGrid">���µĵ���ĸ���</param>
    /// <param name="bingoGrids">Bingo�ĸ��Ӽ���</param>
    /// <param name="bingoCountInRound">����Bingo������</param>
    /// <returns>������¸��Ӻ��Ƿ�Bingo</returns>
    private bool OrFocus(EasyWake currentGrid,out List<EasyWake> bingoGrids, out int bingoCountInRound)
    {
        bingoGrids = new List<EasyWake>();  //��ʼ��Bingo�ĸ��Ӽ���
        bingoCountInRound = 0;  //��ʼ������Bingo������

        int row = currentGrid.transform.GetSiblingIndex() / 5;  //��ȡ��
        int col = currentGrid.transform.GetSiblingIndex() % 5;  //��ȡ��

        bool isRowBingo = true;  //��Bingo
        bool isColBingo = true;  //��Bingo
        bool isDiagonalBingo = true;  //���Խ���Bingo
        bool isReverseDiagonalBingo = true;  //���Խ���Bingo

        //�ж��Ƿ�����Bingo
        for(int i = 0; i < 5; i++)
        {
            //���һ�и��Ӵ�������һ������û�б����Ҳû��bingo��������Bingo
            if (Among[row, i].Crash == EGridState.General)
            {
                isRowBingo = false;
            }
            //���һ�и��Ӵ�������һ������û�б����Ҳû��bingo��������Bingo
            if (Among[i, col].Crash == EGridState.General)
            {
                isColBingo = false;
            }
            //������Ӳ������Խ����ϻ������Խ��ߴ���û�б����Ҳû��bingo�ĸ����������Խ���Bingo
            if(row != col || Among[i, i].Crash == EGridState.General)
            {
                isDiagonalBingo = false;
            }
            //������Ӳ��ڸ��Խ����ϻ��߸��Խ��ߴ���û�б����Ҳû��bingo�ĸ������㸱�Խ���Bingo
            if (row != 4 - col || Among[i, 4 - i].Crash == EGridState.General)
            {
                isReverseDiagonalBingo = false;
            }
        }

        //����Bingo�ĸ��Ӽ���Bingo�ĸ��Ӽ���
        if (isRowBingo)
        {
            DressRumen++;   //���bingo��bingo��+1
            bingoCountInRound++;
            for (int i = 0; i < 5; i++)
            {
                if(!bingoGrids.Contains(Among[row, i]))
                {
                    bingoGrids.Add(Among[row, i]);
                } 
            }
        }
        //����Bingo�ĸ��Ӽ���Bingo�ĸ��Ӽ���
        if (isColBingo)
        {
            DressRumen++;   //���bingo��bingo��+1
            bingoCountInRound++;
            for (int i = 0; i < 5; i++)
            {
                if (!bingoGrids.Contains(Among[i, col]))
                {
                    bingoGrids.Add(Among[i, col]);
                }
            }
        }
        //�����Խ���Bingo�ĸ��Ӽ���Bingo�ĸ��Ӽ���
        if (isDiagonalBingo)
        {
            DressRumen++;   //���bingo��bingo��+1
            bingoCountInRound++;
            for (int i = 0; i < 5; i++)
            {
                if (!bingoGrids.Contains(Among[i, i]))
                {
                    bingoGrids.Add(Among[i, i]);
                }
            }
        }
        //�����Խ���Bingo�ĸ��Ӽ���Bingo�ĸ��Ӽ���
        if (isReverseDiagonalBingo)
        {
            DressRumen++;   //���bingo��bingo��+1
            bingoCountInRound++;
            for (int i = 0; i < 5; i++)
            {
                if (!bingoGrids.Contains(Among[i, 4 - i]))
                {
                    bingoGrids.Add(Among[i, 4 - i]);
                }
            }
        }

        return isRowBingo || isColBingo || isDiagonalBingo || isReverseDiagonalBingo;
    }

    /// <summary>
    /// ����bingo
    /// </summary>
    /// <param name="currentGrid"></param>
    public void BetFocus(EasyWake currentGrid)
    {
        List<EasyWake> bingoGrids;
        int bingoCountInRound;
        if (OrFocus(currentGrid, out bingoGrids, out bingoCountInRound))
        {
            EasyMedical.CatPlethora().TraceEasy();  //��Ϸ����ͣ
            UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>().BetCandidMiteSadImpenetrable(false);  //Bingoʱ�����л�ҳ
            //���غ������˼���Bingo
            SpeckMedical.CatPlethora().CapAPush("FinishBingos", bingoCountInRound);
            CashOutManager.CatPlethora().AddTaskValue("getbingo", bingoCountInRound);   //�ճ���������
            PinonKea.CatPlethora().SuitHalite(PinonZone.SceneMusic.SFX_BingoAct);  //����BingoAct��Ч
            BoastMedical.CatPlethora().Boast(ShakeType.Soft);
            //����Bingoת������
            foreach (EasyWake grid in bingoGrids)
            {
                grid.BetCrash(EGridState.Bingo);
            }
            //����Bingo����
            EasyMedical.CatPlethora().MyAchingly = true;    //��ʱ������Bingo״̬
            StartCoroutine(SuitFocusInch());
        }

        //�ж��Ƿ���Finish
        if (DressRumen >= ThriveEarn.gameConfigData.cardFinishBingoCount)
        {
            Debug.Log("��ƬFinish");
        }
    }

    /// <summary>
    /// ��0.5��󲥷�Bingo����
    /// </summary>
    /// <returns></returns>
    IEnumerator SuitFocusInch()
    {
        yield return new WaitForSeconds(0.7f);
        PinonKea.CatPlethora().SuitHalite(PinonZone.SceneMusic.SFX_Bingo);  //����Bingo��Ч
        BoastMedical.CatPlethora().Boast(ShakeType.Hard);
        DressWinInch.gameObject.SetActive(true);  //��ʾbingo����
        DressWinInch.Play();    //bingo��������
        yield return new WaitForSeconds(2f);
        UIMedical.CatPlethora().CatBlinkAxCook(nameof(EasyBlink)).GetComponent<EasyBlink>().BetCandidMiteSadImpenetrable(true);  //Bingo�������л�ҳ
    }

    /// <summary>
    /// ��ȡ��������
    /// </summary>
    /// <returns></returns>
    public List<int> CatLayAcademy()
    {
        List<int> numbers = new List<int>();
        for (int i = 0; i < Among.GetLength(0); i++)
        {
            for (int j = 0; j < Among.GetLength(1); j++)
            {
                numbers.Add(Among[i, j].Attach);
            }
        }
        return numbers;
    }

    /// <summary>
    /// ��ȡBingo��
    /// </summary>
    /// <returns></returns>
    public int CatFocusAttach()
    {
        return DressRumen;
    }

    /// <summary>
    /// ��ȡ����δ����ǵĸ���
    /// ����������
    /// </summary>
    /// <returns>����δ����ǵĸ���</returns>
    public List<EasyWake> CatIntenseChant()
    {
        List<EasyWake> list = new List<EasyWake>();

        for (int i = 0; i < Among.GetLength(0); i++)
        {
            for(int j = 0; j < Among.GetLength(1); j++)
            {
                if(Among[i, j].Crash == EGridState.General)
                {
                    list.Add(Among[i, j]);
                }
            }
        }
        
        return list;
    }

    /// <summary>
    /// ɨ�⶯��
    /// </summary>
    public void CajunDrain(int number)
    {
        if(number <= 15)
        {
            WhoseLight.Play("Cardboard_sg_red");
        }
        else if(number <= 30)
        {
            WhoseLight.Play("Cardboard_sg_orange");
        }
        else if(number <= 45)
        {
            WhoseLight.Play("Cardboard_sg_green");
        }
        else if(number <= 60)
        {
            WhoseLight.Play("Cardboard_sg_blue");
        }
        else if(number <= 75)
        {
            WhoseLight.Play("Cardboard_sg_purple");
        }
    }
}
