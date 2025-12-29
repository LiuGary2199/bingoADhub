/***
 * 
 * 音乐管理器
 * 
 * **/
using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinonKea : ExpoImbalance<PinonKea>
{
    //音频组件管理队列的对象
    private BeastBarrenJudge BeastJudge;
    // 用于播放背景音乐的音乐源
    private AudioSource m_AnPinon= null;
    //播放音效的音频组件管理列表
    private List<AudioSource> SuitBeastBarrenItem;
    //检查已经播放的音频组件列表中没有播放的组件的更新频率
    private float StintShortage= 2f;
    //背景音乐开关
    private bool _BgPinonWillow;
    //音效开关
    private bool _HalitePinonWillow;
    //音乐音量
    private float _MyUnfold= 1f;
    //音效音量
    private float _HaliteUnfold= 1f;
    string BGM_Cook= "";

    public Dictionary<string, BeastModel> BeastWorshipRuin;

    // 控制背景音乐音量大小
    public float MyUnfold    {
        get
        {
            return BgPinonWillow ? YewUnfold(BGM_Cook) : 0f;
        }
        set
        {
            _MyUnfold = value;
            //背景音乐开的状态下，声音随控制调节
        }
    }

    //控制音效音量的大小
    public float HaliteRancho    {
        get { return _HaliteUnfold; }
        set
        {
            _HaliteUnfold = value;
            BetLayHaliteUnfold();
        }
    }
    //控制背景音乐开关
    public bool BgPinonWillow    {
        get
        {     
            _BgPinonWillow = PortEarnMedical.CatYean("_BgMusicSwitch");
            Debug.Log("得到音乐 = " + _BgPinonWillow);
            return _BgPinonWillow;
        }
        set
        {
            if (m_AnPinon)
            {
                _BgPinonWillow = value;
                PortEarnMedical.BetYean("_BgMusicSwitch", _BgPinonWillow);
                m_AnPinon.volume = MyUnfold;
                Debug.Log("设置音乐 = " + _BgPinonWillow);
            }
        }
    }
    public void UseLegRoostBedRook()
    {
        m_AnPinon.volume = 0;
    }
    public void UseLegAquiferBedRook()
    {
        m_AnPinon.volume = MyUnfold;
    }
    //控制音效开关
    public bool HalitePinonWillow    {
        get
        {
            _HalitePinonWillow = PortEarnMedical.CatYean("_EffectMusicSwitch");
            return _HalitePinonWillow;
        }
        set
        {
            _HalitePinonWillow = value;
            PortEarnMedical.BetYean("_EffectMusicSwitch", _HalitePinonWillow);

        }
    }
    public PinonKea()
    {
        SuitBeastBarrenItem = new List<AudioSource>();
    }
    protected override void Awake()
    {
        if (!PlayerPrefs.HasKey("first_music_setBool") || !PortEarnMedical.CatYean("first_music_set"))
        {
            PortEarnMedical.BetYean("first_music_set", true);
            PortEarnMedical.BetYean("_BgMusicSwitch", true);
            PortEarnMedical.BetYean("_EffectMusicSwitch", true);
        }
        BeastJudge = new BeastBarrenJudge(this);

        TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
        BeastWorshipRuin = JsonMapper.ToObject<Dictionary<string, BeastModel>>(json.text);
    }
    private void Start()
    {
        StartCoroutine(nameof(StintMyHueBeastVaccinate));
    }
    /// <summary>
    /// 定时检查没有使用的音频组件并回收
    /// </summary>
    /// <returns></returns>
    IEnumerator StintMyHueBeastVaccinate()
    {
        while (true)
        {
            //定时更新
            yield return new WaitForSeconds(StintShortage);
            for (int i = 0; i < SuitBeastBarrenItem.Count; i++)
            {
                //防止数据越界
                if (i < SuitBeastBarrenItem.Count)
                {
                    //确保物体存在
                    if (SuitBeastBarrenItem[i])
                    {
                        //音频为空或者没有播放为返回队列条件
                        if ((SuitBeastBarrenItem[i].clip == null || !SuitBeastBarrenItem[i].isPlaying))
                        {
                            //返回队列
                            BeastJudge.UnHueBeastVaccinate(SuitBeastBarrenItem[i]);
                            //从播放列表中删除
                            SuitBeastBarrenItem.Remove(SuitBeastBarrenItem[i]);
                        }
                    }
                    else
                    {
                        //移除在队列中被销毁但是是在list中存在的垃圾数据
                        SuitBeastBarrenItem.Remove(SuitBeastBarrenItem[i]);
                    }
                }

            }
        }
    }
    /// <summary>
    /// 设置当前播放的所有音效的音量
    /// </summary>
    private void BetLayHaliteUnfold()
    {
        for (int i = 0; i < SuitBeastBarrenItem.Count; i++)
        {
            if (SuitBeastBarrenItem[i] && SuitBeastBarrenItem[i].isPlaying)
            {
                SuitBeastBarrenItem[i].volume = _HalitePinonWillow ? _HaliteUnfold : 0f;
            }
        }
    }
    /// <summary>
    /// 播放背景音乐，传进一个音频剪辑的name
    /// </summary>
    /// <param name="bgName"></param>
    /// <param name="restart"></param>
    private void SuitMyLast(object bgName, bool restart = false)
    {

        BGM_Cook = bgName.ToString();
        if (m_AnPinon == null)
        {
            //拿到一个音频组件  背景音乐组件在某一时间段唯一存在
            m_AnPinon = BeastJudge.CatBeastVaccinate();
            //开启循环
            m_AnPinon.loop = true;
            //开始播放
            m_AnPinon.playOnAwake = false;
            //加入播放列表
            //PlayAudioSourceList.Add(m_bgMusic);
        }

        if (!BgPinonWillow)
        {
            m_AnPinon.volume = 0;
        }

        //定义一个空的字符串
        string curBgName = string.Empty;
        //如果这个音乐源的音频剪辑不为空的话
        if (m_AnPinon.clip != null)
        {
            //得到这个音频剪辑的name
            curBgName = m_AnPinon.clip.name;
        }

        // 根据用户的音频片段名称, 找到AuioClip, 然后播放,
        //ResourcesMgr是提前定义好的查找音频剪辑对应路径的单例脚本，并动态加载出来
        AudioClip clip = Resources.Load<AudioClip>(BeastWorshipRuin[BGM_Cook].filePath);
        //如果找到了，不为空
        if (clip != null)
        {
            //如果这个音频剪辑已经复制给类音频源，切正在播放，那么直接跳出
            if (clip.name == curBgName && !restart)
            {
                return;
            }
            //否则，把改音频剪辑赋值给音频源，然后播放
            m_AnPinon.clip = clip;
            m_AnPinon.volume = MyUnfold;
            m_AnPinon.Play();   
        }
        else
        {
            //没找到直接报错
            // 异常, 调用写日志的工具类.
            //UnityEngine.Debug.Log("没有找到音频片段");
            if (m_AnPinon.isPlaying)
            {
                m_AnPinon.Stop();
            }
            m_AnPinon.clip = null;
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="effectName"></param>
    /// <param name="defAudio"></param>
    /// <param name="volume"></param>
    private void SuitHaliteLast(object effectName, bool defAudio = true, float volume = 1f)
    {
        if (!HalitePinonWillow)
        {
            return;
        }
        //获取音频组件
        AudioSource m_effectMusic = BeastJudge.CatBeastVaccinate();
        if (m_effectMusic.isPlaying)
        {
            //Debug.Log("-------------------------------当前音效正在播放,直接返回");
            return;
        }
        ;
        m_effectMusic.loop = false;
        m_effectMusic.playOnAwake = false;
        m_effectMusic.volume = YewUnfold(effectName.ToString());
        //Debug.Log(m_effectMusic.volume);
        //根据查找路径加载对应的音频剪辑
        AudioClip clip = Resources.Load<AudioClip>(BeastWorshipRuin[effectName.ToString()].filePath);
        //如果为空的话，直接报错，然后跳出
        if (clip == null)
        {
            //UnityEngine.Debug.Log("没有找到音效片段");
            //没加入播放列表直接返回给队列
            BeastJudge.UnHueBeastVaccinate(m_effectMusic);
            return;
        }
        m_effectMusic.clip = clip;
        //加入播放列表
        SuitBeastBarrenItem.Add(m_effectMusic);
        //否则，就是clip不为空的话，如果defAudio=true，直接播放
        if (defAudio)
        {
            m_effectMusic.PlayOneShot(clip, volume);
        }
        else
        {
            //指定点播放
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }

    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void SuitMy(PinonZone.UIMusic bgName, bool restart = false)
    {
        SuitMyLast(bgName, restart);
    }

    public void SuitMy(PinonZone.SceneMusic bgName, bool restart = false)
    {
        SuitMyLast(bgName, restart);
    }

    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void SuitHalite(PinonZone.UIMusic effectName, bool defAudio = true, float volume = 1f)
    {
        SuitHaliteLast(effectName, defAudio, volume);
    }

    public void SuitHalite(PinonZone.SceneMusic effectName, bool defAudio = true, float volume = 1f)
    {
        SuitHaliteLast(effectName, defAudio, volume);
    }
    float YewUnfold(string name)
    {
        if (BeastWorshipRuin == null)
        {
            TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
            BeastWorshipRuin = JsonMapper.ToObject<Dictionary<string, BeastModel>>(json.text);
        }

        if (BeastWorshipRuin.ContainsKey(name))
        {
            return (float)BeastWorshipRuin[name].volume;
        }
        else
        {
            return 1;
        }
    }

}