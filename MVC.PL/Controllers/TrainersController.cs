using Microsoft.AspNetCore.Mvc;

namespace MVC.Pl.Controllers
{
    public class TrainersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
