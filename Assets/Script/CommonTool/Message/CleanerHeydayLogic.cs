using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 消息管理器
/// </summary>
public class CleanerHeydayLogic : ExpoImbalance<CleanerHeydayLogic>
{
    //保存所有消息事件的字典
    //key使用字符串保存消息的名称
    //value使用一个带自定义参数的事件，用来调用所有注册的消息
    private Dictionary<string, Action<CleanerEarn>> PermissionCleaner;

    /// <summary>
    /// 私有构造函数
    /// </summary>
    private CleanerHeydayLogic()
    {
        FlueEarn();
    }

    private void FlueEarn()
    {
        //初始化消息字典
        PermissionCleaner = new Dictionary<string, Action<CleanerEarn>>();
    }

    /// <summary>

    /// 注册消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Farmland(string key, Action<CleanerEarn> action)
    {
        if (!PermissionCleaner.ContainsKey(key))
        {
            PermissionCleaner.Add(key, null);
        }
        PermissionCleaner[key] += action;
    }



    /// <summary>
    /// 注销消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Tethys(string key, Action<CleanerEarn> action)
    {
        if (PermissionCleaner.ContainsKey(key) && PermissionCleaner[key] != null)
        {
            PermissionCleaner[key] -= action;
        }
    }

    /// <summary>
    /// 注销所有消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    public void TethysLay(string key)
    {
        if (PermissionCleaner.ContainsKey(key))
        {
            PermissionCleaner.Remove(key);
        }
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="data">消息传递数据，可以不传</param>
    public void Wave(string key, CleanerEarn data = null)
    {
        if (PermissionCleaner.ContainsKey(key) && PermissionCleaner[key] != null)
        {
            PermissionCleaner[key](data);
        }
    }


    /// <summary>
    /// 清空所有消息
    /// </summary>
    public void Grace()
    {
        PermissionCleaner.Clear();
    }
}
