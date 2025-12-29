//using UnityEngine;
//using UnityEngine.UI;
//using System;
//using System.Collections;
//using System.Collections.Generic;

//public class EastRookTread : MonoBehaviour
//{
//    #region Imbalance Implementation
//    private static EastRookTread _instance;
//    public static EastRookTread Instance
//    {
//        get
//        {
//            if (_instance == null)
//            {
//                GameObject go = new GameObject("EastRookTread");
//                _instance = go.AddComponent<EastRookTread>();
//                DontDestroyOnLoad(go);
//            }
//            return _instance;
//        }
//    }
//    #endregion

//    #region Timer Data Structure
//    [System.Serializable]
//    private class TimerSaveData
//    {
//        public float initialDuration;
//        public string startTime; // ISO 8601��ʽ
//        public bool isLooping;
//    }

//    private class ActiveTimer
//    {
//        public string key;
//        public Text displayText;
//        public Action callback;
//        public Coroutine coroutine;
//        public DateTime startTime;
//        public float initialDuration;
//        public bool isLooping;
//    }
//    #endregion

//    #region Private Variables
//    private Dictionary<string, ActiveTimer> _activeTimers = new Dictionary<string, ActiveTimer>();
//    private const string SAVE_PREFIX = "Timer_";
//    #endregion

//    #region Public Methods
//    public void StartTimer(string key, float seconds, Text text, bool loop, Action callback)
//    {
//        // ֹͣ���м�ʱ��
//        StopTimer(key);

//        // �����¼�ʱ��
//        var timer = new ActiveTimer
//        {
//            key = key,
//            displayText = text,
//            callback = callback,
//            startTime = DateTime.UtcNow,
//            initialDuration = seconds,
//            isLooping = loop
//        };

//        // �����ʼ״̬
//        SaveTimerState(key, new TimerSaveData
//        {
//            initialDuration = seconds,
//            startTime = timer.startTime.ToString("o"),
//            isLooping = loop
//        });

//        _activeTimers[key] = timer;
//        timer.coroutine = StartCoroutine(TimerCoroutine(timer));
//    }

//    public void StopTimer(string key)
//    {
//        if (!_activeTimers.TryGetValue(key, out var timer)) return;

//        if (timer.coroutine != null)
//            StopCoroutine(timer.coroutine);

//        _activeTimers.Remove(key);
//        PlayerPrefs.DeleteKey(SAVE_PREFIX + key);
//    }

//    public void RestoreTimer(string key, Text text = null)
//    {
//        // ����Ѿ������������κβ���
//        if (_activeTimers.ContainsKey(key)) return;

//        // �Ӵ洢��������
//        var savedData = LoadTimerState(key);
//        if (savedData == null) return;

//        // ���㾭����ʱ��
//        var startTime = DateTime.Parse(savedData.startTime);
//        var elapsed = DateTime.UtcNow - startTime;
//        float elapsedSeconds = (float)elapsed.TotalSeconds;

//        // ����ʣ��ʱ�䣨����ѭ����
//        float remaining = savedData.initialDuration;
//        if (savedData.isLooping)
//        {
//            remaining -= elapsedSeconds % savedData.initialDuration;
//        }
//        else
//        {
//            remaining -= elapsedSeconds;
//            if (remaining <= 0)
//            {
//                PlayerPrefs.DeleteKey(SAVE_PREFIX + key);
//                return;
//            }
//        }

//        // �����ָ��ļ�ʱ��
//        var timer = new ActiveTimer
//        {
//            key = key,
//            displayText = text,
//            startTime = startTime,
//            initialDuration = savedData.initialDuration,
//            isLooping = savedData.isLooping
//        };

//        _activeTimers[key] = timer;
//        timer.coroutine = StartCoroutine(TimerCoroutine(timer));
//    }

//    public bool IsTimerFinished(string key)
//    {
//        // ����ڴ����л�Ծ��ʱ�����϶�δ����
//        if (_activeTimers.ContainsKey(key)) return false;

//        // ���洢�е�����
//        var savedData = LoadTimerState(key);
//        if (savedData == null) return true;

//        // �����Ƿ���������Ե��μ�ʱ����
//        if (savedData.isLooping) return false;

//        var startTime = DateTime.Parse(savedData.startTime);
//        var elapsed = DateTime.UtcNow - startTime;
//        return elapsed.TotalSeconds >= savedData.initialDuration;
//    }

//    public float GetRemainingTime(string key)
//    {
//        if (_activeTimers.TryGetValue(key, out var timer))
//        {
//            var elapsed = DateTime.UtcNow - timer.startTime;
//            if (timer.isLooping)
//            {
//                return timer.initialDuration - (float)(elapsed.TotalSeconds % timer.initialDuration);
//            }
//            return Mathf.Max(0, timer.initialDuration - (float)elapsed.TotalSeconds);
//        }
//        return 0;
//    }
//    #endregion

//    #region Private Methods
//    private IEnumerator TimerCoroutine(ActiveTimer timer)
//    {
//        while (true)
//        {
//            // ����ʣ��ʱ��
//            float remaining = GetRemainingTime(timer.key);

//            // ����UI��ʾ
//            if (timer.displayText != null)
//            {
//                try
//                {
//                    var ts = TimeSpan.FromSeconds(remaining);
//                    timer.displayText.text = $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
//                }
//                catch (MissingReferenceException)
//                {
//                    timer.displayText = null;
//                }
//            }

//            // ����Ƿ񴥷��ص�
//            if (remaining <= 0)
//            {
//                timer.callback?.Invoke();

//                if (!timer.isLooping)
//                {
//                    StopTimer(timer.key);
//                    yield break;
//                }
//            }

//            yield return null;
//        }
//    }

//    private void SaveTimerState(string key, TimerSaveData data)
//    {
//        string json = JsonUtility.ToJson(data);
//        PlayerPrefs.SetString(SAVE_PREFIX + key, json);
//        PlayerPrefs.Save();
//    }

//    private TimerSaveData LoadTimerState(string key)
//    {
//        if (!PlayerPrefs.HasKey(SAVE_PREFIX + key))
//            return null;

//        string json = PlayerPrefs.GetString(SAVE_PREFIX + key);
//        return JsonUtility.FromJson<TimerSaveData>(json);
//    }
//    #endregion

//    #region Unity Lifecycle
//    void OnApplicationQuit()
//    {
//        PlayerPrefs.Save();
//    }
//    #endregion
//}