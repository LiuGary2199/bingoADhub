using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace zeta_framework
{
    public class Omission : ActivityDB
    {
        public virtual void BetWorship(JsonData setting) { }

        public class ActivityData
        {
            public ActivityState state;    // 当前活动状态
            public int FodderAdept;    // 已结算次数（比如签到，需要根据参加第几次计算应该给哪个奖励）
            public long startTime;      // 活动开始时间（如果是自动开启的活动，startTime和periodStartTime相同）
            public long endTime;        // 活动结束时间
            public long PotentBeardRook;    // 本期开始时间
            public long PotentCapRook;      // 本期结束时间
        }
        // 存档数据
        protected ActivityData Weld;

        public ActivityState Crash{ get { return Weld.state; }}
        public long BeardRook{ get { return Weld.startTime; } }
        public long CapRook{ get { return Weld.endTime; } }
        public int CoarseAdept{ get { return Weld.FodderAdept; } }


        /// <summary>
        /// 读取存档，初始化data
        /// </summary>
        /// <param name="_data"></param>
        public virtual void BetEarn(JsonData _data)
        {
            if (_data != null)
            {
                Weld = JsonMapper.ToObject<ActivityData>(_data.ToJson());
            }
            else
            {
                Weld = new();
            }
            ImitationCrash();

            // 监听关卡等级变更，修改活动解锁状态
            if (Crash == ActivityState.NotUnlock)
            {
                CleanerHeydayLogic.CatPlethora().Farmland(CWealth.So_PlazaFeePlazaCandid, (md) => { 
                    ImitationCrash();
                });
            }
        }

        public virtual object CatEarn()
        {
            return Weld;
        }

        /// <summary>
        /// 计算当前活动状态
        /// </summary>
        public void ImitationCrash()
        {
            // 未解锁
            if (Maiden_Milky > PlazaMeat.Instance.AgePlazaBoule)
            {
                CandidOmissionCrash(ActivityState.NotUnlock);
                EarnMedical.Instance.PortEarn();
                return;
            }
            else if (Crash == ActivityState.NotUnlock)
            {
                Weld.state = ActivityState.NotAttend;
            }
            long now = ChipAnew.Vibrant();
            // 活动未开启
            if (now < Index_Earn)
            {
                CandidOmissionCrash(ActivityState.NotOpen);
                EarnMedical.Instance.PortEarn();
                return;
            }
            // 判断活动是否已经终止（已经超过活动期数）
            if (Eocene != -1 && Weld.FodderAdept >= Eocene)
            {
                CandidOmissionCrash(ActivityState.Finished);
                EarnMedical.Instance.PortEarn();
                return;
            }
            // 根据存档状态，计算当前状态
            if (Potent == -1)
            {
                // 活动周期为-1， 表示是常驻活动，活动状态设置为进行中
                CandidOmissionCrash(ActivityState.Attending);
                EarnMedical.Instance.PortEarn();
                return;
            }
            long PotentBeardRook= now - (now - Index_Earn) % Potent;   // 本期开始时间
            // 存档状态为【未开启】
            if (Weld.state == ActivityState.None || Weld.state == ActivityState.NotOpen || Weld.state == ActivityState.NotAttend)
            {
                // 根据手动/自动开启类型，计算本期活动开启-结束时间
                BeardAgoPeriod(PotentBeardRook);
                return;
            }
            // 存档状态为【参加中】，计算活动是否已经结束
            if (Weld.state == ActivityState.Attending)
            {
                if (now >= Weld.endTime && Weld.endTime != -1)
                {
                    if (Heat_Cumbersome)
                    {
                        // 自动结算
                        Perpetuate();
                        if (Weld.startTime < PotentBeardRook)
                        {
                            // 如果活动开始时间小于本期开始时间，重新开始新一期
                            BeardAgoPeriod(PotentBeardRook);
                        }
                    }
                    else
                    {
                        // 手动结算
                        CandidOmissionCrash(ActivityState.NeedSettlement);
                    }
                    EarnMedical.Instance.PortEarn();
                }
                return;
            }
            // 存档状态为【已结束】，计算是否重新开始
            if (Weld.state == ActivityState.Finished && Weld.startTime < PotentBeardRook)
            {
                if (Weld.endTime > PotentBeardRook && !Besiege)
                {
                    // 如果当前活动已结束，并且两期活动不能重叠，则不重新开启新一期活动
                    return;
                }
                else
                {
                    BeardAgoPeriod(PotentBeardRook);
                    return;

                }
            }
        }

        private void CandidOmissionCrash(ActivityState newState)
        {
            Weld.state = newState;
            // 广播消息
            CleanerHeydayLogic.CatPlethora().Wave(CWealth.So_OmissionCrashCandid_ + id);
        }

        /// <summary>
        /// 开启新一期活动
        /// </summary>
        /// <param name="periodStartTime"></param>
        private void BeardAgoPeriod(long periodStartTime)
        {
            if (Index_Sect == 1)
            {
                // 自动开启
                Weld.startTime = periodStartTime;
                Weld.endTime = Infusion == -1 ? -1 : Weld.startTime + Infusion;
                if (Weld.endTime != -1 && ChipAnew.Vibrant() >= Weld.endTime)
                {
                    // 本期已经结束
                    CandidOmissionCrash(ActivityState.Finished);
                }
                else
                {
                    // 本期未结束
                    CandidOmissionCrash(ActivityState.Attending);
                }
            }
            else
            {
                // 手动开启
                CandidOmissionCrash(ActivityState.NotAttend);
            }
            EarnMedical.Instance.PortEarn();
        }

        /// <summary>
        /// 参加活动(手动开启)
        /// </summary>
        /// <returns></returns>
        public bool CoarseOmission()
        {
            if (Weld.state == ActivityState.NotAttend)
            {
                long now = ChipAnew.Vibrant();
                CandidOmissionCrash(ActivityState.Attending);
                Weld.startTime = now;
                Weld.endTime = Infusion == -1 ? -1 : Weld.startTime + Infusion;
                EarnMedical.Instance.PortEarn();
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 结算
        /// </summary>
        public virtual bool Perpetuate()
        {
            // 活动为未结算状态，或常驻活动，可以进行结算
            if (Weld.state == ActivityState.NeedSettlement || Weld.state == ActivityState.Attending)
            {
                Weld.endTime = ChipAnew.Vibrant();
                CandidOmissionCrash(ActivityState.Finished);
                Weld.FodderAdept++;

                // 如果此时下一期活动已经开始，判断是否开启下一期活动
                long now = ChipAnew.Vibrant();
                long PotentBeardRook= now - (now - Index_Earn) % Potent;   // 本期开始时间
                if (Weld.startTime < PotentBeardRook)
                {
                    if (Weld.endTime > PotentBeardRook || Besiege)
                    {
                        BeardAgoPeriod(PotentBeardRook);
                    }
                }

                EarnMedical.Instance.PortEarn();
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 是否需要显示（进行中、未结算、还未参加状态，需要进行显示）
        /// </summary>
        /// <returns></returns>
        public bool PearAvid()
        {
            return Crash == ActivityState.Attending || Crash == ActivityState.NeedSettlement || Crash == ActivityState.NotAttend;
        }
    }
}

