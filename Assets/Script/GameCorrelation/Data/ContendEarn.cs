using UnityEngine;

/// <summary>
/// �浵����
/// </summary>
public class ContendEarn : Imbalance<ContendEarn>
{
    /// <summary>
    /// �������
    /// </summary>
    public int Harsh    {
        get 
        {
            //TODO:�ӷ�������ȡ
            return PortEarnMedical.CatLow("Coins");
        }
        set 
        {
            PortEarnMedical.BetLow("Coins", value);
            
            CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Harsh_But);   //������Ϣ֪ͨ��������仯
        }
    }

    /// <summary>
    /// ��ʯ��ת�����ң�
    /// </summary>
    public int Saturate    {
        get
        {
            //TODO:�ӷ�������ȡ
            return PortEarnMedical.CatLow("Diamonds");
        }
        set
        {
            PortEarnMedical.BetLow("Diamonds", value);

            CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Saturate_But);   //������Ϣ֪ͨ��ʯ�����仯
        }
    }

    /// <summary>
    /// �ιο�
    /// </summary>
    public int AscribeEasy    {
        get
        {
            //TODO:�ӷ�������ȡ
            return PortEarnMedical.CatLow("ScratchCard");
        }
        set
        {
            //TODO:���浽������
            PortEarnMedical.BetLow("ScratchCard", value);
            CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_AscribeEasy_But);   //������Ϣ֪ͨ�ιο������仯
        }
    }
}