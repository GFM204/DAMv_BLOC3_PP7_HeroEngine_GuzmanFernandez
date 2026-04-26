using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using System;
using System.IO;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Rogue : Hero
    {
        public int DamageMult { get
            {
                return Math.Max(1, Level / 3);
            }
        }
        public int HiddenBlades { get; set; }
        public override int AttackPower { get
            {
                return (BaseAttackPower + (Level * (HiddenBlades / 2))* DamageMult);
            } 
        }
        public Rogue(string name, int hiddenBlades = 3, int level = 1) : base(name, HeroClass.Rogue, level)
        {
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
