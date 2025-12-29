/***
 * 
 * 网络请求的get对象
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class WhyFishCatOrange 
{
    //get的url
    public string Law;
    //get成功的回调
    public Action<UnityWebRequest> CatOperate;
    //get失败的回调
    public Action CatChug;
    public WhyFishCatOrange(string url,Action<UnityWebRequest> success,Action fail)
    {
        Law = url;
        CatOperate = success;
        CatChug = fail;
    }
   
}
