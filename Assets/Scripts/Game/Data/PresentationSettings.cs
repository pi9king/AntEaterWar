using System;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using UnityEngine;

namespace AntEaterWar.Data
{
    /// [2026-12-10 생성] 화면과 연출의 설정을 모은 에셋. Assets/Data/PresentationSettings.asset 하나를 두고 인스펙터에서 조정한다. 플레이 중에 고친 값은 Changed로 화면에 바로 알린다. 설정 화면은 7단계에 만든다 (작업계획 1단계 '모델이 잡은 것', 개발규칙 6절 '수치')
    [CreateAssetMenu(menuName = "AntEaterWar/Presentation Settings", fileName = "PresentationSettings")]
    public sealed class PresentationSettings : ScriptableObject
    {
        [SerializeField] private Language _language;
        [SerializeField] private DieFaceStyle _faceStyle;
        [SerializeField] private float _rollDuration;
        [SerializeField] private bool _quickRoll;
        [SerializeField] private float _quickRollDuration;
        [SerializeField] private float _confirmDuration;
        [SerializeField] private float _rareConfirmDuration;
        [SerializeField] private Hand _rareHandFrom;

        /// [2026-12-10 생성] 값이 바뀌었을 때. 코드에서 바꾸거나 인스펙터에서 고치면 난다
        public event Action Changed;

        /// [2026-12-10 생성] 화면의 언어 (기획서 D-10, D-108)
        public Language Language
        {
            get => _language;
            set => Set(ref _language, value);
        }

        /// [2026-12-10 생성] 주사위 면의 방식 (기획서 7절 '미정')
        public DieFaceStyle FaceStyle
        {
            get => _faceStyle;
            set => Set(ref _faceStyle, value);
        }

        /// [2026-12-10 생성] 보통 굴림 연출의 시간(초) (D-64)
        public float RollDuration
        {
            get => _rollDuration;
            set => Set(ref _rollDuration, value);
        }

        /// [2026-12-10 생성] 빠른 굴림을 켰는지. 켜면 굴림 연출이 늘 짧다 (D-65)
        public bool QuickRoll
        {
            get => _quickRoll;
            set => Set(ref _quickRoll, value);
        }

        /// [2026-12-10 생성] 빠른 굴림일 때 굴림 연출의 시간(초) (D-65)
        public float QuickRollDuration
        {
            get => _quickRollDuration;
            set => Set(ref _quickRollDuration, value);
        }

        /// [2026-12-10 생성] 확정 연출의 시간(초) (D-133)
        public float ConfirmDuration
        {
            get => _confirmDuration;
            set => Set(ref _confirmDuration, value);
        }

        /// [2026-12-10 생성] 귀한 족보를 확정했을 때 연출의 시간(초) (D-133, D-144)
        public float RareConfirmDuration
        {
            get => _rareConfirmDuration;
            set => Set(ref _rareConfirmDuration, value);
        }

        /// [2026-12-10 생성] 귀한 족보의 기준. 이 족보와 그보다 높은 족보가 귀한 족보다 (D-144)
        public Hand RareHandFrom
        {
            get => _rareHandFrom;
            set => Set(ref _rareHandFrom, value);
        }

        /// [2026-12-10 생성] 지금 굴림 연출의 시간. 빠른 굴림이면 빠른 굴림의 시간이다 (D-65)
        public float RollAnimationDuration => _quickRoll ? _quickRollDuration : _rollDuration;

        /// [2026-12-10 생성] 귀한 족보인지 (D-144)
        public bool IsRare(Hand hand)
        {
            return hand >= _rareHandFrom;
        }

        /// [2026-12-10 생성] 음수이거나 수가 아닌 시간, 정의되지 않은 언어·면의 방식·족보를 ArgumentException으로 거절한다
        public void Validate()
        {
            RequireDuration(_rollDuration, nameof(RollDuration));
            RequireDuration(_quickRollDuration, nameof(QuickRollDuration));
            RequireDuration(_confirmDuration, nameof(ConfirmDuration));
            RequireDuration(_rareConfirmDuration, nameof(RareConfirmDuration));
            RequireDefined(typeof(Language), _language, nameof(Language));
            RequireDefined(typeof(DieFaceStyle), _faceStyle, nameof(FaceStyle));
            RequireDefined(typeof(Hand), _rareHandFrom, nameof(RareHandFrom));
        }

        /// [2026-12-10 생성] 인스펙터에서 값을 고치면 Unity가 부른다. 화면에 알린다
        private void OnValidate()
        {
            Changed?.Invoke();
        }

        /// [2026-12-10 생성] 값을 넣고 알린다
        private void Set<T>(ref T field, T value)
        {
            field = value;
            Changed?.Invoke();
        }

        /// [2026-12-10 생성] 0 이상의 유한한 시간인지 본다
        private static void RequireDuration(float seconds, string name)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f)
            {
                throw new ArgumentException($"{name}은 0 이상의 시간이어야 한다 (값 {seconds})", name);
            }
        }

        /// [2026-12-10 생성] 정의된 enum 값인지 본다
        private static void RequireDefined(Type type, object value, string name)
        {
            if (!Enum.IsDefined(type, value))
            {
                throw new ArgumentException($"{name}이 정의되지 않은 값이다 (값 {Convert.ToInt32(value)})", name);
            }
        }
    }
}
