using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
/// <summary>
/// ��ť��������Ч��
/// </summary>
public class ButtonsOrbit : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event UnityAction WeSword;   //��������Ч���İ�ť����¼�

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        transform.DOScale(0.9f, 0.1f).SetEase(Ease.OutBack);
    }

    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {

        // ��ȡ��ǰ�����RectTransform
        RectTransform CardImportant= GetComponent<RectTransform>();
        Camera uiCamera = GameObject.FindWithTag("UICamera").GetComponent<Camera>();

        // ��ⴥ���Ƿ���Image������
        if (!RectTransformUtility.RectangleContainsScreenPoint(
            CardImportant,
            eventData.position,
            uiCamera // �Զ�������Ⱦģʽ
        ))
        {
            // ���㲻�������ڣ��ص���ť������
            GetComponent<Button>().interactable = false;
            transform.DOScale(1f, 0.1f).SetEase(Ease.OutBack);
            
            return;
        }

        // �������������ڣ�ִ�ж����͵���¼�
        transform.DOScale(1f, 0.1f).SetEase(Ease.OutBack).onComplete += () =>
        {
            WeSword?.Invoke();
        };
    }
}
