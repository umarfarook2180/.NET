using Microsoft.AspNetCore.Mvc;

namespace MvcRoutingDynamicInteraction_net10.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
