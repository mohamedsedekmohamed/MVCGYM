using Microsoft.AspNetCore.Mvc;

namespace MVC.Pl.Controllers
{
    public class SessionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
