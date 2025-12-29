using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AdSceneManager : MonoBehaviour
{
    public static AdSceneManager Instance;
    public bool IsTest;
    bool SdkIsInit;

    [DllImport("__Internal")]
    private static extern void AdSceneSetupWithChannel(string channel, string packageName);
    [DllImport("__Internal")]
    private static extern void AdSceneStop();
    [DllImport("__Internal")]
    private static extern void AdScenePlay();

    // 模拟鼠标状态（全局生效）
    private static bool isSimulatingMouseDown = false;
    private static Vector2 simulatedMousePos;
    // 记录当前按压的UI元素（用于按下/抬起配对）
    private GameObject currentPressedObject;
    // 标记模拟鼠标的“按下瞬间”和“抬起瞬间”
    private static bool simulatedMouseDownOnce = false;
    private static bool simulatedMouseUpOnce = false;
    Vector2 TouchPos;
    private float pressDownTime; // 记录按下时间戳
    private const float AntiShakeDelay = 0.05f; // 50ms防抖（可根据SDK调整）
    private bool isPendingUp = false; // 标记是否有未执行的抬起逻辑
    public TouchData tempData;
    private void Awake()
    {
        Instance = this;
    }

    // 帧末重置瞬间标记
    private void Update()
    {
        // 兜底：防抖时间到了，执行之前标记的抬起逻辑
        if (isPendingUp && Time.time - pressDownTime > AntiShakeDelay)
        {
         //   Debug.Log("AdScene补充执行");
            ExecuteUpLogic(tempData); // 补执行
            isPendingUp = false; // 执行完清空标记
        }

        if (SdkIsInit)
        {
            // 仅SDK初始化后重置，避免影响原生Input逻辑
            simulatedMouseDownOnce = false;
            simulatedMouseUpOnce = false;
        }

        // 如果sdk已经初始化成功 但是还能检测到鼠标点击 说明sdk已经自动关闭 重置sdk状态
        if (SdkIsInit && Input.GetMouseButtonDown(0))
        {
            SdkIsInit = false;
        }
    }

    // 重写 Input.GetMouseButton 相关逻辑（保留SdkIsInit判断）
    public bool GetMouseButton(int button)
    {
        if (!SdkIsInit)
            return Input.GetMouseButton(button);

        // SDK初始化后：仅响应左键，返回模拟按压状态
        return button == 0 && isSimulatingMouseDown;
    }

    public bool GetMouseButtonDown(int button)
    {
        if (!SdkIsInit) 
        {
            return Input.GetMouseButtonDown(button);
        }
        if (button != 0)
        {
            return false;
        }
        // 按下瞬间：模拟按压状态为true + 未标记过 → 返回true并标记（帧内可连续判断）
        if (isSimulatingMouseDown && !simulatedMouseDownOnce)
        {
            simulatedMouseDownOnce = true;
            return true;
        }
        return false;
    }

    public bool GetMouseButtonUp(int button)
    {
        if (!SdkIsInit)
            return Input.GetMouseButtonUp(button);

        if (button != 0) return false;

        // 抬起瞬间：模拟按压状态为false + 未标记过 → 返回true并标记（帧内可连续判断）
        if (!isSimulatingMouseDown && !simulatedMouseUpOnce)
        {
            simulatedMouseUpOnce = true;
            return true;
        }
        return false;
    }

    public void StopSDK()
    {
        if (Application.platform != RuntimePlatform.IPhonePlayer)
            return;
        AdSceneStop();
        print("AdSceneManager 停止");
    }

    public void PlaySDK()
    {
        if (Application.platform != RuntimePlatform.IPhonePlayer)
            return;
        AdScenePlay();
        print("AdSceneManager 播放");
    }

    public void SetupSDK()
    {
        if (Application.platform != RuntimePlatform.IPhonePlayer)
            return;
        if (!IsTest) //正式模式下没获得归因渠道不初始化sdk
        {
            if (string.IsNullOrEmpty(CashOutManager.CatPlethora().TrackerSource) || CashOutManager.CatPlethora().TrackerSource == "Null")
            {
                print("AdScene 归因渠道为空");
                return;
            }
        }
        string channel = CashOutManager.CatPlethora().TrackerSource;
        string packageName = Application.identifier;
        if (IsTest) //测试模式使用固定渠道和正式包名
        {
            channel = "Applovin";
            packageName = "com.wangnabegoland.bingoprecent";
        }
        AdSceneSetupWithChannel(channel, packageName);
    }

    public void OnAdSceneEvent(string eventData)
    {
       // Debug.Log("AdSceneSDK回调：" + eventData);
        try
        {
            TouchData touchData = JsonUtility.FromJson<TouchData>(eventData);
            TouchPos = new Vector2(touchData.x, Screen.height - touchData.y);
            SdkIsInit = true;
            HandleTouchEvent(touchData);
        }
        catch (System.Exception e)
        {
            Debug.LogError("AdScene 解析手势数据失败: " + e.Message);
        }
    }

    private void HandleTouchEvent(TouchData touchData)
    {
        simulatedMousePos = TouchPos;

        // 根据 eventType 模拟对应鼠标事件（低版本兼容版）
        switch (touchData.eventType)
        {
            case 0: // 按下 → 仅设置按压状态，不重置标记
                pressDownTime = Time.time; // 记录按下时间
                isSimulatingMouseDown = true;
                isPendingUp = false; // 重置未执行的抬起标记
                SimulatePointerDown();
                break;
            case 1: // 移动
                SimulatePointerMove();
                break;
            case 2: // 抬起 → 仅取消按压状态，不重置标记
                tempData = new TouchData
                {
                    eventType = touchData.eventType,
                    gestureType = touchData.gestureType,
                    x = touchData.x,
                    y = touchData.y
                };
                if (Time.time - pressDownTime <= AntiShakeDelay)
                {
                    isPendingUp = true;
                    return;
                }
                ExecuteUpLogic(touchData);
                break;
        }
    }

    private void ExecuteUpLogic(TouchData touchData)
    {
        isSimulatingMouseDown = false;
        SimulatePointerUp();
        //Debug.Log("AdSceneisExecute"+touchData.x);
        //Debug.Log("AdSceneisExecute" + touchData.y);
        //Debug.Log("AdSceneisExecuteeventType" + touchData.eventType);
        //Debug.Log("AdSceneisExecutegestureType" + touchData.gestureType);
        //Debug.Log("AdSceneisExecuteTouchPos" + TouchPos.x+"y"+ TouchPos.y);
        if (touchData.gestureType == 1)
            TriggerButtonClick(TouchPos);
    }


    // 模拟鼠标按下
    private void SimulatePointerDown()
    {
        // 射线检测当前位置的UI元素
        GameObject target = GetRaycastTarget(simulatedMousePos);
        if (target != null)
        {
            currentPressedObject = target;
            // 触发 OnPointerDown 事件
            IPointerDownHandler downHandler = target.GetComponent<IPointerDownHandler>();
            if (downHandler != null)
            {
                PointerEventData eventData = CreateBasePointerEventData();
                downHandler.OnPointerDown(eventData);
                Debug.Log($"模拟按下 UI: {target.name}");
            }
        }
    }

    // 模拟鼠标移动（调用 OnPointerEnter/OnPointerExit/OnDrag 方法）
    private void SimulatePointerMove()
    {
        GameObject target = GetRaycastTarget(simulatedMousePos);
        // 处理hover切换（离开之前的元素，进入新元素）
        if (currentPressedObject != target && currentPressedObject != null)
        {
            IPointerExitHandler exitHandler = currentPressedObject.GetComponent<IPointerExitHandler>();
            exitHandler?.OnPointerExit(CreateBasePointerEventData());
        }
        if (target != null && currentPressedObject != target)
        {
            IPointerEnterHandler enterHandler = target.GetComponent<IPointerEnterHandler>();
            enterHandler?.OnPointerEnter(CreateBasePointerEventData());
        }
        // 处理拖拽（如果正在拖拽）
        if (isSimulatingMouseDown && currentPressedObject != null)
        {
            IDragHandler dragHandler = currentPressedObject.GetComponent<IDragHandler>();
            if (dragHandler != null)
            {
                PointerEventData eventData = CreateBasePointerEventData();
                eventData.delta = simulatedMousePos - eventData.pressPosition; // 计算移动偏移
                dragHandler.OnDrag(eventData);
            }
        }
    }

    // 模拟鼠标抬起
    private void SimulatePointerUp()
    {
        if (currentPressedObject != null)
        {
            // 触发 OnPointerUp 事件
            IPointerUpHandler upHandler = currentPressedObject.GetComponent<IPointerUpHandler>();
            if (upHandler != null)
            {
                PointerEventData eventData = CreateBasePointerEventData();
                upHandler.OnPointerUp(eventData);
                Debug.Log($"模拟抬起 UI: {currentPressedObject.name}");
            }
            currentPressedObject = null;
        }
    }

    // 创建基础 PointerEventData（低版本兼容，仅设置必要属性）
    private PointerEventData CreateBasePointerEventData()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = simulatedMousePos;
        eventData.pressPosition = simulatedMousePos;
        eventData.button = PointerEventData.InputButton.Left; // 模拟左键操作
        return eventData;
    }

    // 射线检测获取当前位置的UI元素
    private GameObject GetRaycastTarget(Vector2 pos)
    {
        if (EventSystem.current == null) return null;

        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = pos;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        // 返回第一个射线命中的UI元素（忽略未激活/不可交互的）
        foreach (var result in results)
        {
            if (result.gameObject.activeInHierarchy && result.gameObject.GetComponent<Selectable>()?.interactable == true)
            {
                return result.gameObject;
            }
        }
        return null;
    }

    private void TriggerButtonClick(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return;

        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        if (results.Count > 0)
        {
            GameObject targetObject = results[0].gameObject;
            print($"AdScene 点击到的UI元素: {targetObject.name}");
            // 2.1 优先处理Button
            if (HandleButton(targetObject)) { return; }

            // 2.2 处理InputField（模拟点击激活输入）
            if (HandleInputField(targetObject, eventData)) { return; }

            // 2.3 处理Toggle（切换选中状态）
            if (HandleToggle(targetObject)) { return; }
        }
    }

    // 子方法：处理Button组件
    private bool HandleButton(GameObject target)
    {
        // 查找当前对象的Button
        Button btn = target.GetComponent<Button>();
        if (btn != null && btn.interactable)
        {
            btn.onClick.Invoke();
            Debug.Log($"Ljgb 触发按钮点击: {target.name}");
            return true;
        }
        // 查找父对象的Button
        btn = target.GetComponentInParent<Button>();
        if (btn != null && btn.interactable)
        {
            btn.onClick.Invoke();
            Debug.Log($"Ljgb 触发父对象按钮点击: {btn.gameObject.name}");
            return true;
        }
        return false;
    }

    // 子方法：处理InputField组件（激活输入/模拟点击）
    private bool HandleInputField(GameObject target, PointerEventData eventData)
    {
        // 查找当前对象/父对象的InputField
        InputField input = target.GetComponent<InputField>();
        if (input == null)
        {
            input = target.GetComponentInParent<InputField>();
        }

        if (input != null && input.interactable)
        {
            // 模拟点击激活输入框（聚焦+弹出键盘）
            input.ActivateInputField();
            Debug.Log($"Ljgb 激活输入框: {input.gameObject.name}");
            return true;
        }
        return false;
    }

    // 子方法：处理Toggle组件（切换选中状态）
    private bool HandleToggle(GameObject target)
    {
        // 查找当前对象/父对象的Toggle
        Toggle toggle = target.GetComponent<Toggle>();
        if (toggle == null)
        {
            toggle = target.GetComponentInParent<Toggle>();
        }

        if (toggle != null && toggle.interactable)
        {
            // 切换选中状态（模拟点击）
            toggle.isOn = !toggle.isOn;
            // 主动触发OnValueChanged回调（避免仅改值不触发事件）
            toggle.onValueChanged.Invoke(toggle.isOn);
            Debug.Log($"Ljgb 切换Toggle状态: {toggle.gameObject.name} | 选中状态: {toggle.isOn}");
            return true;
        }
        return false;
    }

    public Vector2 GetMousePos()
    {
        if (SdkIsInit)
        {
            //print($"AdScene 使用回调坐标: {TouchPos}");
            return TouchPos;
        }
        else
        {
            //print($"AdScene 使用鼠标坐标: {Input.mousePosition}");
            return Input.mousePosition;
        }
    }
}

// 外层JSON模型
[System.Serializable]
public class AdSceneEventWrapper
{
    public string eventName;
    public int eventType;
    public TouchData eventData;
}

[System.Serializable]
public class TouchData
{
    public float y;
    public float x;
    public int eventType;
    public int gestureType;
}