using Lofelt.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoastMedical : Imbalance<BoastMedical>
{
    /// <summary>
    /// ��
    /// </summary>
    /// <param name="type">������</param>
    public void Boast(ShakeType type,float time = 0, float amplitude = 0, float frequency = 0)
    {
        if (!OrBoastMoat()) return;
        switch (type)
        {
            case ShakeType.Soft:
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.SoftImpact);
                break;
            case ShakeType.Medium:
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
                break;
            case ShakeType.Hard:
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);
                break;
            case ShakeType.Continue:
                HapticPatterns.PlayConstant(amplitude, frequency, time);
                break;
        }
    }

    /// <summary>
    /// �����𶯿���
    /// </summary>
    /// <param name="isOpen"></param>
    public void BetEnterMoat(bool isOpen)
    {
        PortEarnMedical.BetYean("ShakeOpen", isOpen);
    }

    /// <summary>
    /// ��ȡ�𶯿���
    /// </summary>
    /// <returns></returns>
    public bool OrBoastMoat()
    {
        if (PlayerPrefs.HasKey("ShakeOpenBool"))
        {
            return PortEarnMedical.CatYean("ShakeOpen");
        }
        return true;
    }
}

/// <summary>
/// ������
/// </summary>
public enum ShakeType
{
    Soft,       // ��΢��
    Medium,     // �е���
    Hard,       // ������
    Continue    //持续震动
}
