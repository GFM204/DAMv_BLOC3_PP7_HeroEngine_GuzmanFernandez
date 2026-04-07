using System;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public abstract class Hero : Character
    {

        private const int InitialLevel = 1;
        public int Level { get; set; } = 1;
        public HeroClass Typehero { get; set; }
        //public List<Ability> Abilities { get; set; }
        public Hero(string name, HeroClass typeHero) :base (name)
        {
            Level = InitialLevel;
            ActualHealth = MaxHealth;
            Typehero = typeHero;
        }
        
        public override string ToString()
        {
            return $"[{Typehero}] {Name} | Level: {Level} | HP: {ActualHealth}/{MaxHealth}";
        }
        
    }
}
