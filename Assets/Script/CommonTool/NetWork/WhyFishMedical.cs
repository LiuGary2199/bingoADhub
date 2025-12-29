/**
 * 网络请求管理器
 * 功能：
 * 1. 支持GET/POST请求
 * 2. 自动超时重试机制
 * 3. 并发请求处理
 * 4. 请求头自定义
 * 5. 资源自动释放
 ***/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class WhyFishMedical : ExpoImbalance<WhyFishMedical>
{
    // 配置参数
    private const float DEFAULT_TIMEOUT= 3f;      // 默认超时时间（秒）
    private const int MAX_RETRY_COUNT= 5;         // 最大重试次数
    private const float RETRY_INTERVAL= 0.5f;     // 重试间隔时间（秒）

    // 请求任务池，用于管理所有进行中的请求
    private Dictionary<string, RequestTask> VisitorSpeck= new Dictionary<string, RequestTask>();

    /// <summary>
    /// 请求类型枚举
    /// </summary>
    public enum RequestType
    {
        GET,    // GET请求
        POST    // POST请求
    }

    /// <summary>
    /// 请求任务类，封装单个请求的所有信息
    /// </summary>
    private class RequestTask
    {
        public string VarietyTo{ get; set; }                  // 请求唯一标识
        public string Law{ get; set; }                       // 请求URL
        public RequestType Zone{ get; set; }                 // 请求类型
        public WWWForm Cord{ get; set; }                     // POST请求表单数据
        public Dictionary<string, string> Frontal{ get; set; }// 请求头
        public Action<UnityWebRequest> ItOperate{ get; set; } // 成功回调
        public Action ItChug{ get; set; }                    // 失败回调
        public int PreenRumen{ get; set; }                   // 当前重试次数
        public float Denmark{ get; set; }                    // 超时时间
        public bool OrSmother{ get; set; }                   // 是否正在执行
        public UnityWebRequest AlaVariety{ get; set; }       // UnityWebRequest实例
        public byte[] FewEarn{ get; set; }  // 用于JSON数据

        /// <summary>
        /// 请求任务构造函数
        /// </summary>
        /// <param name="requestId">请求ID</param>
        /// <param name="url">请求URL</param>
        /// <param name="type">请求类型</param>
        /// <param name="success">成功回调</param>
        /// <param name="fail">失败回调</param>
        /// <param name="timeout">超时时间</param>
        public RequestTask(string requestId, string url, RequestType type, Action<UnityWebRequest> success, Action fail, float timeout = DEFAULT_TIMEOUT)
        {
            VarietyTo = requestId;
            Law = url;
            Zone = type;
            ItOperate = success;
            ItChug = fail;
            Denmark = timeout;
            PreenRumen = 0;
            OrSmother = false;
            Frontal = new Dictionary<string, string>();
        }
    }

    //get请求列表
    private List<WhyFishCatOrange> WhyFishCatItem;
    //post请求列表
    private List<WhyFishTallOrange> WhyFishTallItem;
    public WhyFishMedical()
    {
        //初始化
        WhyFishCatItem = new List<WhyFishCatOrange>();
        WhyFishTallItem = new List<WhyFishTallOrange>();
    }

    /// <summary>
    /// 获取当前Get请求列表中请求的个数
    /// </summary>
    public int CatWhyFishCatItemRumen    {
        get { return WhyFishCatItem.Count; }
    }

    /// <summary>
    /// 获取当前Post请求列表中请求的个数
    /// </summary>
    public int CatWhyFishTallItemRumen    {
        get { return WhyFishTallItem.Count; }
    }

    /// <summary>
    /// 发起GET请求
    /// </summary>
    /// <param name="url">请求URL</param>
    /// <param name="success">成功回调</param>
    /// <param name="fail">失败回调，参数为错误信息</param>
    /// <param name="timeout">超时时间（秒）</param>
    /// <param name="headers">自定义请求头</param>
    public void DiskCat(string url, Action<UnityWebRequest> success, Action fail, float timeout = DEFAULT_TIMEOUT, Dictionary<string, string> headers = null)
    {
        if (string.IsNullOrEmpty(url))
        {
            print("URL不能为空");
            return;
        }

        string requestId = Guid.NewGuid().ToString();
        var Line= new RequestTask(requestId, url, RequestType.GET, success, fail, timeout);
        if (headers != null)
        {
            Line.Frontal = headers;
        }
        VisitorSpeck[requestId] = Line;
        StartCoroutine(ReddishVariety(Line));
    }

    /// <summary>
    /// 发起POST请求
    /// </summary>
    /// <param name="url">请求URL</param>
    /// <param name="form">POST表单数据</param>
    /// <param name="success">成功回调</param>
    /// <param name="fail">失败回调，参数为错误信息</param>
    /// <param name="timeout">超时时间（秒）</param>
    /// <param name="headers">自定义请求头</param>
    public void DiskTall(string url, WWWForm form, Action<UnityWebRequest> success, Action fail, float timeout = DEFAULT_TIMEOUT, Dictionary<string, string> headers = null)
    {
        if (string.IsNullOrEmpty(url))
        {
            print("URL不能为空");
            return;
        }

        string requestId = Guid.NewGuid().ToString();
        var Line= new RequestTask(requestId, url, RequestType.POST, success, fail, timeout);
        Line.Cord = form;
        if (headers != null)
        {
            Line.Frontal = headers;
        }
        VisitorSpeck[requestId] = Line;
        StartCoroutine(ReddishVariety(Line));
    }

    /// <summary>
    /// 发送JSON格式的POST请求
    /// </summary>
    /// <param name="url">请求URL</param>
    /// <param name="jsonData">JSON数据</param>
    /// <param name="success">成功回调</param>
    /// <param name="fail">失败回调</param>
    /// <param name="timeout">超时时间（秒）</param>
    /// <param name="headers">自定义请求头</param>
    public void DiskTallCrop(string url, string jsonData, Action<UnityWebRequest> success, Action fail, float timeout = DEFAULT_TIMEOUT, Dictionary<string, string> headers = null)
    {
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogError("URL不能为空");
            return;
        }

        string requestId = Guid.NewGuid().ToString();
        var Line= new RequestTask(requestId, url, RequestType.POST, success, fail, timeout);

        // 设置JSON数据
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        Line.FewEarn = bodyRaw;

        if (headers != null)
        {
            Line.Frontal = headers;
            //print("+++++ 请求头内容： "+ string.Join(", ", headers.Select(h => $"{h.Key}: {h.Value}")));
        }
        // 确保设置Content-Type
        if (!Line.Frontal.ContainsKey("Content-Type"))
        {
            Line.Frontal["Content-Type"] = "application/json";
        }

        VisitorSpeck[requestId] = Line;
        StartCoroutine(ReddishVariety(Line));
    }

    /// <summary>
    /// 处理请求的协程
    /// 包含：请求发送、超时检测、自动重试、结果处理
    /// </summary>
    /// <param name="task">请求任务对象</param>
    private IEnumerator ReddishVariety(RequestTask task)
    {
        while (task.PreenRumen < MAX_RETRY_COUNT)
        {
            task.OrSmother = true;

            // 创建请求
            task.AlaVariety = CerealAlaVariety(task);

            // 添加请求头
            foreach (var header in task.Frontal)
            {
                task.AlaVariety.SetRequestHeader(header.Key, header.Value);
            }

            float elapsedTime = 0f;
            bool isTimeout = false;

            task.AlaVariety.SendWebRequest();

            // 等待请求完成或超时
            while (!task.AlaVariety.isDone)
            {
                elapsedTime += Time.deltaTime;
                if (elapsedTime >= task.Denmark)
                {
                    isTimeout = true;
                    break;
                }
                yield return null;
            }

            // 处理请求结果
            if (!isTimeout && !task.AlaVariety.isNetworkError && !task.AlaVariety.isHttpError)
            {
                // 请求成功
                task.ItOperate?.Invoke(task.AlaVariety);
                WithoutVariety(task);
                yield break;
            }
            else
            {
                // 获取错误信息
                string errorMessage = isTimeout ? "请求超时" : task.AlaVariety.error;

                // 请求失败，准备重试
                task.PreenRumen++;
                if (task.PreenRumen >= MAX_RETRY_COUNT)
                {
                    Debug.LogError($"请求失败 (重试{MAX_RETRY_COUNT}次后): {task.Law}, 错误: {errorMessage}");
                    task.ItChug?.Invoke();
                    WithoutVariety(task);
                    yield break;
                }
                else
                {
                    Debug.Log($"请求失败，准备重试 ({task.PreenRumen}/{MAX_RETRY_COUNT}). URL: {task.Law}, 错误: {errorMessage}");
                    task.AlaVariety.Dispose();
                    yield return new WaitForSeconds(RETRY_INTERVAL);
                }
            }
        }
    }

    /// <summary>
    /// 根据请求类型创建对应的UnityWebRequest实例
    /// </summary>
    /// <param name="task">请求任务对象</param>
    /// <returns>配置好的UnityWebRequest实例</returns>
    private UnityWebRequest CerealAlaVariety(RequestTask task)
    {
        UnityWebRequest request = null;

        switch (task.Zone)
        {
            case RequestType.GET:
                request = UnityWebRequest.Get(task.Law);
                break;

            case RequestType.POST:
                if (task.FewEarn != null)
                {
                    // 发送JSON数据
                    request = new UnityWebRequest(task.Law, "POST");
                    request.uploadHandler = new UploadHandlerRaw(task.FewEarn);
                    request.downloadHandler = new DownloadHandlerBuffer();
                }
                else
                {
                    // 发送表单数据
                    request = UnityWebRequest.Post(task.Law, task.Cord ?? new WWWForm());
                }
                break;
        }

        // 设置超时
        request.timeout = Mathf.CeilToInt(task.Denmark);

        return request;
    }

    /// <summary>
    /// 清理请求资源
    /// 包括：释放UnityWebRequest、从请求池移除、重置状态
    /// </summary>
    /// <param name="task">要清理的请求任务</param>
    private void WithoutVariety(RequestTask task)
    {
        if (task == null) return;

        try
        {
            if (task.AlaVariety != null)
            {
                task.AlaVariety.Dispose();
            }
            task.OrSmother = false;
            VisitorSpeck.Remove(task.VarietyTo);
        }
        catch (Exception e)
        {
            Debug.LogError($"清理请求资源时发生错误: {e.Message}");
        }
    }

    /// <summary>
    /// 取消指定的请求
    /// </summary>
    /// <param name="requestId">要取消的请求ID</param>
    public void BeaconVariety(string requestId)
    {
        if (VisitorSpeck.TryGetValue(requestId, out RequestTask task))
        {
            if (task.OrSmother)
            {
                task.AlaVariety?.Abort();
            }
            WithoutVariety(task);
        }
    }

    /// <summary>
    /// 取消所有正在进行的请求
    /// 通常在场景切换或应用退出时调用
    /// </summary>
    public void BeaconLaySpecific()
    {
        if (VisitorSpeck == null) return;

        try
        {
            foreach (var task in VisitorSpeck.Values)
            {
                if (task != null && task.OrSmother && task.AlaVariety != null)
                {
                    try
                    {
                        task.AlaVariety.Abort();
                        task.AlaVariety.Dispose();
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"清理请求时发生异常: {e.Message}");
                    }
                }
            }
            VisitorSpeck.Clear();
        }
        catch (Exception e)
        {
            Debug.LogError($"CancelAllRequests发生异常: {e.Message}");
        }
    }

    /// <summary>
    /// Unity销毁回调
    /// 确保在对象销毁时清理所有请求
    /// </summary>
    private void OnDestroy()
    {
        try
        {
            if (this != null && gameObject != null && gameObject.activeInHierarchy)
            {
                BeaconLaySpecific();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"OnDestroy清理资源时发生异常: {e.Message}");
        }
    }

    /// <summary>
    /// Unity应用退出回调
    /// 确保在应用退出时清理所有请求
    /// </summary>
    private void OnApplicationQuit()
    {
        BeaconLaySpecific();
    }

}
