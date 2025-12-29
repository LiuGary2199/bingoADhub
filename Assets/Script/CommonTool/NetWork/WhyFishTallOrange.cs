/**
 * 
 * 网络请求的post对象
 * 
 * ***/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class WhyFishTallOrange 
{
    //post请求地址
    public string URL;
    //post的数据表单
    public WWWForm Cord;
    //post成功回调
    public Action<UnityWebRequest> TallOperate;
    //post失败回调
    public Action TallChug;
    public WhyFishTallOrange(string url,WWWForm  form,Action<UnityWebRequest> success,Action fail)
    {
        URL = url;
        Cord = form;
        TallOperate = success;
        TallChug = fail;
    }
}
