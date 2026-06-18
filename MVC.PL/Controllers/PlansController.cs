using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.DAL.Date.DbContexts;
using MVC.DAL.Date.Models;
using MVC.DAL.Repositories.Classes;
using MVC.DAL.Repositories.Interfaces;

namespace MVC.Pl.Controllers
{
    public class PlansController : Controller
    {
        private readonly IGenericRepository<Plan> _repository;

        public PlansController(
            IGenericRepository<Plan> repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var plans =
                await _repository.GetAllAsync(  false, cancellationToken);

            return View(plans);
        }

        public async Task<IActionResult> Details(
            int id,
            CancellationToken cancellationToken)
        {
            var plan =
                await _repository.GetByIdAsync(
                    id,
                    cancellationToken);

            if (plan is null)
                return NotFound();

            return View(plan);
        }
    }
}