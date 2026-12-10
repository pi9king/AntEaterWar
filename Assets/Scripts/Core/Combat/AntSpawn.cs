namespace AntEaterWar.Combat
{
    /// [2026-12-10 생성] 웨이브에서 개미 한 마리가 나오는 때와 크기
    public readonly struct AntSpawn
    {
        /// [2026-12-10 생성] 때와 크기를 받는다
        public AntSpawn(int tick, AntSize size)
        {
            Tick = tick;
            Size = size;
        }

        /// [2026-12-10 생성] 웨이브를 시작하고 몇 번째 계산에 나오는지
        public int Tick { get; }

        /// [2026-12-10 생성] 크기
        public AntSize Size { get; }
    }
}
