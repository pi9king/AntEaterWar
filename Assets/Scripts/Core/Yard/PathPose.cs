namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 길 위의 한 자리와 그곳의 진행 방향(길이 1인 판 좌표 벡터)
    public readonly struct PathPose
    {
        /// [2026-12-10 생성] 판 좌표의 자리
        public BoardPoint Position { get; }

        /// [2026-12-10 생성] 걷는 방향. 길이가 1이다
        public BoardPoint Direction { get; }

        /// [2026-12-10 생성] 값을 모두 받는다
        public PathPose(BoardPoint position, BoardPoint direction)
        {
            Position = position;
            Direction = direction;
        }
    }
}
