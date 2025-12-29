using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 导航插件
/// </summary>

[Serializable]
public class TabItem
{
    public string SodCook;
    [SerializeField]
    private GameObject Ingot= null;
    public GameObject Blink{ get { return Ingot; } }

    [SerializeField]
    private Button tabSenior= null;
    public Button SodSenior{ get { return tabSenior; } }

    public Sprite ExciteDeaf;
    public Sprite DominateDeaf;
}

public class SodOvershadow : MonoBehaviour
{
    [SerializeField]
[UnityEngine.Serialization.FormerlySerializedAs("items")]    public List<TabItem> Ethic= null;
[UnityEngine.Serialization.FormerlySerializedAs("Content")]
    public GameObject Compass;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveAnimationObj")]    public GameObject ExciteCopyrightEon;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveBG")]    public Sprite ExciteBG;
[UnityEngine.Serialization.FormerlySerializedAs("InactiveBG")]    public Sprite DominateBG;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveColor")]    public Color ExcitePinch;
[UnityEngine.Serialization.FormerlySerializedAs("InactiveColor")]    public Color DominatePinch;
    [Header("初始选中Tab名称")]
[UnityEngine.Serialization.FormerlySerializedAs("ActiveTab")]    public GameObject ExciteSod;

    private string BotanySodCook;

    private Dictionary<string, GameObject> MixBasalt;

    private Action<string, GameObject> RendTenement;    // 打开tab回调

    // Start is called before the first frame update
    void Start()
    {
        MixBasalt = new Dictionary<string, GameObject>();

        // Tab按钮绑定点击事件
        foreach (TabItem tabItem in Ethic)
        {
            tabItem.SodSenior.onClick.AddListener(() =>
            {
                MoatSod(tabItem.SodCook);
            });
        }

        if (ExciteSod != null)
        {
            foreach(TabItem tab in Ethic)
            {
                if (tab.SodSenior.gameObject == ExciteSod)
                {
                    BotanySodCook = tab.SodCook;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(BotanySodCook))
            {
                MoatSod(BotanySodCook);
            }
        }
    }

    /// <summary>
    /// 打开tab页面
    /// </summary>
    /// <param name="_tabName"></param>
    public GameObject MoatSod(string _tabName)
    {
        if (!string.IsNullOrEmpty(BotanySodCook) && MixBasalt.ContainsKey(BotanySodCook))
        {
            if (MixBasalt[BotanySodCook].GetComponent<LastUITroop>() != null)
            {
                MixBasalt[BotanySodCook].GetComponent<LastUITroop>().Hidding();
            }
            else
            {
                MixBasalt[BotanySodCook].SetActive(false);
            }
        }

        GameObject activeTabItem = null;
        foreach (TabItem tabItem in Ethic)
        {
            tabItem.SodSenior.GetComponent<SodPushOvershadow>().BetExciteUI(tabItem.SodCook.Equals(_tabName), this, tabItem);
            if (tabItem.SodCook.Equals(_tabName))
            {
                activeTabItem = tabItem.SodSenior.gameObject;
                if (!MixBasalt.ContainsKey(_tabName) && tabItem.Blink != null)
                {
                    GameObject tabItemPanel = Compass.transform.Find(tabItem.Blink.name) == null ? Instantiate(tabItem.Blink, Compass.transform) : tabItem.Blink;
                    MixBasalt.Add(_tabName, tabItemPanel);
                }
            }
        }
        if (MixBasalt.ContainsKey(_tabName))
        {
            if (MixBasalt[_tabName].GetComponent<LastUITroop>() != null)
            {
                MixBasalt[_tabName].GetComponent<LastUITroop>().Display(null);
            }
            else
            {
                MixBasalt[_tabName]?.SetActive(true);
            }
        }

        BotanySodCook = _tabName;

        StartCoroutine(ExciteMyCopyright(activeTabItem));

        RendTenement?.Invoke(_tabName, MixBasalt.ContainsKey(_tabName) ? MixBasalt[_tabName] : null);

        return MixBasalt.ContainsKey(_tabName) ? MixBasalt[_tabName] : null;
    }

    // tab背景动画
    private IEnumerator ExciteMyCopyright(GameObject activeTabItem)
    {
        yield return new WaitForEndOfFrame();
        if (activeTabItem != null && ExciteCopyrightEon != null)
        {
            ExciteCopyrightEon.transform.SetParent(activeTabItem.transform);
            ExciteCopyrightEon.transform.SetSiblingIndex(0);
            ExciteCopyrightEon.GetComponent<RectTransform>().DOMoveX(activeTabItem.GetComponent<RectTransform>().position.x, 0.3f).SetEase(Ease.OutBack);
        }
    }

    /// <summary>
    /// 注册打开tab回调事件
    /// </summary>
    /// <param name="_callback"></param>
    public void FarmlandTenement(Action<string, GameObject> _callback)
    {
        RendTenement = _callback;
    }
}
