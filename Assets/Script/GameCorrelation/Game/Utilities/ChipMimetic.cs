using System;

/// <summary>
/// ʱ�乤����
/// </summary>
public class ChipMimetic
{
    /// <summary>
    /// ��ȡ���ص�ǰʱ���
    /// </summary>
    /// <returns></returns>
    public static long Vibrant()
    {
        return CatEnjoyable(DateTime.Now);
    }

    /// <summary>
    /// ��ʱ���תΪ����ʱ��
    /// </summary>
    /// <param name="datetime"></param>
    /// <returns></returns>
    public static long CatEnjoyable(DateTime datetime)
    {
        DateTime startTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Local); // ����ʱ��
        long timeStamp = (long)(datetime - startTime).TotalMilliseconds; // ��������
        return timeStamp / 1000;
    }

    /// <summary>
    /// ����ʱ��(yyyy-MM-dd)
    /// </summary>
    /// <returns></returns>
    public static string BoilRookOutlet()
    {
        DateTime startTime = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local); // ����ʱ��
        string timeStr = startTime.ToString("yyyy-MM-dd"); // ��������
        return timeStr;
    }
}
