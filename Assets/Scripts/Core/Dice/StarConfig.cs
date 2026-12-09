using System;

namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 별 등급의 구간. 족보마다 별 2개와 별 3개가 시작하는 눈의 합이다. 구간이 없는 족보는 별이 없다 (기획서 D-48, D-57, D-141)
    [Serializable]
    public sealed class StarConfig
    {
        /// [2026-12-09 생성] 별 등급이 있는 족보의 구간. 값은 에셋이 채운다 (개발규칙 6절)
        public StarBand[] Bands;

        /// [2026-12-09 생성] 구간의 순서, 값의 범위, 겹친 족보를 ArgumentException으로 거절한다. 눈의 합으로 나올 수 있는 범위(5~30)에서 세 등급이 모두 나올 수 있어야 한다
        public void Validate()
        {
            if (Bands == null)
            {
                throw new ArgumentException("별 등급의 구간 목록이 없다", nameof(Bands));
            }

            for (var i = 0; i < Bands.Length; i++)
            {
                var band = Bands[i];
                if (band == null)
                {
                    throw new ArgumentException($"{i}번 구간이 비었다", nameof(Bands));
                }

                if (!Enum.IsDefined(typeof(Hand), band.Hand))
                {
                    throw new ArgumentException($"{i}번 구간의 족보가 정의되지 않았다 (값 {(int)band.Hand})", nameof(Bands));
                }

                if (band.TwoStarsFrom <= StarRules.MinPipSum || band.ThreeStarsFrom > StarRules.MaxPipSum)
                {
                    throw new ArgumentException($"{band.Hand} 구간이 눈의 합의 범위({StarRules.MinPipSum}~{StarRules.MaxPipSum})에서 세 등급을 다 낼 수 없다 (별 2개 {band.TwoStarsFrom}, 별 3개 {band.ThreeStarsFrom})", nameof(Bands));
                }

                if (band.TwoStarsFrom >= band.ThreeStarsFrom)
                {
                    throw new ArgumentException($"{band.Hand} 구간의 별 2개가 시작하는 합({band.TwoStarsFrom})이 별 3개가 시작하는 합({band.ThreeStarsFrom})보다 작아야 한다", nameof(Bands));
                }

                for (var j = 0; j < i; j++)
                {
                    if (Bands[j].Hand == band.Hand)
                    {
                        throw new ArgumentException($"{band.Hand} 구간이 {j}번과 {i}번에 겹쳤다", nameof(Bands));
                    }
                }
            }
        }
    }
}
