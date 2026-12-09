using System;
using AntEaterWar.Dice;

namespace AntEaterWar.Tests
{
    /// [2026-12-09 생성] 테스트에서 주사위 면을 글자로 적는다. 눈은 "12344", 문양은 L(핥기)·S(할퀴기)·H(박치기)로 "LLSHL"처럼 쓴다
    public static class TestFaces
    {
        /// [2026-12-09 생성] 눈과 문양의 글자로 면 배열을 만든다
        public static DieFace[] Of(string pips, string affinities)
        {
            if (pips.Length != affinities.Length)
            {
                throw new ArgumentException("눈과 문양의 글자 수가 다르다");
            }

            var faces = new DieFace[pips.Length];
            for (var i = 0; i < faces.Length; i++)
            {
                faces[i] = new DieFace(pips[i] - '0', AffinityOf(affinities[i]));
            }

            return faces;
        }

        /// [2026-12-09 생성] 눈과 문양의 가중치가 모두 1일 때 이 면들이 나오게 하는 난수열. 주사위마다 눈, 문양 순이고, 계열을 뽑는 값은 tail로 붙인다
        public static int[] Draws(string pips, string affinities, params int[] tail)
        {
            var faces = Of(pips, affinities);
            var draws = new int[faces.Length * 2 + tail.Length];
            for (var i = 0; i < faces.Length; i++)
            {
                draws[i * 2] = faces[i].Pips - 1;
                draws[i * 2 + 1] = (int)faces[i].Affinity;
            }

            tail.CopyTo(draws, faces.Length * 2);
            return draws;
        }

        /// [2026-12-09 생성] L·S·H 글자를 문양으로 바꾼다
        public static Affinity AffinityOf(char letter)
        {
            switch (letter)
            {
                case 'L':
                    return Affinity.Lick;
                case 'S':
                    return Affinity.Scratch;
                case 'H':
                    return Affinity.Headbutt;
                default:
                    throw new ArgumentException($"모르는 문양 글자다: {letter}");
            }
        }
    }
}
