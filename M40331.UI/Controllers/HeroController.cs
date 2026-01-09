using M40331.Domain.Entities;
using M40331.UI.Models;
using M40331.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace M40331.UI.Controllers
{
    public class HeroController(IHeroService heroService, IPowerService powerService) : Controller
    {
        public async Task<IActionResult> Index(int? powerId)
        {


            var heroes = await heroService.GeteHeroListAsync();
            var powers = await powerService.GetPowerListAsync();

            if (!heroes.Success) return BadRequest(heroes);
            if (!powers.Success) return BadRequest(powers);

            var vm = new HeroIndexViewModel
            {
                Heroes = heroes.Data.Where(d => powerId == null || d.PowerId.Equals(powerId))?.ToList(),
                Powers = powers.Data,
                SelectedPowerId = powerId
            };

            return View(vm);
        }
    }
}
