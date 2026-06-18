using Microsoft.AspNetCore.Mvc;

namespace MVC.Pl.Controllers
{
    public class ScheduleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
