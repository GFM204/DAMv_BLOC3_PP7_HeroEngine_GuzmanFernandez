using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Heroes
{
    public class DetailModel : PageModel
    {
        private readonly CombatEngine _engine;
        public Hero CurrentHero { get; set; }

        public IActionResult OnGet(string name)
        {
            CurrentHero = _engine.Heroes.FirstOrDefault(h => h.Name == name);
            if (CurrentHero == null)
            {
                return RedirectToPage("/Heroes/Index");
            }

            return Page();
        }
    }
}
