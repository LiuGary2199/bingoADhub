using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ��ǰ�ո��������ڵ���ʱ��Bingo��
/// </summary>
public class BoilInca : MonoBehaviour
{
    /// <summary>
    /// ��ǰ���ʼ��
    /// </summary>
    /// <param name="currNumber">��ǰ������</param>
    /// <param name="ballSprite">��ľ���</param>
    public void Flue(int currNumber, Sprite ballSprite)
    {
        GetComponent<Image>().sprite = ballSprite;
        transform.Find("Number").GetComponent<Text>().text = currNumber.ToString();    //��ʾ������

        PinonKea.CatPlethora().SuitHalite((PinonZone.UIMusic)currNumber);    //���Ŷ�Ӧ����Ч
    }
}
