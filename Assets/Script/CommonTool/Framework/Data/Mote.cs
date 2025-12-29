using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    /// <summary>
    /// 单个排行榜
    /// </summary>
    public class Mote : RankDB
    {
        public List<RankRewardDB> Confine;     // 配置的排名奖励
        private List<int> ImposeShallow;
        public Omission Negative{ get; private set; }

        public RankUser OxMote;

        public class RankData
        {
            public int VestBut;        // 当前资源累计数据
            public int CascadeCoarseAdept;  // 参加的活动次数
            public long OnceBubbleRook= -1;    // 上次计算排名的时间
            public List<RankUser> Harem;  // 排行榜用户
            public int OxSibling;   // 我的排名
            public bool Shrine; // 排名已锁定
        }

        public RankData Weld{ get; private set; }

        public int PushBut        {
            get
            {
                if (Vest_Bat_Sect == 1)
                {
                    return Weld.VestBut;
                }
                else
                {
                    return FireballMeat.Instance.CatPushAxTo(Vest_Up).CascadeToxic;
                }
            }
        }

        public ActivityState Crash        {
            get
            {
                return Negative == null ? ActivityState.None : Negative.Crash;
            }
        }


        /// <summary>
        /// 读取存档，初始化data
        /// </summary>
        /// <param name="_data"></param>
        public void BetEarn(JsonData _data)
        {
            if (_data != null)
            {
                Weld = JsonMapper.ToObject<RankData>(_data.ToJson());
            }
            else
            {
                Weld = new();
            }

            if (!string.IsNullOrEmpty(Negative_Up))
            {
                Negative = OmissionMeat.Instance.CatOmissionAxTo<Omission>(Negative_Up);
                // 如果参加活动次数和活动开始次数不同，需要判断是否需要清档
                if (Weld.CascadeCoarseAdept < Negative.CoarseAdept)
                {
                    GraceEarn();
                }
            }

            if (Vest_Bat_Sect == 1)
            {
                // 如果是活动开始后累计资源数量，需监听资源变更
                CleanerHeydayLogic.CatPlethora().Farmland(CWealth.So_PushCandid_ + Vest_Up, (md) =>
                {
                    Weld.VestBut = Mathf.Max(Weld.VestBut + md.AlloyInt, 0);
                });
            }

            ImitationMote();
        }

        public void BetRelieve(List<RankRewardDB> rewards)
        {
            this.Confine = rewards;
            ImposeShallow = new();
            if (rewards != null)
            {
                for (int i = 0; i < rewards.Count; i++)
                {
                    RankRewardDB reward = rewards[i];
                    for (int j = reward.Gar_Husk; j < reward.Age_Husk + 1; j++)
                    {
                        ImposeShallow.Add(i);
                    }
                }
            }
        }


        /// <summary>
        /// 计算用户排名
        /// </summary>
        public void ImitationMote()
        {
            if (Negative.Crash == ActivityState.NotUnlock || Negative.Crash == ActivityState.NotOpen)
            {
                return;
            }

            if (Weld.OnceBubbleRook == -1 || Weld.Harem == null)
            {
                Weld.OnceBubbleRook = Negative.BeardRook;
                // 用户列表
                Weld.Harem = new();
                WhenceAnew.WarfareRider(MoteMeat.Instance.userComic);
                for (int i = 0; i < Age_Harness; i++)
                {
                    Weld.Harem.Add(new RankUser(i, null, MoteMeat.Instance.userComic[i], 0, -1));
                }
            }

            if (Weld.Shrine)
            {
                // 如果活动已结束，排名已锁定，排行榜不再变化
                OxMote = new(Weld.OxSibling, null, "You", PushBut, -1);
                OxMote.ImposeBoule = OxMote.Harness < ImposeShallow.Count ? ImposeShallow[OxMote.Harness] : -1;

                EarnMedical.Instance.PortEarn();
                return;
            }

            // 计算其他用户的item_num
            long now = ChipAnew.Vibrant();
            int startSeconds = (int)(Mathf.Min(now, Negative.CapRook) - Negative.BeardRook);    // 活动开始时长
            int SolidHandful= Negative.Infusion;  // 活动总时长
            int deltaSeconds = (int)(ChipAnew.Vibrant() - Weld.OnceBubbleRook);
            int deltaItemNum = deltaSeconds * Confine[0].Vest_Bat / SolidHandful;
            foreach (RankUser user in Weld.Harem)
            {
                user.VestBut += Random.Range(0, deltaItemNum);
            }
            // 排序
            Weld.Harem.Sort((a, b) => b.VestBut.CompareTo(a.VestBut));
            Weld.OnceBubbleRook = ChipAnew.Vibrant();

            // 计算“我的”排名
            int OxSibling= int.MaxValue;
            // 先计算“我的”itemNum在用户表中的排名
            for (int i = 0; i < Weld.Harem.Count; i++)
            {
                if (Weld.VestBut >= Weld.Harem[i].VestBut)
                {
                    OxSibling = i;
                    break;
                }
            }

            // 根据奖励配置中每个档位的最大、最小资源数，计算“我的”资源数是否在奖励配置范围内
            if (Weld.VestBut > 0)
            {
                foreach (int rewardIndex in ImposeShallow)
                {
                    RankRewardDB reward = Confine[rewardIndex];
                    int minItemNum = startSeconds * reward.Vest_Bat / SolidHandful;
                    if (PushBut >= minItemNum && OxSibling == int.MaxValue)
                    {
                        OxSibling = Mathf.Clamp(OxSibling, Confine[rewardIndex].Gar_Husk - 1, Confine[rewardIndex].Age_Husk - 1);
                        break;
                    }
                }
            }

            // 根据“我的”排名和item_num，调整其他用户item_num
            if (OxSibling != int.MaxValue)
            {
                int lastItemNum = PushBut;
                for (int i = OxSibling - 1; i >= 0; i--)
                {
                    if (Weld.Harem[i].VestBut <= lastItemNum)
                    {
                        lastItemNum = Random.Range(lastItemNum + 1, (int)(lastItemNum * 1.2f));
                        Weld.Harem[i].VestBut = lastItemNum;
                    }
                }
                lastItemNum = PushBut;
                for (int i = OxSibling; i < Weld.Harem.Count; i++)
                {
                    if (Weld.Harem[i].VestBut > lastItemNum)
                    {
                        lastItemNum = Mathf.Max(0, Random.Range((int)(lastItemNum * 0.9), lastItemNum));
                        Weld.Harem[i].VestBut = lastItemNum;
                    }
                }
                Weld.Harem.Sort((a, b) => b.VestBut.CompareTo(a.VestBut));
            }
            for (int i = 0; i < Weld.Harem.Count; i++)
            {
                if (OxSibling == int.MaxValue && i < Weld.Harem.Count - 1 && PushBut >= Weld.Harem[i + 1].VestBut)
                {
                    OxSibling = i + 1;
                }
                Weld.Harem[i].Harness = Weld.Harem[i].VestBut > PushBut ? i : i + 1;
                Weld.Harem[i].ImposeBoule = Weld.Harem[i].Harness < ImposeShallow.Count ? ImposeShallow[i] : -1;
            }
            Weld.OxSibling = OxSibling;
            OxMote = new(OxSibling, null, "You", PushBut, -1);
            OxMote.ImposeBoule = OxMote.Harness < ImposeShallow.Count ? ImposeShallow[OxMote.Harness] : -1;

            if (Negative.Crash == ActivityState.NeedSettlement || Negative.Crash == ActivityState.Finished)
            {
                Weld.Shrine = true;
            }
            EarnMedical.Instance.PortEarn();
        }


        /// <summary>
        /// 获取某个排名名次的奖励
        /// </summary>
        /// <param name="ranking"></param>
        /// <returns></returns>
        public List<PushKrill> CatTycoonAxSibling(int ranking)
        {
            return ImposeShallow.Count > ranking ? FireballMeat.Instance.CatPushKrillAxTo(Confine[ImposeShallow[ranking]].Antiquity_Up) : null;
        }


        /// <summary>
        /// 结算
        /// </summary>
        /// <returns></returns>
        public List<PushKrill> Perpetuate()
        {
            if (Negative != null)
            {
                Negative.Perpetuate();
            }
            List<PushKrill> Confine= CatTycoonAxSibling(OxMote.Harness);
            FireballMeat.Instance.MudPushKrill(Confine);

            GraceEarn();

            return Confine;
        }

        /// <summary>
        /// 活动结束后，清档
        /// </summary>
        private void GraceEarn()
        {
            Weld.VestBut = 0;
            Weld.CascadeCoarseAdept = Negative.CoarseAdept;
            Weld.OnceBubbleRook = -1;
            Weld.Harem = null;
            Weld.OxSibling = int.MaxValue;
            Weld.Shrine = false;
            if (Plumb_Vest)
            {
                FireballMeat.Instance.BetPushToxic(Vest_Up, 0);
            }
            EarnMedical.Instance.PortEarn();
        }
    }

    public class RankUser
    {
        public int Harness; // 排名，从0开始
        public string Secret;   // 头像
        public string CentCook; // 用户名
        public int VestBut;     // 用户资源数量
        public int ImposeBoule; // 奖励索引，-1表示没有奖励
        public List<PushKrill> Confine; // 奖励

        public RankUser()
        {
        }

        public RankUser(int ranking, string avatar, string userName, int itemNum, int rewardIndex = -1)
        {
            this.Harness = ranking;
            this.Secret = avatar;
            this.CentCook = userName;
            this.VestBut = itemNum;
            this.ImposeBoule = rewardIndex;
        }
    }

}

