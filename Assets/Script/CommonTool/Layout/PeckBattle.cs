using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum TargetType
{
    Scene,
    UGUI
}
public enum LayoutType
{
    Sprite_First_Weight,
    Sprite_First_Height,
    Screen_First_Weight,
    Screen_First_Height,
    Bottom,
    Top,
    Left,
    Right
}
public enum RunTime
{
    Awake,
    Start,
    None
}
public class PeckBattle : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Target_Type")]    public TargetType Defeat_Zone;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Type")]    public LayoutType Battle_Zone;
[UnityEngine.Serialization.FormerlySerializedAs("Run_Time")]    public RunTime Run_Rook;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Number")]    public float Battle_Attach;
    private void Awake()
    {
        if (Run_Rook == RunTime.Awake)
        {
            EstateSymbol();
        }
    }
    private void Start()
    {
        if (Run_Rook == RunTime.Start)
        {
            EstateSymbol();
        }
    }

    public void EstateSymbol()
    {
        if (Battle_Zone == LayoutType.Sprite_First_Weight)
        {
            if (Defeat_Zone == TargetType.UGUI)
            {

                float scale = Screen.width / Battle_Attach;
                //GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.width / w * h);
                transform.localScale = new Vector3(scale, scale, scale);
            }
        }
        if (Battle_Zone == LayoutType.Screen_First_Weight)
        {
            if (Defeat_Zone == TargetType.Scene)
            {
                float scale = CatWearerEarn.CatPlethora().YewLessenJules() / Battle_Attach;
                transform.localScale = transform.localScale * scale;
            }
        }
        
        if (Battle_Zone == LayoutType.Bottom)
        {
            if (Defeat_Zone == TargetType.Scene)
            {
                float screen_bottom_y = CatWearerEarn.CatPlethora().YewLessenSafely() / -2;
                screen_bottom_y += (Battle_Attach + (CatWearerEarn.CatPlethora().YewSmoothSour(gameObject).y / 2f));
                transform.position = new Vector3(transform.position.x, screen_bottom_y, transform.position.y);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
