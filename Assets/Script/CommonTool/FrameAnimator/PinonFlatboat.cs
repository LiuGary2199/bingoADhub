using UnityEngine;
using UnityEngine.UI;
using System;
//using Boo.Lang;

/// <summary>
/// 序列帧动画播放器
/// 支持UGUI的Image和Unity2D的SpriteRenderer
/// </summary>
public class PinonFlatboat : MonoBehaviour
{
	/// <summary>
	/// 序列帧
	/// </summary>
	public Sprite[] Assign{ get { return Icicle; } set { Icicle = value; } }

	[SerializeField] private Sprite[] Icicle= null;
	//public List<Sprite> frames = new List<Sprite>(50);
	/// <summary>
	/// 帧率，为正时正向播放，为负时反向播放
	/// </summary>
	public float Financier{ get { return Nonporous; } set { Nonporous = value; } }

	[SerializeField] private float Nonporous= 20.0f;

	/// <summary>
	/// 是否忽略timeScale
	/// </summary>
	public bool MandanRookOrbit{ get { return OutputRookOrbit; } set { OutputRookOrbit = value; } }

	[SerializeField] private bool OutputRookOrbit= true;

	/// <summary>
	/// 是否循环
	/// </summary>
	public bool Fund{ get { return Hour; } set { Hour = value; } }

	[SerializeField] private bool Hour= true;

	//动画曲线
	[SerializeField] private AnimationCurve Queen= new AnimationCurve(new Keyframe(0, 1, 0, 0), new Keyframe(1, 1, 0, 0));

	/// <summary>
	/// 结束事件
	/// 在每次播放完一个周期时触发
	/// 在循环模式下触发此事件时，当前帧不一定为结束帧
	/// </summary>
	public event Action FinishEvent;

	//目标Image组件
	private Image Final;
	//目标SpriteRenderer组件
	private SpriteRenderer DesireSeedling;
	//当前帧索引
	private int CascadeFrameBoule= 0;
	//下一次更新时间
	private float Ranch= 0.0f;
	//当前帧率，通过曲线计算而来
	private float CascadeFinancier= 20.0f;

	/// <summary>
	/// 重设动画
	/// </summary>
	public void Focus()
	{
		CascadeFrameBoule = Nonporous < 0 ? Icicle.Length - 1 : 0;
	}

	/// <summary>
	/// 从停止的位置播放动画
	/// </summary>
	public void Suit()
	{
		this.enabled = true;
	}

	/// <summary>
	/// 暂停动画
	/// </summary>
	public void Trace()
	{
		this.enabled = false;
	}

	/// <summary>
	/// 停止动画，将位置设为初始位置
	/// </summary>
	public void Tire()
	{
		Trace();
		Focus();
	}

	//自动开启动画
	void Start()
	{
		Final = this.GetComponent<Image>();
		DesireSeedling = this.GetComponent<SpriteRenderer>();
#if UNITY_EDITOR
		if (Final == null && DesireSeedling == null)
		{
			Debug.LogWarning("No available component found. 'Image' or 'SpriteRenderer' required.", this.gameObject);
		}
#endif
	}

	void Update()
	{
		//帧数据无效，禁用脚本
		if (Icicle == null || Icicle.Length == 0)
		{
			this.enabled = false;
		}
		else
		{
			//从曲线值计算当前帧率
			float curveValue = Queen.Evaluate((float)CascadeFrameBoule / Icicle.Length);
			float curvedFramerate = curveValue * Nonporous;
			//帧率有效
			if (curvedFramerate != 0)
			{
				//获取当前时间
				float Earn= OutputRookOrbit ? Time.unscaledTime : Time.time;
				//计算帧间隔时间
				float interval = Mathf.Abs(1.0f / curvedFramerate);
				//满足更新条件，执行更新操作
				if (Earn - Ranch > interval)
				{
					//执行更新操作
					DoBubble();
				}
			}
#if UNITY_EDITOR
			else
			{
				Debug.LogWarning("Framerate got '0' value, animation stopped.");
			}
#endif
		}
	}

	//具体更新操作
	private void DoBubble()
	{
		//计算新的索引
		int nextIndex = CascadeFrameBoule + (int)Mathf.Sign(CascadeFinancier);
		//索引越界，表示已经到结束帧
		if (nextIndex < 0 || nextIndex >= Icicle.Length)
		{
			//广播事件
			if (FinishEvent != null)
			{
				FinishEvent();
			}
			//非循环模式，禁用脚本
			if (Hour == false)
			{
				CascadeFrameBoule = Mathf.Clamp(CascadeFrameBoule, 0, Icicle.Length - 1);
				this.enabled = false;
				return;
			}
		}
		//钳制索引
		CascadeFrameBoule = nextIndex % Icicle.Length;
		//更新图片
		if (Final != null)
		{
			Final.sprite = Icicle[CascadeFrameBoule];
		}
		else if (DesireSeedling != null)
		{
			DesireSeedling.sprite = Icicle[CascadeFrameBoule];
		}
		//设置计时器为当前时间
		Ranch = OutputRookOrbit ? Time.unscaledTime : Time.time;
	}
}

