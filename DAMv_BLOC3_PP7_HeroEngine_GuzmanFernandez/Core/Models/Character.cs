using System;


namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models
{
    public abstract class Character
    {
        public string Name { get; set; } = "";
        public virtual int MaxHealth { get 
            {
                return 100;
            } 
        } 
        public int ActualHealth { get; set; }
        public bool IsDefeated { get; set; } = false;
        public Character(string name)
        {
            Name = name;
            ActualHealth = MaxHealth;
        }

        /// <summary>
        /// Checks if actual health is equal to 0 
        /// </summary>
        /// <returns>If equal to 0 -> true, if not  -> false</returns>
        public bool IsDefetedCharachter() => ActualHealth == 0;


        public virtual void TakeDamage(int dmg)
        {
            ActualHealth = Math.Max(0, ActualHealth - dmg);
        }


        public virtual void Attack(Character objective)
        {
            if (IsDefeated) Console.WriteLine($"{Name} can't attack");

            else  Console.WriteLine($"{Name} is attacking to {objective.Name}");
        }

        /*
        public virtual int CalculateDamage()
        {
            
        }
        */
    }
}
