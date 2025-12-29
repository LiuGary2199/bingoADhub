using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TransitionPanel : LastUITroop
{
    public  GameObject Mask;

    public static TransitionPanel instance;

    public void TransitionScene(System.Action finish=null) 
    {
        Mask.GetComponent<Image>().color = new Color(1, 1, 1, 0);
        Mask.GetComponent<Image>().DOFade(1, 0.5f).OnComplete(()=> 
        {
            finish();
            Mask.GetComponent<Image>().DOFade(0, 0.5f).SetDelay(0.4f).OnComplete(()=> 
            {
                RoostUICord(nameof(TransitionPanel));
            });
        });
    }
    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
