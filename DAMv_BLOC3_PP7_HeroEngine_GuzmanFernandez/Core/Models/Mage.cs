using System;
using System.Text.RegularExpressions;
using System.IO;

using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Mage : Hero
    {
        private const int BaseMana = 40;
        private const int ManaPerLevel = 15;
        public override int AttackPower { get
            {
                return BaseAttackPower +  (Level * 5)  ;
            }
        }
        public int ActualMana {  get; set; }

        public int MaxMana { get 
            {
                return BaseMana + (Level * ManaPerLevel);
            }
        }
        public int ArcaneLevel { get
            {
                return Math.Min(Math.Max(1, Level / 3), 4);
            }
        }
        public List<Ability> Abilities { get; set; }

        public Mage(string name, int level = 1) : base(name, HeroClass.Mage, level)
        {
            ActualMana = MaxMana;

            Abilities = new List<Ability>();
            Abilities.Add(new Ability("Thunder junction", AbilityQuality.COMMON, AbilityType.Attack));
            Abilities.Add(new Ability("Thunder heal", AbilityQuality.LEGENDARY, AbilityType.Healing));
        }
        public void DisplayAbilities()
        {
            Tools.Messages.DisplaySeparators();
            Console.WriteLine($"{Name.ToUpper()} ABILITY LOADOUT");
            Tools.Messages.DisplaySeparators();
            foreach (Ability ability in Abilities)
            {
                Console.WriteLine(ability);
            }
        }
        public override int Attack(Character objective)
        {
            int dmg = 0;
            if (!IsDefeated && (objective is Enemy))
            {
                Random random = new Random();
                Ability chosenAbility = Abilities[random.Next(Abilities.Count)];
                UseAbility(chosenAbility, objective);
            }
            else return 0;
            return dmg;


        }
        private bool IsManaEnough(Ability a)
        {
            return (a.ManaCost <= ActualMana);
        }
        public int UseAbility(Ability a, Character objective)
        {
            int dmg = 0;
            if (IsManaEnough(a))
            {
                dmg = a.ManaCost * 2;
                ActualMana = Math.Max(0, (ActualMana - a.ManaCost));
                File.AppendAllText(Tools.BattleLogFile, $"[HERO] {Name} attacks > {a.Name} > {objective.Name}");

                Console.Write($"[HERO] {Name} attacks > {a.Name} > {objective.Name}");
                objective.TakeDamage(dmg);
            }
            else
            {
                dmg = AttackPower;

                File.AppendAllText(Tools.BattleLogFile, $"{Name} have not enough mana > attack with fists > {objective.Name}");

                Console.Write($"{Name} have not enough mana > attack with fists > {objective.Name}");
                objective.TakeDamage(dmg);
            }
            return dmg;
        }
        protected override void InitializeStats()
        {
            BaseMaxHealth = 80;
            HealthPerLevel = 10;
        }
        public override string ToString() => $"{base.ToString()} | Mana: {ActualMana}/{MaxMana} | Arcane Level: {ArcaneLevel}";
    }
}
