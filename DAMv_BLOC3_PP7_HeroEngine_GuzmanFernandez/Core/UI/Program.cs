using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.Security.Cryptography.X509Certificates;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI
{
    public class Program
    {
        public static void Main()
        {
            Mage mage1 = new Mage("alwin");
            Mage mage2 = new Mage("alwin", 50);

            Console.WriteLine(mage1);
            Console.WriteLine(mage2);
            mage1.UseAbility(mage1.Abilities[0]);
            Console.WriteLine(mage1);
            mage1.DisplayAbilities();
        }
    }
}