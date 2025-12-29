/***
 * 
 * AudioSource组件管理(音效，背景音乐除外)
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BeastBarrenJudge
{
    //音乐的管理者
    private GameObject BeastKea;
    //音乐组件管理队列
    private List<AudioSource> BeastVaccinateJudge;
    //音乐组件默认容器最大值  
    private int FeeRumen= 25;
    public BeastBarrenJudge(PinonKea audioMgr)
    {
        BeastKea = audioMgr.gameObject;
        FlueBeastBarrenJudge();
    }

    /// <summary>
    /// 初始化队列
    /// </summary>
    private void FlueBeastBarrenJudge()
    {
        BeastVaccinateJudge = new List<AudioSource>();
        for (int i = 0; i < FeeRumen; i++)
        {
            MudBeastBarrenWokRoarKea();
        }
    }
    /// <summary>
    /// 给音乐的管理者添加音频组件，同时组件加入队列
    /// </summary>
    private AudioSource MudBeastBarrenWokRoarKea()
    {
        AudioSource audio = BeastKea.AddComponent<AudioSource>();
        BeastVaccinateJudge.Add(audio);
        return audio;
    }
    /// <summary>
    /// 获取一个音频组件
    /// </summary>
    /// <param name="audioMgr"></param>
    /// <returns></returns>
    public AudioSource CatBeastVaccinate()
    {
        if (BeastVaccinateJudge.Count > 0)
        {
            AudioSource audio = BeastVaccinateJudge.Find(t => !t.isPlaying);
            if (audio)
            {
                BeastVaccinateJudge.Remove(audio);
                return audio;
            }
            //队列中没有了，需额外添加
            return MudBeastBarrenWokRoarKea();
            //直接返回队列中存在的组件
            //return AudioComponentQueue.Dequeue();
        }
        else
        {
            //队列中没有了，需额外添加
            return MudBeastBarrenWokRoarKea();
        }
    }
    /// <summary>
    /// 没有被使用的音频组件返回给队列
    /// </summary>
    /// <param name="audio"></param>
    public void UnHueBeastVaccinate(AudioSource audio)
    {
        if (BeastVaccinateJudge.Contains(audio)) return;
        if (BeastVaccinateJudge.Count >= FeeRumen)
        {
            GameObject.Destroy(audio);
            //Debug.Log("删除组件");
        }
        else
        {
            audio.clip = null;
            BeastVaccinateJudge.Add(audio);
        }

        //Debug.Log("队列长度是" + AudioComponentQueue.Count);
    }

}
