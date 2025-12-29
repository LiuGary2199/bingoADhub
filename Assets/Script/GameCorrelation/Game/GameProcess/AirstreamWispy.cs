/// <summary>
/// ����ʣ�࿨������
/// </summary>
public class AirstreamWispy : Imbalance<AirstreamWispy>
{
    /// <summary>
    /// ÿ�����������
    /// </summary>
    private const int MAX_CARDS= 10;
    private bool MyFlue= false;    //�Ƿ��ʼ��

    /// <summary>
    /// ��ȡ���������
    /// </summary>
    private string CatBoilChip()
    {
        string currDate = ChipMimetic.BoilRookOutlet();
        return currDate;
    }

    /// <summary>
    /// ��ʼ��
    /// </summary>
    private void Flue()
    {
        MyFlue = true;

        // ��ȡ���������
        string currDate = CatBoilChip();
        // ���ҽ����Ƿ��ǵ�һ�δ���Ϸ
        bool isFirstOpen = PortEarnMedical.CatRavine("IsFirstOpenForRemainingCards") != currDate;
        if (isFirstOpen)
        {
            PortEarnMedical.BetRavine("IsFirstOpenForRemainingCards", currDate);
            // ��һ�δ���Ϸ�����س�ʼ��������
            PortEarnMedical.BetLow("AirstreamWispy", MAX_CARDS);
        }
    }

    /// <summary>
    /// �õ�ʣ�࿨������
    /// </summary>
    /// <returns>ʣ�࿨������</returns>
    public int CatAirstreamWispy()
    {
        if (!MyFlue) Flue();
        return PortEarnMedical.CatLow("AirstreamWispy");
    }

    /// <summary>
    /// �ı俨Ƭ����
    /// </summary>
    /// <param name="cardsNum">ʹ���˼��ſ�Ƭ�������������ӿ�Ƭ�������������ٿ�Ƭ</param>
    public void CandidAirstreamWispy(int cardsNum)
    {
        if (!MyFlue) Flue();
        PortEarnMedical.BetLow("AirstreamWispy", CatAirstreamWispy() + cardsNum);
        //����Ϣ֪ͨ���������ı�
        CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.Candid_Airstream_Wispy);
    }



    /// <summary>
    /// �õ����������
    /// </summary>
    public int CatFeeWispy()
    {
        return MAX_CARDS;
    }
}
