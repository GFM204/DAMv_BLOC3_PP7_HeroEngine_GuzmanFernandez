using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI;
using System;
using System.IO;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public abstract class Character
    {
        protected const int BaseInitiative = 2;
        public virtual int Initiative { get; }
        public string Name { get; set; } = "";
        public virtual int MaxHealth { get 
            {
                return 100;
            } 
        } 
        public virtual int AttackPower { get
            {
                return 10;
            } 
        }
        public int ActualHealth { get; set; }
        public bool IsDefeated { get
            {
                return ActualHealth == 0;
            }
        }
        public Character(string name)
        {
            Name = name;
            ActualHealth = MaxHealth;
        }

        public virtual void TakeDamage(int dmg)
        {
            ActualHealth = Math.Max(0, ActualHealth - dmg);
            File.AppendAllText(Tools.BattleLogFile, $" -> {dmg} dmg ");
            Console.Write($" -> {dmg} dmg ");
        }


        public virtual int Attack(Character objective)
        {
            int dmg = 0;
            if (!IsDefeated) 
            {
                File.AppendAllText(Tools.BattleLogFile, this is Hero ? "[HERO]  " : "[ENEMY]  ");
                File.AppendAllText(Tools.BattleLogFile, $"{Name} attacks > Physical > {objective.Name}");
                Console.Write(this is Hero ? "[HERO]  " : "[ENEMY]  ");
                Console.Write($"{Name} attacks > Physical > {objective.Name}");
                objective.TakeDamage(AttackPower);
                dmg = AttackPower;
            }
            return dmg;
        }
    }
}
