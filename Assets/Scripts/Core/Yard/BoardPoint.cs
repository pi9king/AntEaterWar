using System;

namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 판 좌표의 한 점. 기준 해상도(1920×1080)의 px이고 원점은 기준 화면의 왼쪽 위, y는 아래로 는다. 판 좌표 (960, 540)이 화면의 가운데다 (작업계획 2단계 '모델이 잡은 것'의 '판 좌표', 기획서 D-121)
    [Serializable]
    public struct BoardPoint
    {
        /// [2026-12-10 생성] 가로 자리
        public double X;

        /// [2026-12-10 생성] 세로 자리. 아래로 는다
        public double Y;

        /// [2026-12-10 생성] 두 값을 받는다
        public BoardPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// [2026-12-10 생성] 두 점 사이의 거리
        public double DistanceTo(BoardPoint other)
        {
            var dx = other.X - X;
            var dy = other.Y - Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// [2026-12-10 생성] 두 값이 모두 유한한 수인지
        public bool IsFinite => !double.IsNaN(X) && !double.IsInfinity(X) && !double.IsNaN(Y) && !double.IsInfinity(Y);

        /// [2026-12-10 생성] 테스트와 오류 문구에 쓰는 글자
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
