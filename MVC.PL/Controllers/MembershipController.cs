using Microsoft.AspNetCore.Mvc;

namespace MVC.Pl.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
