using AntEaterWar.Yard;
using UnityEngine;

namespace AntEaterWar.Data
{
    /// [2026-12-10 생성] 길 시안 에셋. 시안마다 Assets/Data/Yards/에 하나를 두고, 수치 에셋이 쓸 시안을 가리킨다. 규칙 코드가 받는 설정 객체를 이 에셋이 채운다 (기획서 D-150, 작업계획 2단계 '수치 에셋', 개발규칙 6절 '수치')
    [CreateAssetMenu(menuName = "AntEaterWar/Yard Layout", fileName = "Yard")]
    public sealed class YardLayout : ScriptableObject
    {
        /// [2026-12-10 생성] 길 시안의 설정(ID, 길, 너비, 자리)
        public YardConfig Config;
    }
}
