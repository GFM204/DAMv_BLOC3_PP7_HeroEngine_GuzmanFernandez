using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Data;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat
{
    public class CombatEngine
    {
        private readonly HeroRepository _repository;
        public CombatEngine(HeroRepository repository)
        {
            _repository = repository;
            Stats = new CombatStats();
            Fighters = new List<Character>();
            Enemies = new List<Enemy>();

            Heroes = _repository.LoadAll().ToList();
        }
        public bool IsGameOver { get; set; } = false;

        public List<Hero> Heroes { get; set; } = new();
        public List<Enemy> Enemies { get; set; } = new();
        public List<Character> Fighters { get; set; } = new();

        public int Round { get; set; } = 0;
        public CombatStats Stats { get; set; }


        public List<string> Log { get; set; } = new();
        public void AddHero(Hero newHero)
        {
            Heroes.Add(newHero);
            Fighters.Add(newHero);
            Fighters.Sort((a, b) => b.Initiative.CompareTo(a.Initiative));
            _repository.Add(newHero);
        }
        public void InitializeBattle()
        {
            Enemies.Add(new Enemy(EnemyType.MINION));
            Enemies.Add(new Enemy(EnemyType.BOSS));

            Fighters.Clear();
            Fighters.AddRange(Heroes);
            Fighters.AddRange(Enemies);
            Fighters.Sort((a, b) => b.Initiative.CompareTo(a.Initiative));
        }

        public void NextStep()
        {
            if (!IsGameOver)
            {
                Round++;
                Random random = new();

                List<Character> currentFighters = new List<Character>(Fighters);

                foreach (var character in currentFighters)
                {
                    if (!character.IsDefeated && Heroes.Count > 0 && Enemies.Count > 0)
                    {
                        Character? target = null;

                        if (character is Hero)
                        {
                            target = Enemies[random.Next(Enemies.Count)];
                        }
                        else if (character is Enemy)
                        {
                            target = Heroes[random.Next(Heroes.Count)];
                        }

                        if (target != null)
                        {
                            int damage = character.Attack(target);
                            Log.Add($"{character.Name} attacks {target.Name} dealing {damage} damage.");

                            if (target.IsDefeated)
                            {
                                Log.Add($"{target.Name} has been defeated");
                                Enemies.RemoveAll(e => e.IsDefeated);
                                Heroes.RemoveAll(h => h.IsDefeated);
                                Fighters.RemoveAll(f => f.IsDefeated);
                            }
                        }
                    }
                }
                if (Heroes.Count == 0 || Enemies.Count == 0)
                {
                    IsGameOver = true;
                }
            }
        }
    }
}
