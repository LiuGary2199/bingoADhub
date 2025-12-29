using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ����
/// </summary>
public class EasyUtility
{
    /// <summary>
    /// �жϵ��Ƿ��ھ�����
    /// </summary>
    /// <param name="targetSprite"></param>
    /// <param name="point"></param>
    /// <returns></returns>
    public static bool OrTrendOfSmooth(SpriteRenderer targetSprite, Vector3 point)
    {
        // �����������ת��Ϊ����ı�������
        Vector3 ViralTrend= targetSprite.transform.InverseTransformPoint(point);
        ViralTrend = new Vector3(ViralTrend.x * targetSprite.transform.lossyScale.x, ViralTrend.y * targetSprite.transform.lossyScale.y, 0);

        // ��ȡ����ı߽磨�������꣩
        Bounds bounds = targetSprite.bounds;
        Vector3 localBoundsMin = bounds.min - targetSprite.transform.position;
        Vector3 localBoundsMax = bounds.max - targetSprite.transform.position;

        // �жϵ��Ƿ��ڱ߽���
        return ViralTrend.x >= localBoundsMin.x && ViralTrend.x <= localBoundsMax.x &&
               ViralTrend.y >= localBoundsMin.y && ViralTrend.y <= localBoundsMax.y;
    }

    /// <summary>
    /// ��UI����ĵ�ת��Ϊ��������
    /// </summary>
    /// <param name="uiPoint">UI�ϵĵ�</param>
    /// <returns></returns>
    public static Vector3 UITrendWeSolar(RectTransform ui)
    {
        Camera uiCamera = GameObject.Find("UICamera").GetComponent<Camera>(); //UI���
        Camera mainCamera = Camera.main; // ���� 3D ��������

        Vector3 uiPos = RectTransformUtility.WorldToScreenPoint(uiCamera, ui.position);

        float targetDepth = 10f; // �������ֵʹ��Ч��������ȷ���
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(uiPos.x, uiPos.y, targetDepth));

        return worldPos;
    }

    /// <summary>
    /// �����������ת��ΪUI����
    /// </summary>
    /// <param name="transform"></param>
    public static Vector2 SolarTrendWeUI(Transform worldTransform)
    {
        Camera uiCamera = GameObject.Find("UICamera").GetComponent<Camera>();
        Camera mainCamera = Camera.main;
        RectTransform canvasRect = GameObject.FindWithTag("Canvas").GetComponent<RectTransform>();

        // 1. ����������λ��ת������Ļ�ռ�
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldTransform.position);

        // 2. ��������Ƿ��������ǰ����2D����ͨ������Ҫ���������Է���һ��
        if (screenPos.z < 0)
        {
            Debug.LogWarning("�������������");
            return Vector2.zero;
        }

        // 3. ����Ļ�ռ�λ��ת����UI�ռ�
        Vector2 uiPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            uiCamera,
            out uiPosition
        );

        // 4. ת��ΪUI���������꣨�ؼ��޸��㣩
        return canvasRect.TransformPoint(uiPosition);
    }

    /// <summary>
    /// ����ʯ��ֵת��Ϊʵ��ֵ
    /// </summary>
    /// <param name="num">�õ�����ʯ��ֵ</param>
    /// <returns></returns>
    public static int SaturateToxic(int num)
    {
        Init init = WhySiltKea.instance.FlueEarn;
        MultiGroup[] diamondsGroup = init.cash_group;

        int Serene= num;


        for (int i = 0; i < diamondsGroup.Length; i++)
        {
            if (num < diamondsGroup[i].max)
            {
                Serene *= diamondsGroup[i].multi;
                break;
            }
        }

        return (int)(Serene * Random.Range((float)(1 + init.cash_random[0]), (float)(1 + init.cash_random[1])));
    }

    /// <summary>
    /// �������ֵת��Ϊʵ��ֵ
    /// </summary>
    /// <param name="num">�õ�����ʯ��ֵ</param>
    /// <returns></returns>
    public static int HarshToxic(int num)
    {
        Init init = WhySiltKea.instance.FlueEarn;
        MultiGroup[] coinssGroup = init.gold_group;

        int Serene= num;

        for (int i = 0; i < coinssGroup.Length; i++)
        {
            if (num < coinssGroup[i].max)
            {
                Serene *= coinssGroup[i].multi;
                break;
            }
        }

        return (int)(Serene * Random.Range((float)(1 + init.cash_random[0]), (float)(1 + init.cash_random[1])));
    }
}
