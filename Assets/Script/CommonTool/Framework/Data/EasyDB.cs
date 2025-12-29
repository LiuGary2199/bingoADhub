//
// Auto Generated Code By excel2json
// https://neil3d.gitee.io/coding/excel2json.html
// 1. 每个 Sheet 形成一个 Struct 定义, Sheet 的名称作为 Struct 的名称
// 2. 表格约定：第一行是变量名称，第二行是变量类型

// Generate From GameSetting.xlsx

using System;
using System.Collections.Generic;

namespace zeta_framework
{

public class GameSettingDB
{
	public string id; // 配置名称
	public string value; // 配置的值
	public string Alloy_Sect; // 属性类型
	public string Subsist; // 注释
}

public class ItemDB
{
	public string id; // 资源ID(名称)
	public string Alloy_Sect; // 属性类型
	public string Subsist; // 注释
	public string Text; // 图标
	public int ShynessToxic; // 默认值
	public int GarToxic; // 最小值
	public int AgeToxic; // 最大值
	public int type; // 资源类型(1、消耗类、2、经验类)
}

public class ItemGroupDB
{
	public string id; // 资源组ID
	public string Vest_Up; // 资源ID
	public int Vest_Bat; // 资源数量
}

public class ShopDB
{
	public string id; // 商店ID
	public string Antiquity_Up; // 对应ItemGroup表中的id
	public string gp_And; // GooglePlay的pid
	public string Ute_And; // AppStore的pid
	public string What_Text; // 商品图标
	public string Dutch; // 商品名称
	public int Bandanna_Sect; // 购买类型：1:现金；2:金币;3:钻石
	public double Smell; // 价格
	public bool My_Pram; // 是否在商店中展示
	public int num; // 数量（每日限购）
}

public class ExpBoxDB
{
	public string Owe_Up; // 宝箱类型/活动id
	public int Milky; // 经验宝箱等级
	public string Pul_Net; // 升级所需资源
	public int Pul_Alloy; // 升级所需资源值
	public string Antiquity_Up; // 奖励(对应ItemGroup表的id)
	public string Vest_Up; // 奖励(对应Item表的id)
	public int Vest_Alloy; // 奖励值
}

public class SkinDB
{
	public string Vest_Up; // 皮肤对应的itemID
	public string Odor_Sect; // 皮肤分类
	public int Maiden_Sect; // 解锁类型，1:经验自动解锁;2:金币购买;3:现金购买;4:自定义解锁
	public string Maiden_Alloy; // 解锁条件值
}

public class ActivityDB
{
	public string id; // 活动名称
	public string Alloy_Sect; // 属性类型
	public string Subsist; // 注释
	public int Maiden_Milky; // 解锁关卡
	public int Index_Earn; // 第一次活动开始时间的时间戳
	public int Infusion; // 活动的持续时间（秒）
	public int Potent; // 每期活动开始时间的间隔（秒）
	public int Eocene; // 活动的期数（-1:无限期）
	public int Index_Sect; // 开始方式
	public string Invite; // 活动图标
	public string Ingot; // 活动prefab
	public bool Heat_Cumbersome; // 活动结束自动结算
	public bool Besiege; // 两期活动是否可重叠
	public string Heat_Rend_Earn; // 自动打开弹窗时机
	public int Heat_Rend_Ruminant; // 弹出打开优先级
}

public class ActivityDailyGiftDB
{
	public int Arm; // 第几天
	public string Antiquity_Up; // 奖励资源组id
	public string Vest_Up; // 奖励资源id
	public int Vest_Bat; // 奖励数量
}

public class ActivityEndlessTreasureDB
{
	public string id; // ID
	public string Antiquity_Up; // 奖励资源组id
	public string Vest_Up; // 奖励资源id
	public int Vest_Bat; // 奖励数量
	public string What_Up; // 商店ID
	public string color; // UI背景色
}

public class RankDB
{
	public string Husk_Up; // 榜单ID
	public string Negative_Up; // 活动ID
	public string Vest_Up; // 榜单资源ID
	public int Vest_Bat_Sect; // 资源累计类型
	public bool Plumb_Vest; // 清榜后是否清空资源
	public int Age_Harness; // 榜单显示前n名
}

public class RankRewardDB
{
	public string Husk_Up; // 榜单ID
	public int Gar_Husk; // 最小排名
	public int Age_Husk; // 最大排名
	public string Antiquity_Up; // 奖励id
	public int Vest_Bat; // 获得奖励所需资源最小数量
}


/// <summary>
/// 1. 资源类为名为'Push'的Sheet中的配置
/// 2. 表格约定：id为属性名称，value_type为属性类型，comment为注释
/// Generate From GameSetting.xlsx -> Sheet[Push]
/// </summary>
public class ResourceDB
{
	public Push Snow{ get; set; } // 金币
	public Push Cascade{ get; set; } // 钻石
	public Push Costly{ get; set; } // 体力
	public Push Example_Costly{ get; set; } // 无限体力
	public Push Pul{ get; set; } // 经验
	public Push Implausible_Vast{ get; set; } // 连胜
	public Push remove_It{ get; set; } // 免广告
	public Push Odor_gb_1{ get; set; } // 皮肤1
	public Push Insulate{ get; set; } // 金箔
	public Push Slop{ get; set; } // 星星
}

/// <summary>
/// 1. 资源类为名为'GameSetting'的Sheet中的配置
/// 2. 表格约定：id为属性名称，value_type为属性类型，comment为注释
/// Generate From GameSetting.xlsx -> Sheet[GameSetting]
/// </summary>
public class SettingDB
{
	public int Costly_Apparent_Computer{ get; set; } // 体力恢复时间间隔
	public int Costly_Drum{ get; set; } // 每关体力消耗
	public int Once_By_Songbird_Inflexibly{ get; set; } // 全部关卡都通过后奖励策略-宝箱（0、不给奖励；1：按最后一关奖励；2：从第一级循环）
	public string WriterQuiverFin{ get; set; } // 内购 - google公钥
	public string PanicWithTomb{ get; set; } // 内购 - Apple证书
}

/// <summary>
/// 1. 资源类为名为'Omission'的Sheet中的配置
/// 2. 表格约定：id为属性名称，value_type为属性类型，comment为注释
/// Generate From GameSetting.xlsx -> Sheet[Omission]
/// </summary>
public class ActivityCtrlDB
{
	public OmissionLeakyKillMeat LeakyKill{ get; set; } // 签到奖励
	public OmissionTethysToMeat TethysTo{ get; set; } // 去广告
	public Omission LackArc{ get; set; } // 金箔宝箱
	public OmissionPredictDiffusesMeat PredictDiffuses{ get; set; } // 无尽宝藏
	public Omission MoteHalt{ get; set; } // 星星排行榜
}

}
// End of Auto Generated Code
