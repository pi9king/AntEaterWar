using System;

namespace AntEaterWar.Yard
{
    /// [2026-12-10 생성] 길가의 자리 하나. 개미핥기를 놓는 곳이다 (기획서 D-30, D-151)
    [Serializable]
    public struct YardSpot
    {
        /// [2026-12-10 생성] 자리의 가운데(판 좌표). 놓인 개미핥기의 가운데이기도 하다
        public BoardPoint Position;

        /// [2026-12-10 생성] 판을 시작할 때 열려 있는지. 잠긴 자리는 3단계에 연다 (D-37)
        public bool OpenAtStart;
    }
}
