namespace AntEaterWar.Dice
{
    /// [2026-12-09 생성] 주사위 문양이자 개미핥기의 계열 3종. 저장되는 값이라 순서를 바꾸지 않는다 (기획서 D-23, D-25, D-75)
    public enum Affinity
    {
        /// [2026-12-09 생성] 핥기
        Lick = 0,

        /// [2026-12-09 생성] 할퀴기
        Scratch = 1,

        /// [2026-12-09 생성] 박치기
        Headbutt = 2,
    }
}
