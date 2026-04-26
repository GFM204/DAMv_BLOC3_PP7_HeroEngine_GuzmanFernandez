using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Data
{
    public class CsvStatsWriter
    {
        private readonly string _path = "combat_stats.csv";

        public void AppendCombatStats(CombatResult result)
        {
            string line = $"{result.Date:yyyy-MM-dd HH:mm:ss}," +
                          $"\"{result.HeroesNames}\"," +
                          $"\"{result.EnemiesNames}\"," +
                          $"{result.Outcome}," +
                          $"{result.TotalRounds}," +
                          $"{result.TotalDamage}," +
                          $"{result.MostEffectiveHero}";

            if (!File.Exists(_path))
            {
                File.WriteAllText(_path, "Date,Heroes,Enemies,Outcome,Rounds,Damage,BestHero" + Environment.NewLine);
            }

            File.AppendAllText(_path, line + Environment.NewLine);
        }

        public List<CombatResult> GetLastMatches(int count)
        {
            var results = new List<CombatResult>();
            if (!File.Exists(_path)) return results;

            var lines = File.ReadAllLines(_path).Skip(1).ToList();

            var lastLines = lines.Skip(Math.Max(0, lines.Count - count));

            foreach (var line in lastLines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 7)
                {
                    results.Add(new CombatResult
                    {
                        Date = DateTime.Parse(parts[0]),
                        HeroesNames = parts[1].Replace("\"", ""),
                        EnemiesNames = parts[2].Replace("\"", ""),
                        Outcome = parts[3],
                        TotalRounds = int.Parse(parts[4]),
                        TotalDamage = int.Parse(parts[5]),
                        MostEffectiveHero = parts[6]
                    });
                }
            }
            results.Reverse(); 
            return results;
        }
    }
}
