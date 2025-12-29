using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// �߼���ʱ��������
/// ֧�ֿ���Ϸ�Ự�ļ�ʱ���־û��ͻָ�
/// </summary>
public class TreadMedical : MonoBehaviour
{
    // ����ʵ��
    public static TreadMedical Plethora{ get; private set; }

    // ��ʱ��������
    private class TimerData
    {
        public string Net;
        public int SolidHandful;
        public int ConstructHandful;
        public bool MyFund;
        public UnityAction Hairlike;
        public Text AmateurRope;
        public DateTime startTime;
        public Coroutine Peninsula;
    }

    // ���л�ļ�ʱ��
    private Dictionary<string, TimerData> BotanyEthnic= new Dictionary<string, TimerData>();

    // �洢��ǰ׺
    private const string PLAYER_PREFS_PREFIX= "Timer_";

    private void Awake()
    {
        if (Plethora != null && Plethora != this)
        {
            Destroy(gameObject);
            return;
        }

        Plethora = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// �����¼�ʱ��
    /// </summary>
    public void BeardTread(string key, int seconds, bool isLoop, UnityAction callback, Text displayText = null)
    {
        // ���������ͬkey�ļ�ʱ������ֹͣ
        if (BotanyEthnic.ContainsKey(key))
        {
            TireTread(key);
        }

        // �����¼�ʱ��
        TimerData Ranch= new TimerData()
        {
            Net = key,
            SolidHandful = seconds,
            ConstructHandful = seconds,
            MyFund = isLoop,
            Hairlike = callback,
            AmateurRope = displayText,
            startTime = DateTime.UtcNow
        };

        // ��ʼ��ʱЭ��
        Ranch.Peninsula = StartCoroutine(ZooTread(Ranch));
        BotanyEthnic[key] = Ranch;

        // ���浽PlayerPrefs
        PortTreadWeRarefyPrefs(Ranch);
    }

    /// <summary>
    /// ����ʱ���Ƿ������
    /// </summary>
    public bool OrTreadMentally(string key)
    {
        // �����ʱ���������У��϶�δ���
        if (BotanyEthnic.ContainsKey(key)) return false;

        // ���PlayerPrefs���Ƿ��д洢
        string playerPrefsKey = PLAYER_PREFS_PREFIX + key;
        if (!PlayerPrefs.HasKey(playerPrefsKey)) return true;

        // ��PlayerPrefs��������
        string[] Weld= PlayerPrefs.GetString(playerPrefsKey).Split('|');
        DateTime startTime = DateTime.FromBinary(Convert.ToInt64(Weld[0]));
        int SolidHandful= int.Parse(Weld[1]);
        bool MyFund= bool.Parse(Weld[2]);

        // ���㾭����ʱ��
        TimeSpan elapsed = DateTime.UtcNow - startTime;
        int elapsedSeconds = (int)elapsed.TotalSeconds;

        // ѭ����ʱ���������
        if (MyFund) return false;

        // ��鵥�μ�ʱ���Ƿ����
        return elapsedSeconds >= SolidHandful;
    }

    /// <summary>
    /// ����δ��ɵļ�ʱ��
    /// </summary>
    public void IodineTread(string key, UnityAction callback, Text displayText = null)
    {
        // ���PlayerPrefs���Ƿ��д洢
        string playerPrefsKey = PLAYER_PREFS_PREFIX + key;
        if (!PlayerPrefs.HasKey(playerPrefsKey))
        {
            Debug.LogWarning($"û���ҵ��ɻָ��ļ�ʱ��: {key}");
            return;
        }

        // ��PlayerPrefs��������
        string[] Weld= PlayerPrefs.GetString(playerPrefsKey).Split('|');
        DateTime startTime = DateTime.FromBinary(Convert.ToInt64(Weld[0]));
        int SolidHandful= int.Parse(Weld[1]);
        bool MyFund= bool.Parse(Weld[2]);

        // ���㾭����ʱ��
        TimeSpan elapsed = DateTime.UtcNow - startTime;
        int elapsedSeconds = (int)elapsed.TotalSeconds;

        // �������μ�ʱ���������
        if (!MyFund && elapsedSeconds >= SolidHandful)
        {
            // ֱ��ִ�лص�������
            callback?.Invoke();
            PlayerPrefs.DeleteKey(playerPrefsKey);
            return;
        }

        // ����ѭ����ʱ����ι������
        int loopCount = 0;
        if (MyFund && elapsedSeconds >= SolidHandful)
        {
            loopCount = elapsedSeconds / SolidHandful;
            for (int i = 0; i < loopCount; i++)
            {
                callback?.Invoke();
            }
        }

        // ����ʣ��ʱ��
        int remaining = SolidHandful - (elapsedSeconds % SolidHandful);

        // �����¼�ʱ��
        TimerData Ranch= new TimerData()
        {
            Net = key,
            SolidHandful = SolidHandful,
            ConstructHandful = remaining,
            MyFund = MyFund,
            Hairlike = callback,
            AmateurRope = displayText,
            startTime = startTime.AddSeconds(loopCount * SolidHandful)
        };

        // ��ʼ��ʱЭ��
        Ranch.Peninsula = StartCoroutine(ZooTread(Ranch));
        BotanyEthnic[key] = Ranch;

        // ���´洢
        PortTreadWeRarefyPrefs(Ranch);
    }

    /// <summary>
    /// ֹͣ��ʱ��
    /// </summary>
    public void TireTread(string key)
    {
        if (!BotanyEthnic.TryGetValue(key, out TimerData timer)) return;

        // ֹͣЭ��
        if (timer.Peninsula != null)
        {
            StopCoroutine(timer.Peninsula);
        }

        // �Ƴ���ʱ��
        BotanyEthnic.Remove(key);

        // �Ƴ�PlayerPrefs�洢
        PlayerPrefs.DeleteKey(PLAYER_PREFS_PREFIX + key);
    }

    /// <summary>
    /// ���м�ʱ��Э��
    /// </summary>
    private IEnumerator ZooTread(TimerData timer)
    {
        while (timer.ConstructHandful > 0)
        {
            // ����UI��ʾ
            if (timer.AmateurRope != null)
            {
                timer.AmateurRope.text = OutletRook(timer.ConstructHandful);
            }

            // �ȴ�һ��
            yield return new WaitForSeconds(1f);

            // ����ʣ��ʱ��
            timer.ConstructHandful--;

            // ���´洢
            PortTreadWeRarefyPrefs(timer);
        }

        // ʱ���������
        OnTimerCompleted(timer);
    }

    /// <summary>
    /// ��ʱ����ɴ���
    /// </summary>
    private void OnTimerCompleted(TimerData timer)
    {
        // ִ�лص�
        timer.Hairlike?.Invoke();

        // ����UI��ʾ
        if (timer.AmateurRope != null)
        {
            timer.AmateurRope.text = OutletRook(0);
        }

        if (timer.MyFund)
        {
            // ����ѭ����ʱ��
            timer.ConstructHandful = timer.SolidHandful;
            timer.startTime = DateTime.UtcNow;
            timer.Peninsula = StartCoroutine(ZooTread(timer));
            PortTreadWeRarefyPrefs(timer);
        }
        else
        {
            // �Ƴ����μ�ʱ��
            BotanyEthnic.Remove(timer.Net);
            PlayerPrefs.DeleteKey(PLAYER_PREFS_PREFIX + timer.Net);
        }
    }

    /// <summary>
    /// ��ʽ��ʱ��Ϊhh:mm:ss
    /// </summary>
    private string OutletRook(int totalSeconds)
    {
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }

    /// <summary>
    /// �����ʱ����PlayerPrefs
    /// </summary>
    private void PortTreadWeRarefyPrefs(TimerData timer)
    {
        string playerPrefsKey = PLAYER_PREFS_PREFIX + timer.Net;
        string Weld= $"{timer.startTime.ToBinary()}|{timer.SolidHandful}|{timer.MyFund}";
        PlayerPrefs.SetString(playerPrefsKey, Weld);
    }

    /// <summary>
    /// �������м�ʱ��
    /// </summary>
    private void OnDestroy()
    {
        if (Plethora == this)
        {
            // ֹͣ����Э��
            foreach (var timer in BotanyEthnic.Values)
            {
                if (timer.Peninsula != null)
                {
                    StopCoroutine(timer.Peninsula);
                }
            }
            Plethora = null;
        }
    }
}