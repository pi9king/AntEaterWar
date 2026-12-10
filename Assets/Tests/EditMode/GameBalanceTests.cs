using System.Linq;
using AntEaterWar.Combat;
using AntEaterWar.Data;
using AntEaterWar.Dice;
using NUnit.Framework;
using UnityEditor;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 데이터 검증기. 수치 에셋이 검증(구간의 순서, 값의 범위)을 통과하는지 본다. 조정될 수치 자체는 못 박지 않는다 (개발규칙 6절 '수치', '데이터 검증기')
    public sealed class GameBalanceTests
    {
        /// [2026-12-09 생성] 수치 에셋의 경로
        public const string AssetPath = "Assets/Data/GameBalance.asset";

        private static GameBalance Load()
        {
            var balance = AssetDatabase.LoadAssetAtPath<GameBalance>(AssetPath);
            Assert.That(balance, Is.Not.Null, $"{AssetPath}에 수치 에셋이 없다");
            Assert.That(balance.Run, Is.Not.Null, "판의 수치가 비었다");
            return balance;
        }

        /// [2026-12-09 생성, 2026-12-10 변경] 수치 에셋이 판의 설정 검증을 통과한다(음수가 아닌 간식·뽑기 값, 굴림 횟수, 가중치, 별 구간의 순서와 범위, 집의 체력, 전투 수치의 범위, 웨이브 비율의 합)
        [Test]
        public void ShouldPassRunConfigValidation()
        {
            Assert.DoesNotThrow(() => Load().Run.Validate());
        }

        /// [2026-12-10 생성] 수치 에셋에 족보 11종과 개미 크기 3종의 능력치가 다 있다. 값의 범위와 비율의 합은 판의 설정 검증이 본다 (작업계획 2단계 '테스트')
        [Test]
        public void ShouldHaveCombatStatsForEveryHandAndAntSize()
        {
            var combat = Load().Run.Combat;
            Assert.That(combat, Is.Not.Null, "전투 수치가 비었다");

            foreach (Hand hand in System.Enum.GetValues(typeof(Hand)))
            {
                Assert.DoesNotThrow(() => combat.StatsOf(hand), hand.ToString());
            }

            foreach (AntSize size in System.Enum.GetValues(typeof(AntSize)))
            {
                Assert.DoesNotThrow(() => combat.AntOf(size), size.ToString());
            }

            Assert.That(combat.Hands.Length, Is.EqualTo(11));
            Assert.That(combat.Ants.Length, Is.EqualTo(3));
        }

        /// [2026-12-10 생성] 수치 에셋이 길 시안 폴더의 시안 하나를 가리킨다. 어느 시안인지는 못 박지 않는다 (D-150)
        [Test]
        public void ShouldPointToYardDraftInYardFolder()
        {
            var yard = Load().Yard;

            Assert.That(yard, Is.Not.Null, "수치 에셋이 길 시안을 가리키지 않는다");
            Assert.That(AssetDatabase.GetAssetPath(yard), Does.StartWith(YardDataTests.Folder + "/"));
        }

        /// [2026-12-09 생성] 별 등급의 구분 가운데 [확정]인 것만 본다. 족보 없음·스몰 스트레이트·라지 스트레이트·파이브 다이스는 구간이 없고, 풀 하우스·포 다이스는 있다 (기획서 D-57, D-95)
        [TestCase(Hand.NoHand, false)]
        [TestCase(Hand.SmallStraight, false)]
        [TestCase(Hand.LargeStraight, false)]
        [TestCase(Hand.FiveDice, false)]
        [TestCase(Hand.FullHouse, true)]
        [TestCase(Hand.FourDice, true)]
        public void ShouldGiveStarBandsOnlyToConfirmedStarHands(Hand hand, bool hasBand)
        {
            var bands = Load().Run.Stars.Bands;

            Assert.That(bands.Any(b => b.Hand == hand), Is.EqualTo(hasBand));
        }
    }
}
