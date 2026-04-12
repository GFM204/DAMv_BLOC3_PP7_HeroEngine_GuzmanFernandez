using System;
using System.Text.RegularExpressions;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Mage : Hero
    {
        private const int BaseMana = 40;
        private const int ManaPerLevel = 15;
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
            Utils.Messages.DisplaySeparators();
            Console.WriteLine($"{Name.ToUpper()} ABILITY LOADOUT");
            Utils.Messages.DisplaySeparators();
            foreach (Ability ability in Abilities)
            {
                Console.WriteLine(ability);
            }
        }
        private bool IsManaEnough(Ability a)
        {
            return (a.ManaCost <= ActualMana);
        }
        public void UseAbility(Ability a)
        {
            if (IsManaEnough(a))
            {
                ActualMana = Math.Max(0, (ActualMana - a.ManaCost));
                Console.WriteLine($"{Name} used {a.Name} [{a._AbilityQuality}] ...");
            }
            else
            {
                Console.WriteLine("You have not enough mana");
            }
        }
        protected override void InitializeStats()
        {
            BaseMaxHealth = 80;
            HealthPerLevel = 10;
        }
        public override string ToString() => $"{base.ToString()} | Mana: {ActualMana}/{MaxMana} | Arcane Level: {ArcaneLevel}";
    }
}
