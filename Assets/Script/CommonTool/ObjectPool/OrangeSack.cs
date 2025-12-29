/*
 *   管理对象的池子
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrangeSack 
{
    private Queue<GameObject> m_SackJudge;
    //池子名称
    private string m_SackCook;
    //父物体
    protected Transform m_Across;
    //缓存对象的预制体
    private GameObject Invite;
    //最大容量
    private int m_FeeRumen;
    //默认最大容量
    protected const int m_SignifyFeeRumen= 20;
    public GameObject Center    {
        get => Invite;set { Invite = value;  }
    }
    //构造函数初始化
    public OrangeSack()
    {
        m_FeeRumen = m_SignifyFeeRumen;
        m_SackJudge = new Queue<GameObject>();
    }
    //初始化
    public virtual void Flue(string poolName,Transform transform)
    {
        m_SackCook = poolName;
        m_Across = transform;
    }
    //取对象
    public virtual GameObject Cat()
    {
        GameObject obj;
        if (m_SackJudge.Count > 0)
        {
            obj = m_SackJudge.Dequeue();
        }
        else
        {
            obj = GameObject.Instantiate<GameObject>(Invite);
            obj.transform.SetParent(m_Across);
            obj.SetActive(false);
        }
        obj.SetActive(true);
        return obj;
    }
    //回收对象
    public virtual void Suffice(GameObject obj)
    {
        if (m_SackJudge.Contains(obj)) return;
        if (m_SackJudge.Count >= m_FeeRumen)
        {
            GameObject.Destroy(obj);
        }
        else
        {
            m_SackJudge.Enqueue(obj);
            obj.SetActive(false);
        }
    }
    /// <summary>
    /// 回收所有激活的对象
    /// </summary>
    public virtual void SufficeLay()
    {
        Transform[] child = m_Across.GetComponentsInChildren<Transform>();
        foreach (Transform item in child)
        {
            if (item == m_Across)
            {
                continue;
            }
            
            if (item.gameObject.activeSelf)
            {
                Suffice(item.gameObject);
            }
        }
    }
    //销毁
    public virtual void Faculty()
    {
        m_SackJudge.Clear();
    }
}
