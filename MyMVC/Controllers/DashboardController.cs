using Microsoft.AspNetCore.Mvc;

namespace MyMVC.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Home()
        {
            return View();
        }
    }
}
