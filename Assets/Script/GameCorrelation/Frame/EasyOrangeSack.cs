using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// �����ģ��
/// </summary>
public class EasyOrangeSack : Imbalance<EasyOrangeSack>
{
    public Dictionary<string, Queue<GameObject>> FameArc= new Dictionary<string, Queue<GameObject>>();

    //ȡĳһ����ģ���еĶ���
    public GameObject CatEon(string name, GameObject prefab = null)
    {
        GameObject obj = null;
        //�ж��������ģ�鲢����ģ���л����ж���
        if (FameArc.ContainsKey(name) && FameArc[name].Count > 0)
        {
            //�õ���0������
            obj = FameArc[name].Dequeue();
        }
        else
        {
            if (prefab != null) 
            { 
                //���������û�ж���ʹ�������
                obj = GameObject.Instantiate(prefab);
                //���������������Ϊ�ͳ�����ģ�������һ���������Ϳ�����PushObj���ö������ִ洢
                obj.name = name;
            }
            else
            {
                Debug.LogError("û���ҵ�����" + name);
            }
        }
        //���弤�������ʾ
        obj.SetActive(true);
        return obj;
    }

    //��ĳһ����ģ���д���ʱ���õĶ���
    public void ChewEon(string name, GameObject obj)
    {
        //������ʧ���������
        obj.SetActive(false);
        //���û�������ģ��;ʹ�����ģ���ٴ�
        if (!FameArc.ContainsKey(name))
        {
            FameArc.Add(name, new Queue<GameObject>());
        }
        FameArc[name].Enqueue(obj);   
    }

    /// <summary>
    /// ��ջ����
    /// �л�������ʱ����Ҫ��գ�������ڴ�й©
    /// </summary>
    public void Grace()
    {
        FameArc.Clear();
    }
}
