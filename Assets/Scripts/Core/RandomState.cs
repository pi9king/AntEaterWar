using System;

namespace AntEaterWar
{
    /// [2026-12-09 생성] 난수의 상태. 판의 상태 묶음에 담아 옮기면 같은 수열로 이어진다
    [Serializable]
    public struct RandomState
    {
        /// [2026-12-09 생성] 생성기의 내부 상태
        public ulong State;

        /// [2026-12-09 생성] 수열의 갈래를 정하는 홀수 증분
        public ulong Increment;
    }
}
