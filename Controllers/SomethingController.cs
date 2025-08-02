using Microsoft.AspNetCore.Mvc;

namespace Matiga_PRELIM_A3.Controllers
{
    public class SomethingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
