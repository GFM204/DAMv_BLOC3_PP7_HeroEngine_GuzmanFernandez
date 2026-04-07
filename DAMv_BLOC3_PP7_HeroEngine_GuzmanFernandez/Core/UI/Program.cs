using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System;
using System.Security.Cryptography.X509Certificates;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.UI
{
    public class Program
    {
        public static void Main()
        {
            Warrior warrior1 = new Warrior(15, "Dark the Urge", "For Bytecroft! My code compiles on the first try!");

            Console.WriteLine(warrior1.ToString());

            Mage mage1 = new Mage(200, "Arfe the magician", 1);
            Console.WriteLine(mage1.ToString());

            Rogue rogue1 = new Rogue(2, "algo the algo", 2);
            Console.WriteLine(rogue1.ToString());
        }
    }
}