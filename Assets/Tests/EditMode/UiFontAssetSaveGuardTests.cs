using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TextCore.Text;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] UI 글꼴 에셋의 저장 가드가 플레이 중에 채워진 Pretendard 글자를 디스크에 쓰지 않는지 본다. 실제 두 에셋을 쓰고, 끝나면 비워 디스크의 내용을 테스트 전과 같게 둔다
    public sealed class UiFontAssetSaveGuardTests
    {
        private static readonly string[] FontAssetPaths = { UiFontAssetSaveGuard.RegularFontAsset, UiFontAssetSaveGuard.BoldFontAsset };
        private const string OtherAsset = "Assets/Data/GameBalance.asset";
        private readonly Dictionary<string, byte[]> _bytesOnDisk = new Dictionary<string, byte[]>();

        /// [2026-12-09 생성] 테스트 전 디스크의 두 에셋 내용을 적어 둔다
        [SetUp]
        public void RecordFontAssetsOnDisk()
        {
            foreach (var path in FontAssetPaths)
            {
                _bytesOnDisk[path] = File.ReadAllBytes(path);
            }
        }

        /// [2026-12-09 생성] 테스트가 채운 글자를 비워 저장하고, 그래도 디스크의 내용이 다르면 테스트 전 내용으로 되돌린다
        [TearDown]
        public void RestoreFontAssets()
        {
            foreach (var path in FontAssetPaths)
            {
                AssetDatabase.LoadAssetAtPath<FontAsset>(path).ClearFontAssetData(true);
                AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(path));
                if (File.ReadAllBytes(path).SequenceEqual(_bytesOnDisk[path]))
                {
                    continue;
                }

                File.WriteAllBytes(path, _bytesOnDisk[path]);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
        }

        /// [2026-12-09 생성] 플레이 모드 밖에서 저장하면, 글자가 채워진 Pretendard FontAsset은 글자를 비운 채 쓰여 디스크의 내용이 그대로다. 200글자는 아틀라스가 두 장으로 늘어 하위 에셋이 붙는 경우다
        [Test]
        public void ShouldWritePretendardFontAssetWithoutGlyphsWhenSavedOutsidePlayMode([ValueSource(nameof(FontAssetPaths))] string path, [Values(8, 200)] int characterCount)
        {
            var fontAsset = AssetDatabase.LoadAssetAtPath<FontAsset>(path);
            Assert.That(fontAsset.TryAddCharacters(Hangul(characterCount), false), Is.True, "Pretendard에 한글 음절이 모두 있어야 한다");

            AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(path));

            Assert.That(File.ReadAllBytes(path), Is.EqualTo(_bytesOnDisk[path]), path + "는 글자 없는 상태 그대로 쓰여야 한다");
            Assert.That(fontAsset.characterTable, Is.Empty, path);
            Assert.That(fontAsset.glyphTable, Is.Empty, path);
            Assert.That(fontAsset.atlasTextures, Has.Length.EqualTo(1), path);
        }

        /// [2026-12-09 생성] 플레이 모드 밖에서 저장할 때는 저장 목록을 바꾸지 않는다. 글꼴 에셋도 비운 뒤 저장된다
        [Test]
        public void ShouldKeepEverySavedPathOutsidePlayMode()
        {
            var paths = new[] { OtherAsset, UiFontAssetSaveGuard.RegularFontAsset, "Assets/Scenes/Game.unity", UiFontAssetSaveGuard.BoldFontAsset };

            Assert.That(UiFontAssetSaveGuard.PrepareSave(paths, false), Is.EqualTo(paths));
        }

        /// [2026-12-09 생성] 플레이 중에 저장하면 두 Pretendard FontAsset은 저장 목록에서 빠지고 그려지는 중인 글자도 비우지 않는다. 다른 에셋은 그대로 저장된다
        [Test]
        public void ShouldKeepPretendardFontAssetsOutOfSaveWithoutClearingThemDuringPlayMode()
        {
            var fontAssets = FontAssetPaths.Select(AssetDatabase.LoadAssetAtPath<FontAsset>).ToArray();
            foreach (var fontAsset in fontAssets)
            {
                fontAsset.TryAddCharacters("개미핥기", false);
            }

            var saved = UiFontAssetSaveGuard.PrepareSave(new[] { UiFontAssetSaveGuard.RegularFontAsset, OtherAsset, UiFontAssetSaveGuard.BoldFontAsset }, true);

            Assert.That(saved, Is.EqualTo(new[] { OtherAsset }));
            foreach (var fontAsset in fontAssets)
            {
                Assert.That(fontAsset.characterTable, Has.Count.EqualTo(4), fontAsset.name);
            }
        }

        /// [2026-12-09 생성] 가-부터 차례로 count개의 한글 음절
        private static string Hangul(int count)
        {
            return new string(Enumerable.Range(0xAC00, count).Select(code => (char)code).ToArray());
        }
    }
}
