using Microsoft.AspNetCore.Mvc;

namespace ProjectTrackerPro.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("Error/404")]
        public IActionResult PageNotFound()
        {
            return View();
        }
    }
}