/// <summary>
/// ����״̬
/// </summary>
public enum EGridState
{
    /// <summary>
    /// ����״̬
    /// </summary>
    General,

    /// <summary>
    /// �����״̬
    /// </summary>
    Daubed,

    /// <summary>
    /// bingo״̬
    /// </summary>
    Bingo,
}

/// <summary>
/// ��������
/// </summary>
public enum EGridType
{
    /// <summary>
    /// ��ͨ����
    /// </summary>
    General,

    /// <summary>
    /// �������
    /// </summary>
    Special
}

/// <summary>
/// ������ӽ�������
/// </summary>
public enum ESpecialReward
{
    /// <summary>
    /// �޽���
    /// </summary>
    None,

    /// <summary>
    /// ��ʯ
    /// </summary>
    Diamonds,

    /// <summary>
    /// ���
    /// </summary>
    Coins,

    /// <summary>
    /// �ιο�
    /// </summary>
    ScratchCard
}


/// <summary>
/// Bingo��������
/// </summary>
public enum EBingoRewardType
{
    /// <summary>
    /// ���
    /// </summary>
    Coins,

    /// <summary>
    /// ��ʯ(ת������)
    /// </summary>
    Diamonds,

    /// <summary>
    /// �ιο�
    /// </summary>
    ScratchCard
}

/// <summary>
/// ת�̽�������
/// </summary>
public enum ETurntableRewardType
{
    /// <summary>
    /// ���
    /// </summary>
    Coins,

    /// <summary>
    /// ��ʯ(ת������)
    /// </summary>
    Diamonds,

    /// <summary>
    /// ���N������
    /// </summary>
    DaubNGrids
}

/// <summary>
/// ת�̽�������
/// </summary>
public enum ETurntableRewardMag
{
    X1 = 1,
    X2 = 2,
    X3 = 3,
    X5 = 5,
    X10 = 10,
    X20 = 20,
}

/// <summary>
/// �ιο���������
/// </summary>
public enum ScratchCardRewardType
{
    /// <summary>
    /// �޽���
    /// </summary>
    None = 0,

    /// <summary>
    /// ��ʯ(ת������)
    /// </summary>
    Diamonds,

    /// <summary>
    /// Bingo��
    /// </summary>
    BingoCard = 2,

    /// <summary>
    /// ���
    /// </summary>
    Coins = 3
}

/// <summary>
/// �̵��������
/// </summary>
public enum EStoreItemType
{
    CardBunch   //��Ƭ��
}

/// <summary>
/// ����̵���߻�������
/// </summary>
public enum EGetStoreItemType
{
    Free = 0,
    WatchAd = 1,     //�����
    Coins = 2,       //ʹ�ý��
    Money = 3,       //�ֽ�
}

/// <summary>
/// ÿ��������
/// </summary>
public enum EDailyTaskRewardType
{
    Coins,          //���
    Diamonds,        //��ʯ
    ScratchCard     //�ιο�
}
