/*
 * 
 *  管理多个对象池的管理类
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class OrangeSackMedical : ExpoImbalance<OrangeSackMedical>
{
    //管理objectpool的字典
    private Dictionary<string, OrangeSack> m_SackArc;
    private Transform m_WithImportant=null;
    //构造函数
    public OrangeSackMedical()
    {
        m_SackArc = new Dictionary<string, OrangeSack>();      
    }
    
    //创建一个新的对象池
    public T CerealOrangeSack<T>(string poolName) where T : OrangeSack, new()
    {
        if (m_SackArc.ContainsKey(poolName))
        {
            return m_SackArc[poolName] as T;
        }
        if (m_WithImportant == null)
        {
            m_WithImportant = this.transform;
        }      
        GameObject obj = new GameObject(poolName);
        obj.transform.SetParent(m_WithImportant);
        T pool = new T();
        pool.Flue(poolName, obj.transform);
        m_SackArc.Add(poolName, pool);
        return pool;
    }
    //取对象
    public GameObject CatEasyOrange(string poolName)
    {
        if (m_SackArc.ContainsKey(poolName))
        {
            return m_SackArc[poolName].Cat();
        }
        return null;
    }
    //回收对象
    public void SufficeEasyOrange(string poolName,GameObject go)
    {
        if (m_SackArc.ContainsKey(poolName))
        {
            m_SackArc[poolName].Suffice(go);
        }
    }
    //销毁所有的对象池
    public void OnDestroy()
    {
        m_SackArc.Clear();
        GameObject.Destroy(m_WithImportant);
    }
    /// <summary>
    /// 查询是否有该对象池
    /// </summary>
    /// <param name="poolName"></param>
    /// <returns></returns>
    public bool InferSack(string poolName)
    {
        return m_SackArc.ContainsKey(poolName) ? true : false;
    }
}
