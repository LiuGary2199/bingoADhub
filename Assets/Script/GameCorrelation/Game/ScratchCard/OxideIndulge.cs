using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class OxideIndulge : MonoBehaviour, IPointerUpHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("canErase")]    public bool WanOxide= true;    // �Ƿ���Բ���
[UnityEngine.Serialization.FormerlySerializedAs("eraseFinishEvent")]
    // ������ɵ����¼�
    public Action HaitiPierceEvent;

    // ��ˢ�뾶
    [SerializeField] private int GreetRadius= 70;

    // ���������������������ڸ�ֵ����Ϊ������ɣ��Զ�����ʣ�ಿ��
    //[SerializeField] 
    private float RejectVarnish= 0.7f;

    // ������ƫ�����������ϸ������� >= ��ֵʱ��ʼ�µĲ�����
    [SerializeField] private float WestReport= 2f;

    // �Ƿ��Ѳ������
    private bool MyPierce;
    // �Ƿ���Լ�������
    private bool MyEmigrate= true;

    // Ҫ������ͼƬ
    private RawImage HaitiHobby;
    private Texture2D HaitiZoology;
    private int ReverseJules;
    private int ReverseSafely;

    // ͼƬ��С
    private float ReverseWisdom;
    // ��������ͼƬ��С
    private float HaitiWisdom;

    // ����ԭʼ��������
    private Texture2D DoctrineZoology;
    // ����ԭʼRawImage״̬
    private bool DoctrineHobbyCompact;

    // RectTransform����
    private RectTransform CardImportant;
    // Canvas������������ת��
    private Canvas CustomFossil;

    // ������һ��������
    private Vector2 OnceOxideHumidity;
    // ����Ƿ����ڲ���
    private bool MySwallow;
    // �������Ƿ���ͼƬ��Χ��
    private bool MyDizzyBathHobby;

    void Start()
    {
        HaitiHobby = GetComponent<RawImage>();
        CardImportant = GetComponent<RectTransform>();
        CustomFossil = GetComponentInParent<Canvas>();

        // ȷ����Ҫ���������
        if (HaitiHobby == null) Debug.LogError("RawImage component missing");
        if (CardImportant == null) Debug.LogError("RectTransform component missing");
        if (CustomFossil == null) Debug.LogError("Parent Canvas not found");

        // ����ԭʼRawImage״̬
        DoctrineHobbyCompact = HaitiHobby.enabled;

        Flue();
    }

    void Flue()
    {
        // ����ԭʼ����
        DoctrineZoology = (Texture2D)HaitiHobby.texture;

        // ����״̬
        FocusRelation();
    }

    void Update()
    {
        if (!MyEmigrate || !WanOxide) return;

        // �������Ƿ���ͼƬ��Χ��
        // Vector2 mousePosition = Input.mousePosition;
        Vector2 mousePosition = AdSceneManager.Instance.GetMousePos();
        MyDizzyBathHobby = OrLateralBathHobby(mousePosition);

        // �����갴����λ��ͼƬ��Χ�ڣ������
        if (Input.GetMouseButton(0) && MyDizzyBathHobby)
        {
            if (!MySwallow)
            {
                // ��ʼ����
                MySwallow = true;
                OnceOxideHumidity = mousePosition;
                OxideTrend(mousePosition);
            }
            else
            {
                // �������Ƿ��㹻
                if (Vector2.Distance(mousePosition, OnceOxideHumidity) >= WestReport)
                {
                    OxideTrend(mousePosition);
                    OnceOxideHumidity = mousePosition;
                }
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            // ��������
            MySwallow = false;
        }
    }

    // �������Ƿ���ͼƬ��Χ��
    private bool OrLateralBathHobby(Vector2 screenPosition)
    {
        Camera eventCamera = CustomFossil.renderMode == RenderMode.ScreenSpaceOverlay ? null : CustomFossil.worldCamera;
        return RectTransformUtility.RectangleContainsScreenPoint(CardImportant, screenPosition, eventCamera);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // ��������
        MySwallow = false;
    }

    private Vector2 ViralTrend;
    private Vector2Int ChalkMar;
    private void OxideTrend(Vector2 screenPos)
    {
        // ȷ�����б�Ҫ������ѳ�ʼ��
        if (HaitiZoology == null || CardImportant == null || CustomFossil == null)
        {
            Debug.LogWarning("OxideIndulge not properly initialized. Required components missing.");
            return;
        }

        // ȷ�������ߴ���Ч
        if (ReverseJules <= 0 || ReverseSafely <= 0)
        {
            Debug.LogWarning("Invalid texture dimensions in ErasePoint");
            return;
        }

        // ʹ����ȷ������ת������������Ӱ�죩
        Camera eventCamera = CustomFossil.renderMode == RenderMode.ScreenSpaceOverlay ? null : CustomFossil.worldCamera;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            CardImportant,
            screenPos,
            eventCamera,
            out ViralTrend))
        {
            return;
        }

        // �����׼������ (0-1��Χ)
        Vector2 rectSize = CardImportant.rect.size;
        if (rectSize.x <= 0 || rectSize.y <= 0)
        {
            Debug.LogWarning("Invalid RectTransform size in ErasePoint");
            return;
        }

        float normalizedX = (ViralTrend.x + rectSize.x * 0.5f) / rectSize.x;
        float normalizedY = (ViralTrend.y + rectSize.y * 0.5f) / rectSize.y;

        // ת��Ϊ��������
        ChalkMar.x = Mathf.FloorToInt(normalizedX * ReverseJules);
        ChalkMar.y = Mathf.FloorToInt(normalizedY * ReverseSafely);

        // ȷ����������Ч��Χ��
        ChalkMar.x = Mathf.Clamp(ChalkMar.x, 0, ReverseJules - 1);
        ChalkMar.y = Mathf.Clamp(ChalkMar.y, 0, ReverseSafely - 1);

        // ������ˢ������Χ�����ص�
        for (int i = -GreetRadius; i <= GreetRadius; i++)
        {
            int x = ChalkMar.x + i;

            // ����/�ұ߽�
            if (x < 0 || x >= ReverseJules)
                continue;

            for (int j = -GreetRadius; j <= GreetRadius; j++)
            {
                int y = ChalkMar.y + j;

                // ����/�±߽�
                if (y < 0 || y >= ReverseSafely)
                    continue;

                // �Ƿ���Բ�η�Χ��
                if (i * i + j * j > GreetRadius * GreetRadius)
                    continue;

                // ���ص�ɫֵ
                Color color = HaitiZoology.GetPixel(x, y);

                // �ж�͸����,�Ƿ��Ѳ���
                if (Mathf.Approximately(color.a, 0))
                    continue;

                // �޸����ص�͸����
                color.a = 0;
                HaitiZoology.SetPixel(x, y, color);

                // ��������ͳ��
                HaitiWisdom++;
            }
        }
        HaitiZoology.Apply();

        // �жϲ�������
        FeelingOxideVarnish();
    }

    private float LikeVarnish;
    private void FeelingOxideVarnish()
    {
        if (MyPierce)
            return;

        // ȷ������������Ч
        if (ReverseWisdom <= 0)
        {
            Debug.LogWarning("Invalid texture length in RefreshErasePercent");
            return;
        }

        LikeVarnish = HaitiWisdom / ReverseWisdom;
        LikeVarnish = (float)Math.Round(LikeVarnish, 2);

        if (LikeVarnish >= RejectVarnish)
        {
            MyPierce = true;
            // ���������¼�
            HaitiPierceEvent?.Invoke();
            CleanerHeydayLogic.CatPlethora().Wave(CleanerTulip.AscribeEasy_Usually_Pierce);
        }
    }

    /// <summary>
    /// ��ͼ��ȫ������
    /// </summary>
    public void Haul()
    {
        MyEmigrate = false;
        HaitiHobby.enabled = false;
    }

    /// <summary>
    /// ���ò���״̬
    /// </summary>
    public void FocusCrash()
    {
        FocusRelation();
    }

    /// <summary>
    /// �����ڲ����÷���
    /// </summary>
    private void FocusRelation()
    {
        if (DoctrineZoology == null)
        {
            return;
        }

        MyPierce = false;
        MyEmigrate = true;
        HaitiWisdom = 0;
        MySwallow = false;

        // �ָ�ԭʼ��ʾ״̬
        HaitiHobby.enabled = DoctrineHobbyCompact;

        // ���´����ɲ�������
        HaitiZoology = new Texture2D(DoctrineZoology.width, DoctrineZoology.height, TextureFormat.ARGB32, false);
        ReverseJules = HaitiZoology.width;
        ReverseSafely = HaitiZoology.height;
        HaitiZoology.SetPixels(DoctrineZoology.GetPixels());
        HaitiZoology.Apply();
        HaitiHobby.texture = HaitiZoology;

        ReverseWisdom = ReverseJules * ReverseSafely;
    }
}