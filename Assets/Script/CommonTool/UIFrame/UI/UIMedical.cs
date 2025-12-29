/*
*
*   功能：整个UI框架的核心，用户程序通过调用本类，来调用本框架的大多数功能。  
*           功能1：关于入“栈”与出“栈”的UI窗体4个状态的定义逻辑
*                 入栈状态：
*                     Freeze();   （上一个UI窗体）冻结
*                     Display();  （本UI窗体）显示
*                 出栈状态： 
*                     Hiding();    (本UI窗体) 隐藏
*                     Redisplay(); (上一个UI窗体) 重新显示
*          功能2：增加“非栈”缓存集合。 
* 
* 
* ***/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
/// <summary>
/// UI窗体管理器脚本（框架核心脚本）
/// 主要负责UI窗体的加载、缓存、以及对于“UI窗体基类”的各种生命周期的操作（显示、隐藏、重新显示、冻结）。
/// </summary>
public class UIMedical : MonoBehaviour
{
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("MainCanvas")]    public Canvas AlgaFossil;
    private static UIMedical _Plethora= null;
    //ui窗体预设路径（参数1，窗体预设名称，2，表示窗体预设路径）
    private Dictionary<string, string> _ArcTroopCrush;
    //缓存所有的ui窗体
    private Dictionary<string, LastUITroop> _ArcALLUITroop;
    //栈结构标识当前ui窗体的集合
    private Stack<LastUITroop> _FurVibrantUITroop;
    //当前显示的ui窗体
    private Dictionary<string, LastUITroop> _ArcVibrantAvidUITroop;
    //临时关闭窗口
    private List<UIFormParams> _WaitUITroop;
    //ui根节点
    private Transform _DyeFossilTranspose= null;
    //全屏幕显示的节点
    private Transform _DyeVacuum= null;
    //固定显示的节点
    private Transform _DyeLearn= null;
    //弹出节点
    private Transform _DyeRotOr= null;
    //ui特效节点
    private Transform _Vas= null;
    //ui管理脚本的节点
    private Transform _DyeUIEpisode= null;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("_TraUICamera")]    public Transform _DyeUILessen= null;
    public Camera UILessen{ get; private set; }
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("PanelName")]    public string BlinkCook;
    List<string> BlinkCookItem;
    public List<UIFormParams> WaitUITroop    {
        get
        {
            return _WaitUITroop;
        }
    }
    //得到实例
    public static UIMedical CatPlethora()
    {
        if (_Plethora == null)
        {
            _Plethora = new GameObject("_UIManager").AddComponent<UIMedical>();
            
        }
        return _Plethora;
    }
    //初始化核心数据，加载ui窗体路径到集合中
    public void Awake()
    {
        BlinkCookItem = new List<string>();
        //字段初始化
        _ArcALLUITroop = new Dictionary<string, LastUITroop>();
        _ArcVibrantAvidUITroop = new Dictionary<string, LastUITroop>();
        _WaitUITroop = new List<UIFormParams>();
        _ArcTroopCrush = new Dictionary<string, string>();
        _FurVibrantUITroop = new Stack<LastUITroop>();
        //初始化加载（根ui窗体）canvas预设
        FlueWithFossilWelfare();
        //得到UI根节点，全屏节点，固定节点，弹出节点
        //Debug.Log("this.gameobject" + this.gameObject.name);
        _DyeFossilTranspose = GameObject.FindGameObjectWithTag(LieCondor.SYS_TAG_CANVAS).transform;
        _DyeVacuum = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject,LieCondor.SYS_NORMAL_NODE);
        _DyeLearn = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject, LieCondor.SYS_FIXED_NODE);
        _DyeRotOr = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject,LieCondor.SYS_POPUP_NODE);
        _Vas = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject, LieCondor.SYS_TOP_NODE);
        _DyeUIEpisode = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject,LieCondor.SYS_SCRIPTMANAGER_NODE);
        _DyeUILessen = LowerElicit.GeneFunHeavyCope(_DyeFossilTranspose.gameObject, LieCondor.SYS_UICAMERA_NODE);
        //把本脚本作为“根ui窗体”的子节点
        LowerElicit.MudHeavyCopeWeAcrossCope(_DyeUIEpisode, this.gameObject.transform);
        //根UI窗体在场景转换的时候，不允许销毁
        DontDestroyOnLoad(_DyeFossilTranspose);
        //初始化ui窗体预设路径数据
        FlueUITroopCrushEarn();
        //初始化UI相机参数，主要是解决URP管线下UI相机的问题
        FlueLessen();
    }
    private void MudBlink(string name)
    {
        if (!BlinkCookItem.Contains(name))
        {
            BlinkCookItem.Add(name);
            BlinkCook = name;
        }
    }
    private void FarBlink(string name)
    {
        if (BlinkCookItem.Contains(name))
        {
            BlinkCookItem.Remove(name);
        }
        if (BlinkCookItem.Count == 0)
        {
            BlinkCook = "";
        }
        else
        {
            BlinkCook = BlinkCookItem[0];
        }
    }
    //初始化加载（根ui窗体）canvas预设
    private void FlueWithFossilWelfare()
    {
        AlgaFossil = SpaceshipKea.CatPlethora().EachEight(LieCondor.SYS_PATH_CANVAS, false).GetComponent<Canvas>();
    }
    /// <summary>
    /// 显示ui窗体
    /// 功能：1根据ui窗体的名称，加载到所有ui窗体缓存集合中
    /// 2,根据不同的ui窗体的显示模式，分别做不同的加载处理
    /// </summary>
    /// <param name="uiFormName">ui窗体预设的名称</param>
    public GameObject AvidUITroop(string uiFormName, object uiFormParams = null)
    {
        //参数的检查
        if (string.IsNullOrEmpty(uiFormName)) return null;
        //根据ui窗体的名称，把加载到所有ui窗体缓存集合中
        //ui窗体的基类
        LastUITroop baseUIForms = EachTroopWeALLUITroopProwl(uiFormName);
        if (baseUIForms == null) return null;

        MudBlink(uiFormName);
        
        //判断是否清空“栈”结构体集合
        if (baseUIForms.VibrantUIZone.OrGraceReverseCandid)
        {
            GraceStackRider();
        }
        //根据不同的ui窗体的显示模式，分别做不同的加载处理
        switch (baseUIForms.VibrantUIZone.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                ShadeUITroopPenal(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.ReverseChange:
                ChewUITroop(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.HideOther:
                ShadeUICriticWePenalHaulSyrup(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.Wait:
                ShadeUITroopPenalHintRoost(uiFormName, uiFormParams);
                break;
            default:
                break;
        }
        return baseUIForms.gameObject;
    }

    /// <summary>
    /// 关闭或返回上一个ui窗体（关闭当前ui窗体）
    /// </summary>
    /// <param name="strUIFormsName"></param>
    public void RoostOrInsectUITroop(string strUIFormsName)
    {
        FarBlink(strUIFormsName);
        //Debug.Log("关闭窗体的名字是" + strUIFormsName);
        //ui窗体的基类
        LastUITroop baseUIForms = null;
        if (string.IsNullOrEmpty(strUIFormsName)) return;
        _ArcALLUITroop.TryGetValue(strUIFormsName,out baseUIForms);
        //所有窗体缓存中没有记录，则直接返回
        if (baseUIForms == null) return;
        //判断不同的窗体显示模式，分别处理
        switch (baseUIForms.VibrantUIZone.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                StemUITroopPenal(strUIFormsName);
                break;
            
            case UIFormShowMode.ReverseChange:
                RotUITroop();
                break;
            case UIFormShowMode.HideOther:
                StemUITroopItemPenalAgeAvidSyrup(strUIFormsName);
                break;
            case UIFormShowMode.Wait:
                StemUITroopPenal(strUIFormsName);
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 显示下一个弹窗如果有的话
    /// </summary>
    public void AvidPipeRotOr()
    {
        if (_WaitUITroop.Count > 0)
        {
            AvidUITroop(_WaitUITroop[0].MyCordCook, _WaitUITroop[0].MyCordExpose);
            _WaitUITroop.RemoveAt(0);
        }
    }

    /// <summary>
    /// 清空当前等待中的UI
    /// </summary>
    public void GraceHintUITroop()
    {
        if (_WaitUITroop.Count > 0)
        {
            _WaitUITroop = new List<UIFormParams>();
        }
    }
     /// <summary>
     /// 根据UI窗体的名称，加载到“所有UI窗体”缓存集合中
      /// 功能： 检查“所有UI窗体”集合中，是否已经加载过，否则才加载。
      /// </summary>
      /// <param name="uiFormsName">UI窗体（预设）的名称</param>
      /// <returns></returns>
    private LastUITroop EachTroopWeALLUITroopProwl(string uiFormName)
    {
        //加载的返回ui窗体基类
        LastUITroop baseUIResult = null;
        _ArcALLUITroop.TryGetValue(uiFormName, out baseUIResult);
        if (baseUIResult == null)
        {
            //加载指定名称ui窗体
            baseUIResult = EachUICord(uiFormName);

        }
        return baseUIResult;
    }
    /// <summary>
    /// 加载指定名称的“UI窗体”
    /// 功能：
    ///    1：根据“UI窗体名称”，加载预设克隆体。
    ///    2：根据不同预设克隆体中带的脚本中不同的“位置信息”，加载到“根窗体”下不同的节点。
    ///    3：隐藏刚创建的UI克隆体。
    ///    4：把克隆体，加入到“所有UI窗体”（缓存）集合中。
    /// 
    /// </summary>
    /// <param name="uiFormName">UI窗体名称</param>
    private LastUITroop EachUICord(string uiFormName)
    {
        string strUIFormPaths = null;
        GameObject goCloneUIPrefabs = null;
        LastUITroop baseUIForm = null;
        //根据ui窗体名称，得到对应的加载路径
        _ArcTroopCrush.TryGetValue(uiFormName, out strUIFormPaths);
        if (!string.IsNullOrEmpty(strUIFormPaths))
        {
            //加载预制体
           goCloneUIPrefabs= SpaceshipKea.CatPlethora().EachEight(strUIFormPaths, false);
        }
        //设置ui克隆体的父节点（根据克隆体中带的脚本中不同的信息位置信息）
        if(_DyeFossilTranspose!=null && goCloneUIPrefabs != null)
        {
            baseUIForm = goCloneUIPrefabs.GetComponent<LastUITroop>();
            if (baseUIForm == null)
            {
                Debug.Log("baseUiForm==null! ,请先确认窗体预设对象上是否加载了baseUIForm的子类脚本！ 参数 uiFormName="+uiFormName);
                return null;
            }
            switch (baseUIForm.VibrantUIZone.UIForms_Type)
            {
                case UIFormType.Normal:
                    goCloneUIPrefabs.transform.SetParent(_DyeVacuum, false);
                    break;
                case UIFormType.Fixed:
                    goCloneUIPrefabs.transform.SetParent(_DyeLearn, false);
                    break;
                case UIFormType.PopUp:
                    goCloneUIPrefabs.transform.SetParent(_DyeRotOr, false);
                    break;
                case UIFormType.Top:
                    goCloneUIPrefabs.transform.SetParent(_Vas, false);
                    break;
                default:
                    break;
            }
            //设置隐藏
            goCloneUIPrefabs.SetActive(false);
            //把克隆体，加入到所有ui窗体缓存集合中
            _ArcALLUITroop.Add(uiFormName, baseUIForm);
            return baseUIForm;
        }
        else
        {
            Debug.Log("_TraCanvasTransfrom==null Or goCloneUIPrefabs==null!! ,Plese Check!, 参数uiFormName=" + uiFormName);
        }
        Debug.Log("出现不可以预估的错误，请检查，参数 uiFormName=" + uiFormName);
        return null;
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void ShadeUITroopPenal(string uiFormName, object uiFormParams)
    {
        //ui窗体基类
        LastUITroop baseUIForm;
        //从所有窗体集合中得到的窗体
        LastUITroop baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _ArcVibrantAvidUITroop.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        //把当前窗体，加载到正在显示集合中
        _ArcALLUITroop.TryGetValue(uiFormName, out baseUIFormFromAllCache);
        if (baseUIFormFromAllCache != null)
        {
            _ArcVibrantAvidUITroop.Add(uiFormName, baseUIFormFromAllCache);
            //显示当前窗体
            baseUIFormFromAllCache.Display(uiFormParams);
            
        }
    }

    /// <summary>
    /// 卸载ui窗体从当前显示的集合缓存中
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void StemUITroopPenal(string strUIFormsName)
    {
        //ui窗体基类
        LastUITroop baseUIForms;
        //正在显示ui窗体缓存集合没有记录，则直接返回
        _ArcVibrantAvidUITroop.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体，运行隐藏，且从正在显示ui窗体缓存集合中移除
        baseUIForms.Hidding();
        _ArcVibrantAvidUITroop.Remove(strUIFormsName);
    }

    /// <summary>
    /// 加载ui窗体到当前显示窗体集合，且，隐藏其他正在显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void ShadeUICriticWePenalHaulSyrup(string strUIFormsName, object uiFormParams)
    {
        //窗体基类
        LastUITroop baseUIForms;
        //所有窗体集合中的窗体基类
        LastUITroop baseUIFormsFromAllCache;
        _ArcVibrantAvidUITroop.TryGetValue(strUIFormsName, out baseUIForms);
        //正在显示ui窗体缓存集合里有记录，直接返回
        if (baseUIForms != null) return;
        Debug.Log("关闭其他窗体");
        //正在显示ui窗体缓存 与栈缓存集合里所有的窗体进行隐藏处理
        List<LastUITroop> ShowUIFormsList = new List<LastUITroop>(_ArcVibrantAvidUITroop.Values);
        foreach (LastUITroop baseUIFormsItem in ShowUIFormsList)
        {
            //Debug.Log("_DicCurrentShowUIForms---------" + baseUIFormsItem.transform.name);
            if (baseUIFormsItem.VibrantUIZone.UIForms_Type == UIFormType.PopUp)
            {
                //baseUIFormsItem.Hidding();
                StemUITroopItemPenalAgeAvidSyrup(baseUIFormsItem.GetType().Name);
            }
        }
        List<LastUITroop> CurrentUIFormsList = new List<LastUITroop>(_FurVibrantUITroop);
        foreach (LastUITroop baseUIFormsItem in CurrentUIFormsList)
        {
            //Debug.Log("_StaCurrentUIForms---------"+baseUIFormsItem.transform.name);
            //baseUIFormsItem.Hidding();
            StemUITroopItemPenalAgeAvidSyrup(baseUIFormsItem.GetType().Name);
        }
        //把当前窗体，加载到正在显示ui窗体缓存集合中 
        _ArcALLUITroop.TryGetValue(strUIFormsName, out baseUIFormsFromAllCache);
        if (baseUIFormsFromAllCache != null)
        {
            _ArcVibrantAvidUITroop.Add(strUIFormsName, baseUIFormsFromAllCache);
            baseUIFormsFromAllCache.Display(uiFormParams);
        }
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void ShadeUITroopPenalHintRoost(string uiFormName, object uiFormParams)
    {
        //ui窗体基类
        LastUITroop baseUIForm;
        //从所有窗体集合中得到的窗体
        LastUITroop baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _ArcVibrantAvidUITroop.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        bool havePopUp = false;
        foreach (LastUITroop uiforms in _ArcVibrantAvidUITroop.Values)
        {
            if (uiforms.VibrantUIZone.UIForms_Type == UIFormType.PopUp)
            {
                havePopUp = true;
                break;
            }
        }
        if (!havePopUp)
        {
            //把当前窗体，加载到正在显示集合中
            _ArcALLUITroop.TryGetValue(uiFormName, out baseUIFormFromAllCache);
            if (baseUIFormFromAllCache != null)
            {
                _ArcVibrantAvidUITroop.Add(uiFormName, baseUIFormFromAllCache);
                //显示当前窗体
                baseUIFormFromAllCache.Display(uiFormParams);

            }
        }
        else
        {
            _WaitUITroop.Add(new UIFormParams() { MyCordCook = uiFormName, MyCordExpose = uiFormParams });
        }
        
    }
    /// <summary>
    /// 卸载ui窗体从当前显示窗体集合缓存中，且显示其他原本需要显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void StemUITroopItemPenalAgeAvidSyrup(string strUIFormsName)
    {
        //ui窗体基类
        LastUITroop baseUIForms;
        _ArcVibrantAvidUITroop.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体 ，运行隐藏状态，且从正在显示ui窗体缓存集合中删除
        baseUIForms.Hidding();
        _ArcVibrantAvidUITroop.Remove(strUIFormsName);
        //正在显示ui窗体缓存与栈缓存集合里素有窗体进行再次显示
        //foreach (LastUITroop baseUIFormsItem in _DicCurrentShowUIForms.Values)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
        //foreach (LastUITroop baseUIFormsItem in _StaCurrentUIForms)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
    }
    /// <summary>
    /// ui窗体入栈
    /// 功能：1判断栈里是否已经有窗体，有则冻结
    ///   2先判断ui预设缓存集合是否有指定的ui窗体，有则处理
    ///   3指定ui窗体入栈
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void ChewUITroop(string strUIFormsName, object uiFormParams)
    {
        //ui预设窗体
        LastUITroop baseUI;
        //判断栈里是否已经有窗体,有则冻结
        if (_FurVibrantUITroop.Count > 0)
        {
            LastUITroop topUIForms = _FurVibrantUITroop.Peek();
            topUIForms.Defend();
            //Debug.Log("topUIForms是" + topUIForms.name);
        }
        //先判断ui预设缓存集合是否有指定ui窗体，有则处理
        _ArcALLUITroop.TryGetValue(strUIFormsName, out baseUI);
        if (baseUI != null)
        {
            baseUI.Display(uiFormParams);
        }
        else
        {
            Debug.Log(string.Format("/PushUIForms()/ baseUI==null! 核心错误，请检查 strUIFormsName={0} ", strUIFormsName));
        }
        //指定ui窗体入栈
        _FurVibrantUITroop.Push(baseUI);
       
    }

    /// <summary>
    /// ui窗体出栈逻辑
    /// </summary>
    private void RotUITroop()
    {

        if (_FurVibrantUITroop.Count >= 2)
        {
            //出栈逻辑
            LastUITroop topUIForms = _FurVibrantUITroop.Pop();
            //出栈的窗体进行隐藏
            topUIForms.Hidding(() => {
                //出栈窗体的下一个窗体逻辑
                LastUITroop nextUIForms = _FurVibrantUITroop.Peek();
                //下一个窗体重新显示处理
                nextUIForms.Redisplay();
            });
        }
        else if (_FurVibrantUITroop.Count == 1)
        {
            LastUITroop topUIForms = _FurVibrantUITroop.Pop();
            //出栈的窗体进行隐藏处理
            topUIForms.Hidding();
        }
    }


    /// <summary>
    /// 初始化ui窗体预设路径数据
    /// </summary>
    private void FlueUITroopCrushEarn()
    {
        IWealthMedical configMgr = new WealthMedicalAxCrop(LieCondor.SYS_PATH_UIFORMS_CONFIG_INFO);
        if (_ArcTroopCrush != null)
        {
            _ArcTroopCrush = configMgr.AddWorship;
        }
    }

    /// <summary>
    /// 初始化UI相机参数
    /// </summary>
    private void FlueLessen()
    {
        ////当渲染管线为URP时，将UI相机的渲染方式改为Overlay，并加入主相机堆栈
        //RenderPipelineAsset currentPipeline = GraphicsSettings.renderPipelineAsset;
        //if (currentPipeline != null && currentPipeline.name == "UniversalRenderPipelineAsset")
        //{
        //    UICamera = _TraUICamera.GetComponent<Camera>();
        //    UICamera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
        //    Camera.main.GetUniversalAdditionalCameraData().cameraStack.Add(_TraUICamera.GetComponent<Camera>());
        //}
    }

    /// <summary>
    /// 清空栈结构体集合
    /// </summary>
    /// <returns></returns>
    private bool GraceStackRider()
    {
        if(_FurVibrantUITroop!=null && _FurVibrantUITroop.Count >= 1)
        {
            _FurVibrantUITroop.Clear();
            return true;
        }
        return false;
    }
    /// <summary>
    /// 获取当前弹框ui的栈
    /// </summary>
    /// <returns></returns>
    public Stack<LastUITroop> CatVibrantCordPrize()
    {
        return _FurVibrantUITroop;
    }


    /// <summary>
    /// 根据panel名称获取panel gameObject
    /// </summary>
    /// <param name="uiFormName"></param>
    /// <returns></returns>
    public GameObject CatBlinkAxCook(string uiFormName)
    {
        //ui窗体基类
        LastUITroop baseUIForm;
        //如果正在显示的集合中存在该窗体，直接返回
        _ArcALLUITroop.TryGetValue(uiFormName, out baseUIForm);
        return baseUIForm?.gameObject;
    }

    /// <summary>
    /// 获取所有打开的panel（不包括Normal）
    /// </summary>
    /// <returns></returns>
    public List<GameObject> CatSummaryBasalt(bool containNormal = false)
    {
        List<GameObject> openingPanels = new List<GameObject>();
        List<LastUITroop> allUIFormsList = new List<LastUITroop>(_ArcALLUITroop.Values);
        foreach(LastUITroop panel in allUIFormsList)
        {
            if (panel.gameObject.activeInHierarchy)
            {
                if (containNormal || panel._VibrantUIZone.UIForms_Type != UIFormType.Normal)
                {
                    openingPanels.Add(panel.gameObject);
                }
            }
        }

        return openingPanels;
    }
}

public class UIFormParams
{
    public string MyCordCook;   // 窗体名称
    public object MyCordExpose; // 窗体参数
}
