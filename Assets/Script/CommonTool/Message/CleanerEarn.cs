using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 消息传递的参数
/// </summary>
public class CleanerEarn
{
    /*
     *  1.创建独立的消息传递数据结构，而不使用object，是为了避免数据传递时的类型强转
     *  2.制作过程中遇到实际需要传递的数据类型，在这里定义即可
     *  3.实际项目中需要传递参数的类型其实并没有很多种，这种方式基本可以满足需求
     */
    public bool AlloyYean;
    public bool AlloyYean2;
    public int AlloyInt;
    public int AlloyInt2;
    public int AlloyInt3;
    public float AlloyTaste;
    public float AlloyTaste2;
    public double AlloyZigzag;
    public double AlloyZigzag2;
    public string AlloyRavine;
    public string AlloyRavine2;
    public GameObject AlloyGameOrange;
    public GameObject AlloyGameOrange2;
    public GameObject AlloyGameOrange3;
    public GameObject AlloyGameOrange4;
    public Transform AlloyImportant;
    public List<string> AlloyRavineItem;
    public List<Vector2> AlloyHis2Item;
    public List<int> AlloyLowItem;
    public System.Action PersistKilnTopi;
    public Vector2 Ape2_1;
    public Vector2 Ape2_2;
    public CleanerEarn()
    {
    }
    public CleanerEarn(Vector2 v2_1)
    {
        Ape2_1 = v2_1;
    }
    public CleanerEarn(Vector2 v2_1, Vector2 v2_2)
    {
        Ape2_1 = v2_1;
        Ape2_2 = v2_2;
    }
    /// <summary>
    /// 创建一个带bool类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public CleanerEarn(bool value)
    {
        AlloyYean = value;
    }
    public CleanerEarn(bool value, bool value2)
    {
        AlloyYean = value;
        AlloyYean2 = value2;
    }
    /// <summary>
    /// 创建一个带int类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public CleanerEarn(int value)
    {
        AlloyInt = value;
    }
    public CleanerEarn(int value, int value2)
    {
        AlloyInt = value;
        AlloyInt2 = value2;
    }
    public CleanerEarn(int value, int value2, int value3)
    {
        AlloyInt = value;
        AlloyInt2 = value2;
        AlloyInt3 = value3;
    }
    public CleanerEarn(List<int> value,List<Vector2> value2)
    {
        AlloyLowItem = value;
        AlloyHis2Item = value2;
    }
    /// <summary>
    /// 创建一个带float类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public CleanerEarn(float value)
    {
        AlloyTaste = value;
    }
    public CleanerEarn(float value,float value2)
    {
        AlloyTaste = value;
        AlloyTaste = value2;
    }
    /// <summary>
    /// 创建一个带double类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public CleanerEarn(double value)
    {
        AlloyZigzag = value;
    }
    public CleanerEarn(double value, double value2)
    {
        AlloyZigzag = value;
        AlloyZigzag = value2;
    }
    /// <summary>
    /// 创建一个带string类型的数据
    /// </summary>
    /// <param name="value"></param>
    public CleanerEarn(string value)
    {
        AlloyRavine = value;
    }
    /// <summary>
    /// 创建两个带string类型的数据
    /// </summary>
    /// <param name="value1"></param>
    /// <param name="value2"></param>
    public CleanerEarn(string value1,string value2)
    {
        AlloyRavine = value1;
        AlloyRavine2 = value2;
    }
    public CleanerEarn(GameObject value1)
    {
        AlloyGameOrange = value1;
    }

    public CleanerEarn(Transform transform)
    {
        AlloyImportant = transform;
    }
}

