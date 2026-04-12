using System;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public abstract class Hero : Character
    {

        protected int BaseMaxHealth { get; set; }
        protected int HealthPerLevel { get; set; }
        public int Level { get; private set; }
        public override int MaxHealth
        {
            get 
            { 
                return BaseMaxHealth + ((Level - 1) * HealthPerLevel);
            }
        }
        public HeroClass Typehero { get; set; }
        public Hero(string name, HeroClass typeHero, int level) : base(name)
        {
            Level = level;
            Typehero = typeHero;
            InitializeStats();
            ActualHealth = MaxHealth;

        }
        protected abstract void InitializeStats();
        public override string ToString()
        {
            return $"[{Typehero}] {Name} | Level: {Level} | HP: {ActualHealth}/{MaxHealth}";
        }
        public void LevelUp()
        {
            Level++;
            ActualHealth = MaxHealth;
        }
    }
}
