using System;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Warrior : Hero
    {
        public int Armor { get; set; }
        public string BattleCry { get; set; }
        public Warrior(int armor, string name, string battleCry) : base(name, HeroClass.Warrior) 
        {
            Armor = armor;
            BattleCry = battleCry;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Armor: {Armor}\n  Battle Cry: '{BattleCry}'";
        }
    }
}
