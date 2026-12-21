using Microsoft.AspNetCore.Mvc;

namespace Web.JobTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy() => View();

        public IActionResult Error() => View();
    }
}
