using System;
using System.Collections;
using System.Collections.Generic;
using AntEaterWar.Anteaters;
using AntEaterWar.Combat;
using AntEaterWar.Data;
using AntEaterWar.Dice;
using AntEaterWar.Localization;
using AntEaterWar.Run;
using AntEaterWar.UI;
using AntEaterWar.Yard;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace AntEaterWar.Tests
{
    /// [2026-12-10 생성] 실제 판 화면 에셋(UXML, 패널 설정, 번역표)을 렌더 텍스처에 그리는 판 화면 하나. 판과 연출 설정은 테스트가 넣고, 수치는 규칙 검증용 임의 값이다 (개발규칙 6절 '수치'). 패널을 화면 대신 텍스처에 그려 Game 뷰의 크기에 기대지 않는다
    internal sealed class BoardFixture : IDisposable
    {
        private const string BoardUxmlPath = "Assets/UI/Board.uxml";
        private const string PanelSettingsPath = "Assets/UI/BoardPanelSettings.asset";
        private const string StringsPath = "Assets/Data/Localization/strings.csv";

        private readonly List<Object> _created = new List<Object>();

        /// [2026-12-10 생성] 판 화면 컨트롤러
        public BoardScreen Screen { get; private set; }

        /// [2026-12-10 생성] 판 화면의 뿌리 요소
        public VisualElement Root { get; private set; }

        /// [2026-12-10 생성] 화면이 보이는 판
        public RunSession Session { get; private set; }

        /// [2026-12-10 생성] 화면이 쓰는 번역표
        public StringTable Table { get; private set; }

        /// [2026-12-10 생성] 화면이 쓰는 연출 설정(메모리에만 있다)
        public PresentationSettings Settings { get; private set; }

        /// [2026-12-10 생성, 2026-12-10 변경] 시작 간식 100, 뽑기 값 10과 +2, 최대 굴림 3, 가중치 모두 1, 원 페어·플러시에 별 구간이 있는 설정. 집의 체력은 30이고 전투와 웨이브는 검증을 통과하는 최소한의 값이다
        public static RunConfig Config(int startingSnacks = 100)
        {
            return new RunConfig
            {
                StartingSnacks = startingSnacks,
                DrawBaseCost = 10,
                DrawCostStep = 2,
                Roll = new RollConfig
                {
                    MaxRolls = 3,
                    PipWeights = new[] { 1, 1, 1, 1, 1, 1 },
                    AffinityWeights = new[] { 1, 1, 1 },
                },
                Stars = new StarConfig
                {
                    Bands = new[]
                    {
                        new StarBand { Hand = Hand.OnePair, TwoStarsFrom = 17, ThreeStarsFrom = 20 },
                        new StarBand { Hand = Hand.Flush, TwoStarsFrom = 17, ThreeStarsFrom = 20 },
                    },
                },
                HouseHealth = 30,
                Combat = Combat(),
                Waves = new WaveConfig
                {
                    ScoreBase = 1,
                    ScorePerWave = 0,
                    Opening = new WaveMix[0],
                    Cycle = new[] { new WaveMix { Small = 100 } },
                    HealthGrowth = 1,
                    SpawnSeconds = 1,
                    MaxAntsOnField = 10,
                },
            };
        }

        /// [2026-12-10 생성] 족보마다 공격력 1, 1번, 1마리, 주기 1초, 사거리 100, 직선 100, 연쇄 거리 100이고, 개미는 크기마다 체력 1, 속도 100, 점수 1인 전투 설정
        private static CombatConfig Combat()
        {
            var hands = new List<HandStats>();
            foreach (Hand hand in Enum.GetValues(typeof(Hand)))
            {
                hands.Add(new HandStats { Hand = hand, Damage = 1, Hits = 1, Targets = 1, Period = 1, Range = 100, LineLength = 100, ChainRange = 100 });
            }

            var ants = new List<AntStats>();
            foreach (AntSize size in Enum.GetValues(typeof(AntSize)))
            {
                ants.Add(new AntStats { Size = size, Health = 1, Speed = 100, WaveScore = 1 });
            }

            return new CombatConfig
            {
                StepSeconds = 0.02,
                StarMultipliers = new[] { 1.0, 1.0, 1.0 },
                AffinityPower = new[] { 1.0, 1.0, 1.0 },
                StrongMultiplier = 1,
                WeakMultiplier = 1,
                LineWidth = 10,
                Hands = hands.ToArray(),
                Ants = ants.ToArray(),
            };
        }

        /// [2026-12-10 생성] 가로로 곧은 길 (100, 540) → (1820, 540)과 그 위쪽의 열린 자리 하나
        public static YardConfig Yard()
        {
            return new YardConfig
            {
                Id = "yard_test_line",
                Corners = new[] { new BoardPoint(100, 540), new BoardPoint(1820, 540) },
                CornerRadius = 0,
                PathWidth = 110,
                SpotDiameter = 140,
                Spots = new[] { new YardSpot { Position = new BoardPoint(960, 300), OpenAtStart = true } },
            };
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 씨앗으로 시작한 새 판
        public static RunSession NewSession(ulong seed = 1, int startingSnacks = 100)
        {
            return new RunSession(Config(startingSnacks), Yard(), new Pcg32Random(seed));
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 면을 굴린 상태(주지 않으면 한 번 굴림)로 이어 가는 판. 간식 90, 뽑은 횟수 1이다. 눈은 "12345", 문양은 L·S·H 글자로 쓰고, 계열은 가장 많은 문양이어야 한다. 대기석은 주지 않으면 비어 있다
        public static RunSession RolledSession(string pips, string affinities, Affinity affinity, int rollCount = 1, params BenchSlot[] bench)
        {
            var state = new RunState
            {
                Snacks = 90,
                DrawCount = 1,
                RollCount = rollCount,
                FacePips = new int[HandRules.DiceCount],
                FaceAffinities = new Affinity[HandRules.DiceCount],
                Held = new bool[HandRules.DiceCount],
                Affinity = affinity,
                Bench = bench,
                Random = new Pcg32Random(1).State,
                Spots = new Anteater[Yard().Spots.Length],
            };
            for (var i = 0; i < HandRules.DiceCount; i++)
            {
                state.FacePips[i] = pips[i] - '0';
                state.FaceAffinities[i] = affinities[i] == 'L' ? Affinity.Lick : affinities[i] == 'S' ? Affinity.Scratch : Affinity.Headbutt;
            }

            return RunSession.Restore(Config(), Yard(), state);
        }

        /// [2026-12-10 생성] 굴리기 전이고 대기석에 칸이 있는 판
        public static RunSession SessionWithBench(params BenchSlot[] bench)
        {
            var state = new RunState
            {
                Snacks = 100,
                FacePips = new int[HandRules.DiceCount],
                FaceAffinities = new Affinity[HandRules.DiceCount],
                Held = new bool[HandRules.DiceCount],
                Bench = bench,
                Random = new Pcg32Random(1).State,
                Spots = new Anteater[Yard().Spots.Length],
            };
            return RunSession.Restore(Config(), Yard(), state);
        }

        /// [2026-12-10 생성, 2026-12-10 변경] 판 화면을 만들어 잇고 배치가 끝나기를 기다린다. 연출 시간은 0이라 굴린 결과와 확정이 바로 보인다(연출을 보는 테스트는 시간을 따로 넣는다). 언어는 주지 않으면 한국어다
        public IEnumerator Create(RunSession session, int width = 1920, int height = 1080, Language language = Language.Korean)
        {
            Session = session;
            Table = StringTable.Parse(BoardTestSetup.LoadAsset<TextAsset>(StringsPath).text, language);
            Settings = ScriptableObject.CreateInstance<PresentationSettings>();
            _created.Add(Settings);
            Settings.Language = language;
            Settings.RollDuration = 0f;
            Settings.QuickRollDuration = 0f;
            Settings.ConfirmDuration = 0f;
            Settings.RareConfirmDuration = 0f;
            Settings.RareHandFrom = Hand.Flush;

            var gameObject = new GameObject("Board");
            gameObject.SetActive(false);
            _created.Add(gameObject);
            var document = gameObject.AddComponent<UIDocument>();
            var texture = new RenderTexture(width, height, 24);
            _created.Add(texture);
            var panelSettings = Object.Instantiate(BoardTestSetup.LoadAsset<PanelSettings>(PanelSettingsPath));
            _created.Add(panelSettings);
            panelSettings.targetTexture = texture;
            document.panelSettings = panelSettings;
            document.visualTreeAsset = BoardTestSetup.LoadAsset<VisualTreeAsset>(BoardUxmlPath);
            Screen = gameObject.AddComponent<BoardScreen>();
            gameObject.SetActive(true);
            Root = document.rootVisualElement;
            Screen.Init(session, Table, Settings);
            yield return null;
            yield return null;
        }

        /// [2026-12-10 생성] 요소의 가운데를 포인터로 누르고 뗀다. 그 자리의 맨 위 요소가 이 요소(또는 그 안)가 아니면 테스트가 실패한다
        public static void Click(VisualElement element)
        {
            Assert.That(element, Is.Not.Null);
            var position = element.worldBound.center;
            var target = element.panel.Pick(position);
            Assert.That(target == element || element.Contains(target), Is.True, $"{element.name}의 가운데가 {target?.name}에 가려져 있다");
            PressAt(element.panel, position);
        }

        /// [2026-12-10 생성] 패널의 한 자리에서 마우스 휠을 굴린다. 양수는 아래로 굴림이다. 그 자리의 맨 위 요소에 보낸다
        public static void WheelAt(IPanel panel, Vector2 position, float deltaY)
        {
            var target = panel.Pick(position);
            Assert.That(target, Is.Not.Null, $"{position}에 요소가 없다");
            var wheel = new Event { mousePosition = position, delta = new Vector2(0f, deltaY), type = EventType.ScrollWheel };
            using (var e = WheelEvent.GetPooled(wheel))
            {
                target.SendEvent(e);
            }
        }

        /// [2026-12-10 생성] 패널의 한 자리를 포인터로 누르고 뗀다. 누를 때와 뗄 때 그 자리의 맨 위 요소에 보낸다
        public static void PressAt(IPanel panel, Vector2 position)
        {
            SendPointer(panel, position, EventType.MouseDown);
            SendPointer(panel, position, EventType.MouseUp);
        }

        /// [2026-12-10 생성] 패널의 한 자리에 포인터 누름이나 뗌을 보낸다
        private static void SendPointer(IPanel panel, Vector2 position, EventType type)
        {
            var target = panel.Pick(position);
            Assert.That(target, Is.Not.Null, $"{position}에 요소가 없다");
            var mouse = new Event { mousePosition = position, button = 0, clickCount = 1, type = type };
            if (type == EventType.MouseDown)
            {
                using (var down = PointerDownEvent.GetPooled(mouse))
                {
                    target.SendEvent(down);
                }
            }
            else
            {
                using (var up = PointerUpEvent.GetPooled(mouse))
                {
                    target.SendEvent(up);
                }
            }
        }

        /// [2026-12-10 생성] 이름으로 요소를 찾는다. 없으면 테스트가 실패한다
        public T Q<T>(string name) where T : VisualElement
        {
            var element = Root.Q<T>(name);
            Assert.That(element, Is.Not.Null, name);
            return element;
        }

        /// [2026-12-10 생성] 요소가 실제로 보이는지(자신과 조상이 모두 display가 None이 아니고 보이는 상태)
        public static bool IsShown(VisualElement element)
        {
            for (var e = element; e != null; e = e.parent)
            {
                if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden)
                {
                    return false;
                }
            }

            return true;
        }

        /// [2026-12-10 생성] 만든 것을 모두 지운다
        public void Dispose()
        {
            foreach (var created in _created)
            {
                if (created != null)
                {
                    Object.Destroy(created);
                }
            }

            _created.Clear();
        }
    }
}
