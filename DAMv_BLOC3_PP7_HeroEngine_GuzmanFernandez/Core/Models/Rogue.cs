using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using System;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Rogue : Hero
    {
        public int DamageMult { get; set; }
        public int HiddenBlades { get; set; }
        
        public Rogue(int damageMult, string name, int hiddenBlades, int level = 1) : base(name, HeroClass.Warrior, level)
        {
            DamageMult = damageMult;
            HiddenBlades = hiddenBlades;
        }
        protected override void InitializeStats()
        {
            BaseMaxHealth = 110;
            HealthPerLevel = 15;
        }
        public override string ToString()
        {
            return $"{base.ToString()} | Damage Multiplier: {DamageMult} |  Hidden Blades: {HiddenBlades}";
        }
    }
}
