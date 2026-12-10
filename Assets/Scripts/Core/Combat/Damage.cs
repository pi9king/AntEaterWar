using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 피해 계산. 공격력 × 별 배율 × 계열 보정 × 상성 배율 × (1 − 깎인 방어력) × (1 + 받는 피해 증가)다 (기획서 5절 '전투 수치', D-44, D-94, D-114, D-116, D-123)
    public static class Damage
    {
        /// [2026-12-10 생성] 한 번의 타격이 개미에게 주는 피해. stars는 개미핥기의 별 등급(별 등급이 없는 족보는 0), armorCut은 방어력을 깎는 비율, vulnerability는 받는 피해가 느는 비율이다
        public static double Of(CombatConfig config, double attack, int stars, Affinity affinity, AntSize size, double armorCut, double vulnerability)
        {
            if (stars < 0 || stars > StarRules.MaxStars)
            {
                throw new ArgumentOutOfRangeException(nameof(stars), stars, $"별 등급은 0~{StarRules.MaxStars}이다");
            }

            if (!Enum.IsDefined(typeof(Affinity), affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(affinity), affinity, "정의되지 않은 계열이다");
            }

            var star = stars == 0 ? 1 : config.StarMultipliers[stars - 1];
            var armor = config.AntOf(size).Armor * (1 - armorCut);
            return attack * star * config.AffinityPower[(int)affinity] * MatchupOf(config, affinity, size) * (1 - armor) * (1 + vulnerability);
        }

        /// [2026-12-10 생성] 상성 배율. 핥기는 소형에 강하고 대형에 약하며, 할퀴기는 대형에 강하고 소형에 약하고, 박치기는 고르다 (D-44)
        private static double MatchupOf(CombatConfig config, Affinity affinity, AntSize size)
        {
            switch (affinity)
            {
                case Affinity.Lick:
                    return size == AntSize.Small ? config.StrongMultiplier : size == AntSize.Large ? config.WeakMultiplier : 1;
                case Affinity.Scratch:
                    return size == AntSize.Large ? config.StrongMultiplier : size == AntSize.Small ? config.WeakMultiplier : 1;
                default:
                    return 1;
            }
        }
    }
}
