namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat
{
    public class CombatResult
    {
        public DateTime Date { get; set; } = DateTime.Now;
        public string HeroesNames { get; set; }
        public string EnemiesNames { get; set; }
        public string Outcome { get; set; } 
        public int TotalRounds { get; set; }
        public int TotalDamage { get; set; }
        public string MostEffectiveHero { get; set; }
    }
}
