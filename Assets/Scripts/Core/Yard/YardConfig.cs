using System;

namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 길 시안 하나의 설정. 길의 꼭짓점과 모서리 반지름, 길의 너비, 자리의 지름, 길가의 자리다. 값은 길 시안 에셋이 채운다 (기획서 D-150, D-151, 작업계획 2단계 '길 시안', 개발규칙 6절)
    [Serializable]
    public sealed class YardConfig
    {
        private const double Tolerance = 1e-9;

        /// [2026-12-10 생성] 시안의 ID. 한번 쓴 ID는 바꾸거나 재사용하지 않는다
        public string Id;

        /// [2026-12-10 생성] 길의 꼭짓점. 개미굴에서 현관문 쪽으로 차례로 적는다
        public BoardPoint[] Corners;

        /// [2026-12-10 생성] 모서리를 둥글리는 반지름
        public double CornerRadius;

        /// [2026-12-10 생성] 길의 너비
        public double PathWidth;

        /// [2026-12-10 생성] 자리의 지름
        public double SpotDiameter;

        /// [2026-12-10 생성] 길가의 자리. 순서가 자리 번호다
        public YardSpot[] Spots;

        /// [2026-12-10 생성] 빈 ID, 잘못된 길, 0 이하이거나 유한하지 않은 너비와 지름, 빠진 자리 목록, 유한하지 않은 자리, 길이나 다른 자리와 겹치는 자리를 ArgumentException으로 거절한다
        public void Validate()
        {
            if (string.IsNullOrEmpty(Id))
            {
                throw new ArgumentException("길 시안의 ID가 비었다", nameof(Id));
            }

            var path = new YardPath(Corners, CornerRadius);
            RequirePositive(PathWidth, nameof(PathWidth));
            RequirePositive(SpotDiameter, nameof(SpotDiameter));
            if (Spots == null)
            {
                throw new ArgumentException("자리 목록이 없다", nameof(Spots));
            }

            var clearance = PathWidth / 2 + SpotDiameter / 2;
            for (var i = 0; i < Spots.Length; i++)
            {
                var position = Spots[i].Position;
                if (!position.IsFinite)
                {
                    throw new ArgumentException($"{i}번 자리가 유한한 수가 아니다 ({position})", nameof(Spots));
                }

                var fromPath = path.DistanceTo(position);
                if (fromPath < clearance - Tolerance)
                {
                    throw new ArgumentException($"{i}번 자리 {position}가 길과 겹친다 (길까지 {fromPath}, 떨어져야 하는 거리 {clearance})", nameof(Spots));
                }

                for (var j = 0; j < i; j++)
                {
                    var between = position.DistanceTo(Spots[j].Position);
                    if (between < SpotDiameter - Tolerance)
                    {
                        throw new ArgumentException($"{j}번과 {i}번 자리가 겹친다 (가운데끼리 {between}, 지름 {SpotDiameter})", nameof(Spots));
                    }
                }
            }
        }

        /// [2026-12-10 생성] 0보다 큰 유한한 수인지 본다
        private static void RequirePositive(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new ArgumentException($"{name}은 0보다 큰 수여야 한다 (값 {value})", name);
            }
        }
    }
}
