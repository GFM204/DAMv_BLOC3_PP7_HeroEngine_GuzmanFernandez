using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Create
{
    public class CreateModel : PageModel
    {
        private readonly CombatEngine _engine;

        public CreateModel(CombatEngine engine)
        {
            _engine = engine;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string HeroClass { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            Hero newHero;
            if (HeroClass == "Mage")
                newHero = new Mage(Name, 1);
            else if (HeroClass == "Warrior")
                newHero = new Warrior(Name, 1);
            else
                newHero = new Rogue(Name, 2, 1);

            _engine.AddHero(newHero);

            return RedirectToPage("/Heroes/Index");
        }
    }
}
