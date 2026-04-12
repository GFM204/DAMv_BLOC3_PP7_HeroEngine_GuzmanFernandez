using System;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Ability
    {
        private int BaseManaCost = 20;
        public string Name { get; set; }
        public int ManaCost { get 
            {
                return BaseManaCost + ((int)_AbilityQuality * 20);
            } }
        public AbilityQuality _AbilityQuality { get; set; }
        public AbilityType _AbilityType { get; set; }
        public Ability(string name, AbilityQuality abilityQuality, AbilityType abilityType) 
        {
            Name = name;
            _AbilityQuality = abilityQuality;
            _AbilityType = abilityType;
        }
        public override string ToString()
        {
            return $"  [{_AbilityQuality}]   {Name}  | Type: {_AbilityType} | Cost: {ManaCost} mana";
        }
    }
}
