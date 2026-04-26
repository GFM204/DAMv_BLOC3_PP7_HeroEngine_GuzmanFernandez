using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Combat
{
    public class CombatModel : PageModel
    {
        public CombatEngine Engine { get; }

        public CombatModel(CombatEngine engine)
        {
            Engine = engine;
        }

        public void OnGet()
        {
            if (Engine.Fighters.Count == 0) Engine.InitializeBattle();
        }

        public IActionResult OnPost()
        {
            Engine.NextStep();
            return Page();
        }
    }
}
