using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Heroes
{
    public class CreateModel : PageModel
    {
        private readonly CombatEngine _engine;

        public CreateModel(CombatEngine engine)
        {
            _engine = engine;
        }

        [BindProperty]
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Class is required")]
        public string SelectedClass { get; set; }
        public void OnGet() { }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            Hero newHero;
            if (SelectedClass == "Mage")
                newHero = new Mage(Name, 1);
            else if (SelectedClass == "Warrior")
                newHero = new Warrior(Name, 1);
            else
                newHero = new Rogue(Name, 2, 1);

            _engine.AddHero(newHero);

            return RedirectToPage("/Heroes/Heroes");
        }
    }
}
