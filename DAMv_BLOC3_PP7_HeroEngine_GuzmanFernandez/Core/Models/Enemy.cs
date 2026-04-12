using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Enums;
using System;
using System.IO;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public class Enemy : Character
    {
        private const int BaseEnemiesPower = 15;
        private const int BaseEnemiesHealth = 30;
        public override int Initiative { get 
            {
                return BaseInitiative + ((int)_EnemyType + 2);
            } 
        }
        public EnemyType _EnemyType { get; set; }
        public override int MaxHealth { get 
            { 
                return BaseEnemiesHealth + ((int)_EnemyType * 35);
            }
        } 
        public override int AttackPower { get 
            {
                return BaseEnemiesPower + ((int)_EnemyType * 20);
            }
        }
        public Enemy(EnemyType enemyType) : base(enemyType.ToString())
        {
            _EnemyType = enemyType;
            ActualHealth = MaxHealth;
        }
        public override int Attack(Character objective)
        {
            int dmg = 0;
            if (objective is Hero) 
            {
                dmg = base.Attack(objective);
            }
            return dmg;
        }
        public override string ToString()
        {
            return $"{Name}  Enemy Type:{_EnemyType} | Attack Power: {AttackPower} | Health: {ActualHealth}/{MaxHealth}";
        }
    }
}
