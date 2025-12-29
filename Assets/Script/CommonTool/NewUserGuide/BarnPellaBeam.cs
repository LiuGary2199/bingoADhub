using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// 矩形遮罩镂空
/// </summary>
public class BarnPellaBeam : MonoBehaviour
{
    public static BarnPellaBeam instance;
[UnityEngine.Serialization.FormerlySerializedAs("Hand")]    public GameObject Hint;

    /// <summary>
    /// 高亮显示目标
    /// </summary>
    private GameObject Strive;
[UnityEngine.Serialization.FormerlySerializedAs("Text")]
    public Text Rope;
    /// <summary>
    /// 区域范围缓存
    /// </summary>
    private Vector3[] Speaker= new Vector3[4];
    /// <summary>
    /// 镂空区域中心
    /// </summary>
    private Vector4 Cenote;
    /// <summary>
    /// 最终的偏移x
    /// </summary>
    private float StriveReportX= 0;
    /// <summary>
    /// 最终的偏移y
    /// </summary>
    private float StriveReportY= 0;
    /// <summary>
    /// 遮罩材质
    /// </summary>
    private Material Befriend;
    /// <summary>
    /// 当前的偏移x
    /// </summary>
    private float CascadeReportX= 0f;
    /// <summary>
    /// 当前的偏移y
    /// </summary>
    private float CascadeReportY= 0f;
    /// <summary>
    /// 高亮区域缩放的动画时间
    /// </summary>
    private float AuthorRook= 0.1f;
    /// <summary>
    /// 事件渗透组件
    /// </summary>
    private InsecureCouldAdversely CauseAdversely;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        
    }

    /// <summary>
    /// 显示引导遮罩
    /// </summary>
    /// <param name="_target">要引导到的目标对象</param>
    /// <param name="text">引导说明文案</param>

    public void AvidPella(GameObject _target, string text)
    {
        gameObject.SetActive(true);

        if (_target == null)
        {
            Hint.SetActive(false);
            if (Befriend == null)
            {
                Befriend = GetComponent<Image>().material;
            }
            Befriend.SetVector("_Center", new Vector4(0, 0, 0, 0));
            Befriend.SetFloat("_SliderX", 0);
            Befriend.SetFloat("_SliderY", 0);
            // 如果没有target，点击任意区域关闭引导
            GetComponent<Button>().onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        else
        {
            DOTween.Kill("NewUserHandAnimation");
            Flue(_target);
            GetComponent<Button>().onClick.RemoveAllListeners();
        }

        if (!string.IsNullOrEmpty(text))
        {
            Rope.text = text;
            Rope.transform.parent.gameObject.SetActive(true);
        }
        else
        {
            Rope.transform.parent.gameObject.SetActive(false);
        }
    }


    public void Flue(GameObject _target)
    {
        this.Strive = _target;
        
        CauseAdversely = GetComponent<InsecureCouldAdversely>();
        if (CauseAdversely != null)
        {
            CauseAdversely.BetDefeatHobby(_target.GetComponent<Image>());
        }

        Canvas canvas = UIMedical.CatPlethora().AlgaFossil.GetComponent<Canvas>();

        //获取高亮区域的四个顶点的世界坐标
        if (Strive.GetComponent<RectTransform>() != null)
        {
            Strive.GetComponent<RectTransform>().GetWorldCorners(Speaker);
        }
        else
        {
            Vector3 pos = Camera.main.WorldToScreenPoint(_target.transform.position);
            pos = UIMedical.CatPlethora()._DyeUILessen.GetComponent<Camera>().ScreenToWorldPoint(pos);
            float width = 1;
            float height = 1;
            Speaker[0] = new Vector3(pos.x - width, pos.y - height);
            Speaker[1] = new Vector3(pos.x - width, pos.y + height);
            Speaker[2] = new Vector3(pos.x + width, pos.y + height);
            Speaker[3] = new Vector3(pos.x + width, pos.y - height);
        }
        //计算高亮显示区域在画布中的范围
        StriveReportX = Vector2.Distance(SolarWeFossilMar(canvas, Speaker[0]), SolarWeFossilMar(canvas, Speaker[3])) / 2f;
        StriveReportY = Vector2.Distance(SolarWeFossilMar(canvas, Speaker[0]), SolarWeFossilMar(canvas, Speaker[1])) / 2f;
        //计算高亮显示区域的中心
        float x = Speaker[0].x + ((Speaker[3].x - Speaker[0].x) / 2);
        float y = Speaker[0].y + ((Speaker[1].y - Speaker[0].y) / 2);
        Vector3 centerWorld = new Vector3(x, y, 0);
        Vector2 Cenote= SolarWeFossilMar(canvas, centerWorld);
        //设置遮罩材质中的中心变量
        Vector4 centerMat = new Vector4(Cenote.x, Cenote.y, 0, 0);
        Befriend = GetComponent<Image>().material;
        Befriend.SetVector("_Center", centerMat);
        //计算当前高亮显示区域的半径
        RectTransform canRectTransform = canvas.transform as RectTransform;
        if (canRectTransform != null)
        {
            //获取画布区域的四个顶点
            canRectTransform.GetWorldCorners(Speaker);
            //计算偏移初始值
            for (int i = 0; i < Speaker.Length; i++)
            {
                if (i % 2 == 0)
                {
                    CascadeReportX = Mathf.Max(Vector3.Distance(SolarWeFossilMar(canvas, Speaker[i]), Cenote), CascadeReportX);
                }
                else
                {
                    CascadeReportY = Mathf.Max(Vector3.Distance(SolarWeFossilMar(canvas, Speaker[i]), Cenote), CascadeReportY);
                }
            }
        }
        //设置遮罩材质中当前偏移的变量
        Befriend.SetFloat("_SliderX", CascadeReportX);
        Befriend.SetFloat("_SliderY", CascadeReportY);
        Hint.transform.localScale = new Vector3(1, 1, 1);
        StartCoroutine(AvidHint(Cenote));
    }

    private IEnumerator AvidHint(Vector2 center)
    {
        Hint.SetActive(false);
        yield return new WaitForSeconds(AuthorRook);
        
        Hint.transform.localPosition = center;
        HintCopyright();
        
        Hint.SetActive(true);
    }
    /// <summary>
    /// 收缩速度
    /// </summary>
    private float AuthorUnprovenX= 0f;
    private float AuthorUnprovenY= 0f;
    private void Update()
    {
        if (Befriend == null) return;

        CascadeReportX = StriveReportX;
        Befriend.SetFloat("_SliderX", CascadeReportX);
        CascadeReportY = StriveReportY;
        Befriend.SetFloat("_SliderY", CascadeReportY);
        //从当前偏移量到目标偏移量差值显示收缩动画
        //float valueX = Mathf.SmoothDamp(currentOffsetX, targetOffsetX, ref shrinkVelocityX, shrinkTime);
        //float valueY = Mathf.SmoothDamp(currentOffsetY, targetOffsetY, ref shrinkVelocityY, shrinkTime);
        //if (!Mathf.Approximately(valueX, currentOffsetX))
        //{
        //    currentOffsetX = valueX;
        //    material.SetFloat("_SliderX", currentOffsetX);
        //}
        //if (!Mathf.Approximately(valueY, currentOffsetY))
        //{
        //    currentOffsetY = valueY;
        //    material.SetFloat("_SliderY", currentOffsetY);
        //}


    }

    /// <summary>
    /// 世界坐标转换为画布坐标
    /// </summary>
    /// <param name="canvas">画布</param>
    /// <param name="world">世界坐标</param>
    /// <returns></returns>
    private Vector2 SolarWeFossilMar(Canvas canvas, Vector3 world)
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, world, canvas.GetComponent<Camera>(), out position);
        return position;
    }

    public void HintCopyright() 
    {
        
        var s = DOTween.Sequence();
        s.Append(Hint.transform.DOLocalMoveY(Hint.transform.localPosition.y + 10f, 0.5f));
        s.Append(Hint.transform.DOLocalMoveY(Hint.transform.localPosition.y, 0.5f));
        s.Join(Hint.transform.DOScaleY(1.1f, 0.125f));
        s.Join(Hint.transform.DOScaleX(0.9f, 0.125f).OnComplete(()=> 
        {
            Hint.transform.DOScaleY(0.9f, 0.125f);
            Hint.transform.DOScaleX(1.1f, 0.125f).OnComplete(()=> 
            {
                Hint.transform.DOScale(1f, 0.125f);
            });
        }));
        s.SetLoops(-1);
        s.SetId("NewUserHandAnimation");
    }

    public void OnDisable()
    {
        DOTween.Kill("NewUserHandAnimation");
    }
}
