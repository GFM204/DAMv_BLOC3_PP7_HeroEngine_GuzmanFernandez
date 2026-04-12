using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.IO;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI
{
    public static class Tools
    {
        public static string BattleLogFile = "combat_log.txt";
        public class ListMethods
        {
            public static void CopyList(List<Enemy> original, List<Character> newList)
            {
                foreach (Character item in original)
                {
                    newList.Add(item);
                }
            }
            public static void CopyList(List<Hero> original, List<Character> newList)
            {
                foreach (Character item in original)
                {
                    newList.Add(item);
                }
            }
        }
        public static class Messages
        {
            public static string Separators = "=================================";
            public static void DisplaySeparators() => Console.WriteLine(Separators);
            public static string BattleRoundDisp(int round) => $"BATTLE LOG - Round {round}";
        }
        public static class Combat
        {
            public static bool IsCombatFinished(List<Hero> heroes, List<Enemy> enemies) => (heroes.Count == 0) || (enemies.Count == 0);
        }
    }
}
