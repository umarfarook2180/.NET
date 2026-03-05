
using Microsoft.AspNetCore.Mvc;

namespace StudentCourseApp_MVC_net10.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
