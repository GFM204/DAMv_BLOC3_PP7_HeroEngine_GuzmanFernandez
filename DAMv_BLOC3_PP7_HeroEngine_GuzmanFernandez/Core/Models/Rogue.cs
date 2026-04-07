using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using System;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Rogue : Hero
    {
        public int DamageMult { get; set; }
        public int HiddenBlades { get; set; }
        public Rogue(int damageMult, string name, int hiddenBlades) : base(name, HeroClass.Warrior)
        {
            DamageMult = damageMult;
            HiddenBlades = hiddenBlades;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Damage Multiplier: {DamageMult} |  Hidden Blades: {HiddenBlades}";
        }
    }
}
