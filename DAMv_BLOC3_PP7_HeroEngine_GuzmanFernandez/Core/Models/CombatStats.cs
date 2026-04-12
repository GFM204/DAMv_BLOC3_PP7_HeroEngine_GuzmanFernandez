using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class CombatStats
    {
        public int TotalDamageDealt { get; private set; }

        private Dictionary<Hero, int> heroDamage = new Dictionary<Hero, int>();

        private Dictionary<Enemy, int> enemyRoundsAlive = new Dictionary<Enemy, int>();
        public void RegisterDamage(Character attacker, int damage)
        {
            TotalDamageDealt += damage;

            if (attacker is Hero hero)
            {
                if (!heroDamage.ContainsKey(hero))
                    heroDamage[hero] = 0;

                heroDamage[hero] += damage;
            }
        }
        public void EnemyDied(Enemy enemy, int roundsAlive)
        {
            enemyRoundsAlive[enemy] = roundsAlive;
        }
        public Hero GetMostEffectiveHero()
        {
            if (heroDamage.Count == 0)
                return null;

            return heroDamage
                .OrderByDescending(x => x.Value)
                .First()
                .Key; //Returns the Hero
        }

        public Enemy GetFastestKilledEnemy()
        {
            if (enemyRoundsAlive.Count == 0)
                return null;

            return enemyRoundsAlive
                .OrderBy(x => x.Value)
                .First()
                .Key; //Returns the Enemy   
        }

        public void PrintSummary()
        {
            Console.WriteLine("=== COMBAT SUMMARY ===");
            Console.WriteLine($"Total damage: {TotalDamageDealt}");

            Hero bestHero = GetMostEffectiveHero();
            if (bestHero != null)
                Console.WriteLine($"Most effective hero: {bestHero}");

            Enemy fastestEnemy = GetFastestKilledEnemy();
            if (fastestEnemy != null)
                Console.WriteLine($"Fastest killed enemy: {fastestEnemy}");
        }
    }
}