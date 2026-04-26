using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI;
using System;
using System.IO;
using System.Text.Json.Serialization;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    [JsonDerivedType(typeof(Mage), typeDiscriminator: "mage")]
    [JsonDerivedType(typeof(Warrior), typeDiscriminator: "warrior")]
    [JsonDerivedType(typeof(Rogue), typeDiscriminator: "rogue")]
    public abstract class Hero : Character
    {

        protected int BaseAttackPower = 10;
        public override int Initiative { get 
            {
                return BaseInitiative + ((Level / 2) + (AttackPower / 4));
            } 
        }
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
            return $"[{Typehero}] {Name} | Level: {Level} | HP: {ActualHealth}/{MaxHealth} | Attack Power: {AttackPower}";
        }
        public override int Attack(Character objective)
        {
            int dmg = 0;
            if (objective is Enemy)
            {
                dmg = base.Attack(objective);
            }
            return dmg;
        }
        public void LevelUp()
        {
            Level++;
            ActualHealth = MaxHealth;
        }
    }
}
