/*
 * 
 * 多语言
 * 
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntaglioKea 
{
    public static IntaglioKea _Multitude;
    //语言翻译的缓存集合
    private Dictionary<string, string> _ArcIntaglioPenal;

    private IntaglioKea()
    {
        _ArcIntaglioPenal = new Dictionary<string, string>();
        //初始化语言缓存集合
        FlueIntaglioPenal();
    }

    /// <summary>
    /// 获取实例
    /// </summary>
    /// <returns></returns>
    public static IntaglioKea CatPlethora()
    {
        if (_Multitude == null)
        {
            _Multitude = new IntaglioKea();
        }
        return _Multitude;
    }

    /// <summary>
    /// 得到显示文本信息
    /// </summary>
    /// <param name="lauguageId">语言id</param>
    /// <returns></returns>
    public string AvidRope(string lauguageId)
    {
        string strQueryResult = string.Empty;
        if (string.IsNullOrEmpty(lauguageId)) return null;
        //查询处理
        if(_ArcIntaglioPenal!=null && _ArcIntaglioPenal.Count >= 1)
        {
            _ArcIntaglioPenal.TryGetValue(lauguageId, out strQueryResult);
            if (!string.IsNullOrEmpty(strQueryResult))
            {
                return strQueryResult;
            }
        }
        Debug.Log(GetType() + "/ShowText()/ Query is Null!  Parameter lauguageID: " + lauguageId);
        return null;
    }

    /// <summary>
    /// 初始化语言缓存集合
    /// </summary>
    private void FlueIntaglioPenal()
    {
        //LauguageJSONConfig_En
        //LauguageJSONConfig
        IWealthMedical config = new WealthMedicalAxCrop("LauguageJSONConfig");
        if (config != null)
        {
            _ArcIntaglioPenal = config.AddWorship;
        }
    }
}
