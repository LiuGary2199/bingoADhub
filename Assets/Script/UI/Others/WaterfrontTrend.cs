using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.AdaptivePerformance.Provider.AdaptivePerformanceSubsystemDescriptor;

/// <summary>
/// �ۼƵ�λ
/// </summary>
public class WaterfrontTrend : MonoBehaviour
{
    private void Start()
    {
        //���ַ�һ��
        Wave();

        StartCoroutine(WaveCommodity());
    }

    /// <summary>
    /// ��Ϸ����ǰ̨ʱ����
    /// </summary>
    /// <param name="pause"></param>
    private void OnApplicationPause(bool pause)
    {
        if (!pause)
        {
            Wave();
        }
    }

    private IEnumerator WaveCommodity()
    {
        //ÿ�����ӷ�һ��
        while (true)
        {
            yield return new WaitForSeconds(120);
            Wave();
        }
    }

    /// <summary>
    /// �����ۼƵ�λ
    /// </summary>
    void Wave()
    {
        TallCouldFungal.CatPlethora().WaveCould("2001", ContendEarn.CatPlethora().Saturate.ToString(), PlayerPrefs.GetInt("PlaysNumber", 0).ToString(), PlayerPrefs.GetInt("EventSlots", 0).ToString());
    }
}
