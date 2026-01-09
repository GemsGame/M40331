using M40331.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace M40331.UI.Controllers
{
    public class PowerController(IPowerService powerService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var result = await powerService.GetPowerListAsync();

            if (!result.Success) { return BadRequest(result); };

            return View(result.Data);
        }
    }
}


