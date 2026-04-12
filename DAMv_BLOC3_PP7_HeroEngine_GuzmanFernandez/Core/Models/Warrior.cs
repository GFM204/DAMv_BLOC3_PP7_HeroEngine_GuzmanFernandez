using System;
using System.IO;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Warrior : Hero
    {
        private const int BaseArmor = 15;
        public int Armor { get 
            {
                return BaseArmor + (Level * (5));
            } 
        }
        public string BattleCry { get; set; }
        public override int AttackPower { get
            {
                return (BaseAttackPower + (Level * 10));
            } 
        }
        public Warrior(string name, string battleCry, int level = 1) : base(name, HeroClass.Warrior, level)
        {
            BattleCry = battleCry;
        }
        protected override void InitializeStats()
        {
            BaseMaxHealth = 150;
            HealthPerLevel = 20;
        }
        public override string ToString()
        {
            return $"{base.ToString()} | Armor: {Armor}\n  Battle Cry: '{BattleCry}'";
        }
        public override void TakeDamage(int dmg)
        {
            dmg = Math.Max(0, dmg - Armor);
            base.TakeDamage(dmg);
        }
    }
}
