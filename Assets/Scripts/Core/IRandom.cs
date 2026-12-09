namespace AntEaterWar
{
    /// [2026-12-09 생성] 게임 규칙이 쓰는 난수. 테스트는 정해진 수열을 내는 구현을 넣는다 (개발규칙 4절 '난수')
    public interface IRandom
    {
        /// [2026-12-09 생성] 0 이상 maxExclusive 미만의 정수를 돌려준다
        int Next(int maxExclusive);
    }
}
