using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages
{
    public class IndexModel : PageModel
    {
        public CombatEngine Engine { get; }

        public IndexModel(CombatEngine engine)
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
