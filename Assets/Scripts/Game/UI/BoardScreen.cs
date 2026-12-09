using System;
using System.Collections.Generic;
using AntEaterWar.Data;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using AntEaterWar.Run;
using UnityEngine;
using UnityEngine.UIElements;

namespace AntEaterWar.UI
{
    /// [2026-12-10 생성] 판 화면 컨트롤러. 화면의 입력을 한 곳에서 받아 판(RunSession)에 넘기고, 판의 상태를 화면에 그린다. 굴릴 수 있는지 같은 규칙은 판에 묻는다 (개발규칙 4절 '입력', 기획서 6절 '판 화면의 UI 요소')
    [RequireComponent(typeof(UIDocument))]
    public sealed class BoardScreen : MonoBehaviour
    {
        /// [2026-12-10 생성] 별 수(0~3)마다 보이는 별 기호. 별 등급이 없는 족보(0)는 비운다
        private static readonly string[] StarTexts = { string.Empty, "★", "★★", "★★★" };

        private UIDocument _document;
        private StringTable _table;
        private PresentationSettings _settings;
        private UxmlTexts _uxmlTexts;
        private Label _snacks;
        private Label _drawCost;
        private Button _drawButton;
        private VisualElement _overlay;
        private Button _closeButton;
        private DieView[] _dice;
        private Button _rollButton;
        private Label _rollsLeft;
        private Button _confirmButton;
        private Label _previewHand;
        private Label _previewAnteater;
        private AffinityMark _previewMark;
        private Label _previewAffinityName;
        private Label _previewStars;
        private VisualElement[] _handRows;
        private VisualElement _skipCatcher;
        private ConfirmEffectView _confirmEffect;
        private BenchStrip _bench;
        private readonly RollAnimation _rollAnimation = new RollAnimation();

        /// [2026-12-10 생성] 화면이 보이는 판. Init 전에는 null
        public RunSession Session { get; private set; }

        /// [2026-12-10 생성] 주사위판이 떠 있는지. 화면의 상태다
        public bool IsTrayOpen { get; private set; }

        /// [2026-12-10 생성] 굴림 연출이 도는 중인지. 도는 동안에는 건너뛰기만 받는다 (D-147)
        public bool IsRolling => _rollAnimation.IsPlaying;

        /// [2026-12-10 생성] 지금(또는 마지막) 굴림 연출의 시간(초)
        public float RollAnimationDuration => _rollAnimation.Duration;

        /// [2026-12-10 생성] 지금 도는 확정 연출 (D-133, D-144)
        public ConfirmEffect CurrentEffect => _confirmEffect.Effect;

        /// [2026-12-10 생성] UIDocument를 캐시한다
        private void Awake()
        {
            _document = GetComponent<UIDocument>();
        }

        /// [2026-12-10 생성] 판, 번역표, 연출 설정을 받아 화면을 잇는다. UIDocument가 요소를 만든 뒤(Start 이후)에 부른다. 화면에 필요한 요소가 없으면 거절한다
        public void Init(RunSession session, StringTable table, PresentationSettings settings)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            _table = table ?? throw new ArgumentNullException(nameof(table));
            _settings = settings ? settings : throw new ArgumentNullException(nameof(settings));

            var root = _document.rootVisualElement;
            _snacks = Find<Label>(root, "snacks");
            _drawCost = Find<Label>(root, "draw-cost");
            _drawButton = Find<Button>(root, "draw-button");
            _overlay = Find<VisualElement>(root, "dice-overlay");
            _closeButton = Find<Button>(root, "close-button");
            _rollButton = Find<Button>(root, "roll-button");
            _rollsLeft = Find<Label>(root, "rolls-left");
            _confirmButton = Find<Button>(root, "confirm-button");
            _previewHand = Find<Label>(root, "preview-hand");
            _previewAnteater = Find<Label>(root, "preview-anteater");
            _previewMark = Find<AffinityMark>(root, "preview-affinity-mark");
            _previewAffinityName = Find<Label>(root, "preview-affinity-name");
            _previewStars = Find<Label>(root, "preview-stars");
            _skipCatcher = Find<VisualElement>(root, "dice-skip");
            _confirmEffect = Find<ConfirmEffectView>(root, "confirm-effect");
            var benchToggle = Find<Button>(root, "bench-toggle");
            var benchPrev = Find<Button>(root, "bench-prev");
            var benchNext = Find<Button>(root, "bench-next");
            var benchStrip = Find<VisualElement>(root, "bench-strip");
            _bench = new BenchStrip(Find<VisualElement>(root, "bench"), benchPrev, benchNext, Find<VisualElement>(root, "bench-viewport"),
                Find<VisualElement>(root, "bench-slots"));
            _uxmlTexts = new UxmlTexts(root);
            _dice = CreateDice(Find<VisualElement>(root, "dice-row"));
            _handRows = CreateHandRows(Find<VisualElement>(root, "hand-list"));

            _drawButton.clicked += OpenTray;
            _closeButton.clicked += CloseTray;
            _rollButton.clicked += Roll;
            _confirmButton.clicked += Confirm;
            _skipCatcher.RegisterCallback<PointerDownEvent>(SkipRoll);
            benchToggle.clicked += _bench.Toggle;
            benchPrev.clicked += () => _bench.TurnPage(-1);
            benchNext.clicked += () => _bench.TurnPage(1);
            benchStrip.RegisterCallback<WheelEvent>(TurnBenchPageByWheel);
            Session.Rolled += StartRollAnimation;
            Session.Confirmed += PlayConfirmEffect;
            Session.Changed += Refresh;
            _settings.Changed += ApplySettings;
            _table.LanguageChanged += OnLanguageChanged;

            ApplySettings();
            RefreshTexts();
            SetTrayOpen(false);
        }

        /// [2026-12-10 생성] 판에 건 구독을 푼다
        private void OnDestroy()
        {
            if (Session != null)
            {
                Session.Rolled -= StartRollAnimation;
                Session.Confirmed -= PlayConfirmEffect;
                Session.Changed -= Refresh;
            }

            if (_settings)
            {
                _settings.Changed -= ApplySettings;
            }

            if (_table != null)
            {
                _table.LanguageChanged -= OnLanguageChanged;
            }
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 연출 설정(면의 방식, 언어)을 화면에 받는다. 플레이 중에 인스펙터에서 바꿔도 바로 받는다 (작업계획 1단계 끝나는 기준 9)
        private void ApplySettings()
        {
            foreach (var die in _dice)
            {
                die.SetFaceStyle(_settings.FaceStyle);
            }

            _table.SetLanguage(_settings.Language);
        }

        /// [2026-12-10 생성] 번역표의 언어가 바뀌었을 때. 글자를 모두 다시 넣는다 (D-108)
        private void OnLanguageChanged(Language language)
        {
            RefreshTexts();
        }

        /// [2026-12-10 생성] 확정 연출과 굴림 연출을 흘린다
        private void Update()
        {
            if (Session == null)
            {
                return;
            }

            _confirmEffect.Advance(Time.deltaTime);
            if (!IsRolling)
            {
                return;
            }

            if (_rollAnimation.Advance(Time.deltaTime))
            {
                EndRollAnimation();
                return;
            }

            ApplyRollPoses();
        }

        /// [2026-12-10 생성] 주사위 5개를 만든다. 누르면 남긴 표시를 바꾼다
        private DieView[] CreateDice(VisualElement row)
        {
            var dice = new DieView[HandRules.DiceCount];
            for (var i = 0; i < dice.Length; i++)
            {
                var index = i;
                dice[i] = new DieView { name = $"die-{i}" };
                dice[i].AddManipulator(new Clickable(() => ToggleHeld(index)));
                row.Add(dice[i]);
            }

            return dice;
        }

        /// [2026-12-10 생성] 족보 일람의 11줄을 낮은 족보부터 만든다. 줄마다 이름과 조건이다 (D-146)
        private static VisualElement[] CreateHandRows(VisualElement list)
        {
            var hands = (Hand[])Enum.GetValues(typeof(Hand));
            Array.Sort(hands);
            var rows = new VisualElement[hands.Length];
            foreach (var hand in hands)
            {
                var row = new VisualElement();
                row.AddToClassList("hand-row");
                var handName = new Label { name = "hand-name" };
                handName.AddToClassList("hand-row__name");
                row.Add(handName);
                var handRule = new Label { name = "hand-rule" };
                handRule.AddToClassList("hand-row__rule");
                row.Add(handRule);
                rows[(int)hand] = row;
                list.Add(row);
            }

            return rows;
        }

        /// [2026-12-10 생성] 뽑기 버튼. 주사위판을 띄운다. 뽑기 값은 처음 굴릴 때 낸다 (뽑기 순서 1)
        private void OpenTray()
        {
            SetTrayOpen(true);
        }

        /// [2026-12-10 생성] 닫기 버튼. 주사위판을 닫는다. 굴린 상태는 판에 남는다 (뽑기 순서 8)
        private void CloseTray()
        {
            SetTrayOpen(false);
        }

        /// [2026-12-10 생성] 굴리기 버튼. 판이 굴린다
        private void Roll()
        {
            Session.Roll();
        }

        /// [2026-12-10 생성] 주사위를 누름. 그 주사위의 남긴 표시를 바꾼다
        private void ToggleHeld(int index)
        {
            Session.SetHeld(index, !Session.Held[index]);
        }

        /// [2026-12-10 생성] 판이 굴렸을 때. 이번에 굴린 주사위만 연출한다. 결과는 이미 정해져 있다. 빠른 굴림이면 짧게 돈다 (D-64, D-65)
        private void StartRollAnimation(IReadOnlyList<bool> rolled)
        {
            _rollAnimation.Start(rolled, _settings.RollAnimationDuration);
            _skipCatcher.EnableInClassList("dice-skip--active", IsRolling);
            if (IsRolling)
            {
                ApplyRollPoses();
            }
        }

        /// [2026-12-10 생성] 연출 중에 주사위판을 누름. 연출을 건너뛴다. 이 누름은 아래의 버튼이나 주사위에 가지 않는다 (D-147)
        private void SkipRoll(PointerDownEvent evt)
        {
            evt.StopPropagation();
            _rollAnimation.Skip();
            EndRollAnimation();
        }

        /// [2026-12-10 생성] 연출이 끝났을 때. 주사위를 제자리에 두고 결과(미리보기, 강조)를 보인다
        private void EndRollAnimation()
        {
            _skipCatcher.EnableInClassList("dice-skip--active", false);
            foreach (var die in _dice)
            {
                die.style.translate = StyleKeyword.Null;
                die.style.rotate = StyleKeyword.Null;
                die.style.scale = StyleKeyword.Null;
                die.style.opacity = StyleKeyword.Null;
            }

            Refresh();
        }

        /// [2026-12-10 생성] 굴리는 주사위에 연출의 지금 자세와 면을 입힌다
        private void ApplyRollPoses()
        {
            for (var i = 0; i < _dice.Length; i++)
            {
                if (!_rollAnimation.IsRolled(i))
                {
                    continue;
                }

                var pose = _rollAnimation.PoseOf(i);
                var die = _dice[i];
                die.style.translate = new Translate(pose.Offset.x, pose.Offset.y);
                die.style.rotate = new Rotate(pose.Angle);
                die.style.scale = new Scale(new Vector2(pose.Scale, pose.Scale));
                die.style.opacity = pose.Opacity;
                die.Show(pose.Landed ? Session.Faces[i] : RollAnimation.TumbleFace(Session.Faces[i], pose.TumbleStep));
            }
        }

        /// [2026-12-10 생성] 확정 버튼. 판이 족보를 정하고 개미핥기를 대기석에 넣는다
        private void Confirm()
        {
            Session.Confirm();
        }

        /// [2026-12-10 생성] 대기석 띠 위의 마우스 휠. 아래로 굴리면 다음 쪽, 위로 굴리면 앞 쪽이다 (D-143)
        private void TurnBenchPageByWheel(WheelEvent evt)
        {
            if (evt.delta.y == 0f)
            {
                return;
            }

            _bench.TurnPage(evt.delta.y > 0f ? 1 : -1);
            evt.StopPropagation();
        }

        /// [2026-12-10 생성] 판이 확정했을 때. 귀한 족보(설정의 기준 이상)면 귀한 족보의 연출을, 아니면 보통의 확정 연출을 튼다. 연출은 다음 조작을 막지 않는다 (D-133, D-144)
        private void PlayConfirmEffect(DrawOutcome outcome)
        {
            var rare = _settings.IsRare(outcome.Hand);
            _confirmEffect.Play(rare ? ConfirmEffect.Rare : ConfirmEffect.Normal, outcome.Affinity,
                rare ? _settings.RareConfirmDuration : _settings.ConfirmDuration);
        }

        /// [2026-12-10 생성] 주사위판을 띄우거나 닫는다
        private void SetTrayOpen(bool open)
        {
            IsTrayOpen = open;
            _overlay.EnableInClassList("dice-overlay--open", open);
        }

        /// [2026-12-10 생성] 지금 언어로 글자를 모두 넣는다(UXML의 키, 족보 일람). 판의 상태에 딸린 글자는 Refresh가 넣는다
        private void RefreshTexts()
        {
            _uxmlTexts.Apply(_table);
            for (var i = 0; i < _handRows.Length; i++)
            {
                _handRows[i].Q<Label>("hand-name").text = _table.Get(TextKeys.HandName((Hand)i));
                _handRows[i].Q<Label>("hand-rule").text = _table.Get(TextKeys.HandRule((Hand)i));
            }

            Refresh();
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 판의 상태(간식, 뽑기 값, 주사위, 남긴 표시, 버튼, 남은 굴림, 미리보기, 일람의 강조, 대기석)를 화면에 그린다. 굴림 연출 중에는 굴리는 주사위의 면을 연출에 맡기고, 조작을 막고, 결과를 드러내지 않는다
        private void Refresh()
        {
            _snacks.text = string.Format(_table.Get("hud.snacks"), Session.Snacks);
            _drawCost.text = string.Format(_table.Get("hud.draw_cost"), Session.NextDrawCost);
            for (var i = 0; i < _dice.Length; i++)
            {
                if (!IsRolling || !_rollAnimation.IsRolled(i))
                {
                    _dice[i].Show(Session.Faces[i]);
                }

                _dice[i].EnableInClassList(DieView.HeldUssClassName, Session.Held[i]);
                _dice[i].SetEnabled(Session.CanHold && !IsRolling);
            }

            _rollButton.SetEnabled(Session.CanRoll && !IsRolling);
            _rollsLeft.text = string.Format(_table.Get("dice.rolls_left"), Session.RollsLeft);
            _confirmButton.SetEnabled(Session.CanConfirm && !IsRolling);
            _bench.Show(Session.Bench.Slots, _table);
            RefreshPreview();
        }

        /// [2026-12-10 생성] 미리보기와 일람의 강조. 굴리기 전과 굴림 연출 중에는 비운다 (D-104, D-146)
        private void RefreshPreview()
        {
            var preview = IsRolling ? null : Session.Preview;
            _previewHand.text = preview.HasValue ? _table.Get(TextKeys.HandName(preview.Value.Hand)) : string.Empty;
            _previewAnteater.text = preview.HasValue ? _table.Get(TextKeys.AnteaterName(preview.Value.AnteaterId)) : string.Empty;
            _previewAffinityName.text = preview.HasValue ? _table.Get(TextKeys.AffinityName(preview.Value.Affinity)) : string.Empty;
            _previewStars.text = preview.HasValue ? StarTexts[preview.Value.Stars] : string.Empty;
            _previewMark.style.display = preview.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (preview.HasValue)
            {
                _previewMark.Affinity = preview.Value.Affinity;
            }

            for (var i = 0; i < _handRows.Length; i++)
            {
                _handRows[i].EnableInClassList("hand-row--current", preview.HasValue && (int)preview.Value.Hand == i);
            }
        }

        /// [2026-12-10 생성] 이름으로 요소를 찾는다. 없으면 거절한다
        private static T Find<T>(VisualElement root, string name) where T : VisualElement
        {
            return root.Q<T>(name) ?? throw new InvalidOperationException($"판 화면의 UXML에 {name} 요소가 없다");
        }
    }
}
