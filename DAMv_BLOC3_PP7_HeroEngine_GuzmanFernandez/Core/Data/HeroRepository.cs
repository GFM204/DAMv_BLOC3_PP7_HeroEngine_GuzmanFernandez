using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using System.Text.Json;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Data
{
    public class HeroRepository
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public HeroRepository(string filePath = "heroes.json")
        {
            _filePath = filePath;
            // Configurem perquè pugui identificar correctament les classes filles (Mage, Warrior, Rogue)
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public IEnumerable<Hero> LoadAll()
        {
            if (!File.Exists(_filePath)) return new List<Hero>();

            try
            {
                string json = File.ReadAllText(_filePath);
                // Nota: Per a una deserialització polimòrfica perfecta amb System.Text.Json 
                // en versions antigues es requereix un Converter, o fer-ho per tipus.
                return JsonSerializer.Deserialize<List<Hero>>(json, _options) ?? new List<Hero>();
            }
            catch
            {
                return new List<Hero>();
            }
        }

        public void SaveAll(IEnumerable<Hero> heroes)
        {
            string json = JsonSerializer.Serialize(heroes, _options);
            File.WriteAllText(_filePath, json);
        }

        public void Add(Hero hero)
        {
            List<Hero> currentHeroes = LoadAll().ToList();

            currentHeroes.Add(hero);

            SaveAll(currentHeroes);
        }

        public void Delete(string name)
        {
            var all = LoadAll().ToList();
            all.RemoveAll(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            SaveAll(all);
        }
    }
}
