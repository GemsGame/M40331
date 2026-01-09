using Microsoft.AspNetCore.Mvc;

namespace M40331.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
