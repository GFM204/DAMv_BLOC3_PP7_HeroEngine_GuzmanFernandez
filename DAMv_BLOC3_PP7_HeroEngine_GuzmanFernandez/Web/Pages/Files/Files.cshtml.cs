using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Files
{
    public class FilesModel : PageModel
    {
        private readonly CombatEngine _engine;
        private readonly CombatStats _stats;

        public FilesModel(CombatEngine engine)
        {
            _engine = engine;
            _stats = new CombatStats();
        }

        [BindProperty]
        public IFormFile UploadedFile { get; set; }

        public void OnGet() { }

        // 1. (JSON)
        public IActionResult OnPostExportJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_engine.Heroes, options);
            return File(Encoding.UTF8.GetBytes(json), "application/json", "heroes_data.json");
        }

        // 2. (CSV)
        public IActionResult OnPostExportCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Stat,Value");
            csv.AppendLine($"Total Damage,{_stats.TotalDamageDealt}");

            var bestHero = _stats.GetMostEffectiveHero();
            csv.AppendLine($"Most Effective Hero,{(bestHero != null ? bestHero.Name : "N/A")}");

            var fastestEnemy = _stats.GetFastestKilledEnemy();
            csv.AppendLine($"Fastest Killed Enemy,{(fastestEnemy != null ? fastestEnemy.Name : "N/A")}");

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "combat_stats.csv");
        }

        // 3. (TXT)
        public IActionResult OnPostExportLog()
        {
            string logPath = "/combat_log.txt";
            if (System.IO.File.Exists(logPath))
            {
                return File(System.IO.File.ReadAllBytes(logPath), "text/plain", "combat_log.txt");
            }
            return Page();
        }

        // 4. (JSON)
        public async Task<IActionResult> OnPostImportAsync()
        {
            if (UploadedFile == null) return Page();

            using (var stream = UploadedFile.OpenReadStream())
            {
                var heroes = await JsonSerializer.DeserializeAsync<List<Hero>>(stream);
                if (heroes != null) _engine.Heroes.AddRange(heroes);
            }
            return RedirectToPage("/Heroes/Heroes");
        }
    }
}
