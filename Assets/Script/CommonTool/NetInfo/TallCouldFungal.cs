using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System;
public class TallCouldFungal : ExpoImbalance<TallCouldFungal>
{
    public string version = "1.2";
    public string EasyCent= WhySiltKea.instance.EasyCent;
    //channel
#if UNITY_IOS
    private string Channel= "AppStore";
#elif UNITY_ANDROID
    private string Channel = "GooglePlay";
#else
    private string Channel = "GooglePlay";
#endif


    private void OnApplicationPause(bool pause)
    {
        TallCouldFungal.CatPlethora().DeerEasyBrightly();
    }

    public Text Cent;

    protected override void Awake()
    {
        base.Awake();

        version = Application.version;
        StartCoroutine(nameof(HeatCleaner));
    }
    IEnumerator HeatCleaner()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            TallCouldFungal.CatPlethora().DeerEasyBrightly();
        }
    }
    private void Start()
    {
        if (PortEarnMedical.CatLow("event_day") != DateTime.Now.Day && PortEarnMedical.CatRavine("user_servers_id").Length != 0)
        {
            PortEarnMedical.BetLow("event_day", DateTime.Now.Day);
        }
    }
    public void WaveOrDoomCould(string event_id)
    {
        WaveCould(event_id);
    }
    public void DeerEasyBrightly(List<string> valueList = null)
    {
        if (PortEarnMedical.CatZigzag(CWealth.No_WaterfrontLackVary) == 0)
        {
            PortEarnMedical.BetZigzag(CWealth.No_WaterfrontLackVary, PortEarnMedical.CatZigzag(CWealth.No_LackVary));
        }
        if (PortEarnMedical.CatZigzag(CWealth.No_WaterfrontCarve) == 0)
        {
            PortEarnMedical.BetZigzag(CWealth.No_WaterfrontCarve, PortEarnMedical.CatZigzag(CWealth.No_Carve));
        }
        if (valueList == null)
        {
            valueList = new List<string>() {
                PortEarnMedical.CatLow(CWealth.No_WaterfrontLackVary).ToString(),
                PortEarnMedical.CatLow(CWealth.No_OutwardWhomExcite).ToString(),
                PortEarnMedical.CatRavine(CWealth.No_WaterfrontCarve),
                PortEarnMedical.CatTaste(CWealth.No_CouldEasyRook).ToString()
                //PortEarnMedical.GetInt(SlotConfig.sv_SlotSpinCount).ToString()
            };
        }

        if (PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo) == null)
        {
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", EasyCent);
        wwwForm.AddField("userId", PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo));

        wwwForm.AddField("gameVersion", version);

        wwwForm.AddField("channel", Channel);

        for (int i = 0; i < valueList.Count; i++)
        {
            wwwForm.AddField("resource" + (i + 1), valueList[i]);
        }



        StartCoroutine(WaveTall(WhySiltKea.instance.LastLaw + "/api/client/game_progress", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    public void WaveCould(string event_id, string p1 = null, string p2 = null, string p3 = null)
    {
        if (Cent != null)
        {
            if (int.Parse(event_id) < 9100 && int.Parse(event_id) >= 9000)
            {
                if (p1 == null)
                {
                    p1 = "";
                }
                Cent.text += "\n" + DateTime.Now.ToString() + "id:" + event_id + "  p1:" + p1;
            }
        }
        if (PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo) == null)
        {
            WhySiltKea.instance.Paper();
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", EasyCent);
        wwwForm.AddField("userId", PortEarnMedical.CatRavine(CWealth.No_SmearMilletTo));
        //Debug.Log("userId:" + PortEarnMedical.GetString(CWealth.sv_LocalServerId));
        wwwForm.AddField("version", version);
        //Debug.Log("version:" + version);
        wwwForm.AddField("channel", Channel);
        //Debug.Log("channel:" + channal);
        wwwForm.AddField("operateId", event_id);
        Debug.Log("operateId:" + event_id);


        if (p1 != null)
        {
            wwwForm.AddField("params1", p1);
        }
        if (p2 != null)
        {
            wwwForm.AddField("params2", p2);
        }
        if (p3 != null)
        {
            wwwForm.AddField("params3", p3);
        }
        StartCoroutine(WaveTall(WhySiltKea.instance.LastLaw + "/api/client/log", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    IEnumerator WaveTall(string _url, WWWForm wwwForm, Action<string> fail, Action<string> success)
    {
        //Debug.Log(SerializeDictionaryToJsonString(dic));
        using UnityWebRequest request = UnityWebRequest.Post(_url, wwwForm);
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isNetworkError)
        {
            fail(request.error);
            HayVariety();
            request.Dispose();
        }
        else
        {
            success(request.downloadHandler.text);
            HayVariety();
            request.Dispose();
        }
    }
    private void HayVariety()
    {
        StopCoroutine(nameof(WaveTall));
    }


}