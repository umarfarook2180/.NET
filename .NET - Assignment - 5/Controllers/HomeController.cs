
using Microsoft.AspNetCore.Mvc;

namespace ProjectTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "This app tracks ongoing software projects and demonstrates ASP.NET Core MVC.";
            return View();
        }
    }
}
