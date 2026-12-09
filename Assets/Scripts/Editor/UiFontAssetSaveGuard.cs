using System.Linq;
using UnityEditor;
using UnityEngine.TextCore.Text;

namespace AntEaterWar
{
    /// [2026-12-09 생성] UI 글꼴(개발규칙 7절 Pretendard)의 FontAsset 에셋이 플레이 중에 채운 글자(글자·글리프 표와 늘어난 아틀라스)를 안은 채 디스크에 쓰이지 않게 한다. 비우는 것은 그 글자뿐이라 인스펙터에서 고친 설정은 그대로 저장된다. anteater 프로젝트의 같은 가드를 가져왔다
    public sealed class UiFontAssetSaveGuard : AssetModificationProcessor
    {
        /// [2026-12-09 생성] 화면이 쓰는 Pretendard Regular의 FontAsset 에셋
        public const string RegularFontAsset = "Assets/UI/Fonts/Pretendard-Regular SDF.asset";

        /// [2026-12-09 생성] 화면이 쓰는 Pretendard Bold의 FontAsset 에셋
        public const string BoldFontAsset = "Assets/UI/Fonts/Pretendard-Bold SDF.asset";

        /// [2026-12-09 생성] Unity가 에셋을 디스크에 쓰기 직전에 부른다. 돌려준 경로만 쓰인다
        private static string[] OnWillSaveAssets(string[] paths)
        {
            return PrepareSave(paths, EditorApplication.isPlaying);
        }

        /// [2026-12-09 생성] 플레이 중이면 두 글꼴 에셋을 저장 목록에서 뺀다(그려지는 중인 글자를 비우지 않는다). 플레이 모드 밖이면 두 글꼴 에셋의 채워진 글자를 비운 뒤 목록 그대로 저장하게 한다
        public static string[] PrepareSave(string[] paths, bool playing)
        {
            if (playing)
            {
                return paths.Where(path => !IsGuarded(path)).ToArray();
            }

            foreach (var path in paths.Where(IsGuarded))
            {
                AssetDatabase.LoadAssetAtPath<FontAsset>(path).ClearFontAssetData(true);
            }

            return paths;
        }

        /// [2026-12-09 생성] 이 가드가 지키는 두 글꼴 에셋의 경로인가
        private static bool IsGuarded(string path)
        {
            return path == RegularFontAsset || path == BoldFontAsset;
        }
    }
}
