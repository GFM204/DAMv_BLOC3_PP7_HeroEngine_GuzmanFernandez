using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Web.Pages.Heroes
{
    public class HeroesModel : PageModel
    {
        private readonly CombatEngine _engine;

        public HeroesModel(CombatEngine engine)
        {
            _engine = engine;
        }

        public List<Hero> HeroList { get; set; }

        public void OnGet()
        {
            HeroList = _engine.Heroes;
        }
    }
}
