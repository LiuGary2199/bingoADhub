using System.Collections;
using com.adjust.sdk;
using UnityEngine;

public class GatherFlueMedical : MonoBehaviour
{
    public static GatherFlueMedical Instance;
[UnityEngine.Serialization.FormerlySerializedAs("adjustID")]    public string DrenchID;     // 由遇总的打包工具统一修改，无需手动配置


    private void Awake()
    {
        Instance = this;
        GatherFlue();
    }

    public void GatherFlue()
    {
        AdjustConfig adjustConfig = new AdjustConfig(DrenchID, AdjustEnvironment.Production, false);
        adjustConfig.setLogLevel(AdjustLogLevel.Verbose);
        adjustConfig.setSendInBackground(false);
        adjustConfig.setEventBufferingEnabled(false);
        adjustConfig.setLaunchDeferredDeeplink(true);
        Adjust.start(adjustConfig);

        StartCoroutine(PortGatherGlue());
    }

    private IEnumerator PortGatherGlue()
    {
        while (true)
        {
            string adjustAdid = Adjust.getAdid();
            if (string.IsNullOrEmpty(adjustAdid))
            {
                yield return new WaitForSeconds(1);
            }
            else
            {
                PortEarnMedical.BetRavine(CWealth.No_GatherGlue, adjustAdid);
                WhySiltKea.instance.WaveGatherGlue();
                print("++++++  Adjust初始化成功  Adid:" + adjustAdid);
                yield break;
            }
        }
    }

    public string CatGatherGlue()
    {
        return PortEarnMedical.CatRavine(CWealth.No_GatherGlue);
    }
}