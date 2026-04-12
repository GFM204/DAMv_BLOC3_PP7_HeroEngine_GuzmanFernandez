
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI
{
    public class Program
    {
        public static void Main()
        {
            int round = 0;
            Random random = new Random();
            CombatStats stats = new CombatStats();


            List<Hero> heroes = new List<Hero>();
            List<Enemy> enemies = new List<Enemy>();

            heroes.Add(new Mage("Albiol, the Great", 5));
            heroes.Add(new Warrior("Craker, the beast", "'For Bytecroft! My code compiles on the first try!'", 2));
            enemies.Add(new Enemy(EnemyType.MINION));
            enemies.Add(new Enemy(EnemyType.BOSS));


            List<Character> fighters = new List<Character>();
            Tools.ListMethods.CopyList(enemies, fighters);
            Tools.ListMethods.CopyList(heroes, fighters);
            //order by initiative
            fighters.Sort((a, b) => b.Initiative.CompareTo(a.Initiative));

            //init file
            File.WriteAllText(Tools.BattleLogFile, "=== NEW BATTLE ===\n");
            do
            {
                round++;
                
                //Write in txt
                File.AppendAllText(Tools.BattleLogFile, "=== BATTLE START ===\n");
                File.AppendAllText(Tools.BattleLogFile, Tools.Messages.Separators + "\n");
                File.AppendAllText(Tools.BattleLogFile, Tools.Messages.BattleRoundDisp(round) + "\n");
                File.AppendAllText(Tools.BattleLogFile, Tools.Messages.Separators + "\n");
                //show in Console
                Tools.Messages.DisplaySeparators();
                Console.WriteLine(Tools.Messages.BattleRoundDisp(round));
                Tools.Messages.DisplaySeparators();

                foreach (Character character in fighters)
                {
                    Character target = null;

                    if (character is Hero)
                    {
                        target = enemies[random.Next(enemies.Count)];
                    }
                    else if (character is Enemy)
                    {
                        target = heroes[random.Next(heroes.Count)];
                    }
                    

                    stats.RegisterDamage(character, character.Attack(target));

                    if (target.IsDefeated)
                    {
                        File.AppendAllText(Tools.BattleLogFile, "| DEFEATED\n");
                        Console.WriteLine("| DEFEATED");
                        if (target is Enemy)
                        {
                            stats.EnemyDied((Enemy)target, round);
                        }
                    }
                    else 
                    {
                        File.AppendAllText(Tools.BattleLogFile, "\n");
                        Console.WriteLine();
                    }
                        

                }
                enemies.RemoveAll(e => e.IsDefeated);
                heroes.RemoveAll(h => h.IsDefeated);
                fighters.RemoveAll(f => f.IsDefeated);
                File.AppendAllText(Tools.BattleLogFile, Tools.Messages.Separators + "\n");
                File.AppendAllText(Tools.BattleLogFile, $"Remaining enemies: {enemies.Count} | Heroes standing: {heroes.Count}\n");
                File.AppendAllText(Tools.BattleLogFile, Tools.Messages.Separators + "\n");
                Tools.Messages.DisplaySeparators();
                Console.WriteLine($"Remaining enemies: {enemies.Count} | Heroes standing: {heroes.Count}");
                Tools.Messages.DisplaySeparators();
            }
            while (!Tools.Combat.IsCombatFinished(heroes, enemies));
            stats.PrintSummary();
        }
    }
}