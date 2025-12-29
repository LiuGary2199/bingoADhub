using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// bingo��
/// </summary>
public class FocusInca : MonoBehaviour
{
    /// <summary>
    /// ��ʼ��Bingo��
    /// </summary>
    /// <param name="ballNumber">���</param>
    /// <param name="ballSprite">���ͼƬ</param>
    public void Flue(int ballNumber, Sprite ballSprite)
    {
        GetComponent<Image>().sprite = ballSprite;

        transform.Find("Number").GetComponent<Text>().text = ballNumber.ToString();
    }
}
