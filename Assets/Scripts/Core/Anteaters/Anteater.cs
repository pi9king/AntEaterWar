using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Anteaters
{
    /// [2026-12-10 생성] 개미핥기 한 마리. 개미핥기 ID, 계열, 별 수다. ID가 비어 있으면 빈 것이다(자리에 놓인 것이 없음) (기획서 D-31, D-48, D-105)
    [Serializable]
    public struct Anteater
    {
        /// [2026-12-10 생성] 개미핥기 ID. 비어 있으면 빈 것이다
        public string Id;

        /// [2026-12-10 생성] 계열
        public Affinity Affinity;

        /// [2026-12-10 생성] 별 수(0은 별 등급이 없는 족보)
        public int Stars;

        /// [2026-12-10 생성] 값을 모두 받고 검사한다
        public Anteater(string id, Affinity affinity, int stars)
        {
            Id = id;
            Affinity = affinity;
            Stars = stars;
            Validate();
        }

        /// [2026-12-10 생성] 빈 것인지(ID가 비어 있음)
        public bool IsEmpty => string.IsNullOrEmpty(Id);

        /// [2026-12-10 생성] 모르는 ID, 정의되지 않은 계열, 0~3 밖의 별을 거절한다
        public void Validate()
        {
            BasicAnteaters.HandOf(Id);
            if (!Enum.IsDefined(typeof(Affinity), Affinity))
            {
                throw new ArgumentOutOfRangeException(nameof(Affinity), Affinity, "정의되지 않은 계열이다");
            }

            if (Stars < StarRules.NoStars || Stars > StarRules.MaxStars)
            {
                throw new ArgumentOutOfRangeException(nameof(Stars), Stars, $"별은 {StarRules.NoStars}~{StarRules.MaxStars}이어야 한다");
            }
        }
    }
}
