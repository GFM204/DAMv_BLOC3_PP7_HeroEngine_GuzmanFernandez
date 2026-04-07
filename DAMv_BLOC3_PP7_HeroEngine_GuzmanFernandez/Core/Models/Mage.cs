using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using System;



namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Mage : Hero
    {
        public int Mana { get; set; }
        public int ArcaneLevel { get; set; }
        public Mage(int mana, string name, int arcaneLevel) : base(name, HeroClass.Mage)
        {
            Mana = mana;
            ArcaneLevel = arcaneLevel;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Mana: {Mana} | Arcane Level: {ArcaneLevel}";
        }
    }
}
