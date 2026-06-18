using Microsoft.AspNetCore.Mvc;
using MVC.BLL.Service.Interface;
using MVC.DAL.Date.Models;
using MVC.DAL.Repositories.Interfaces;

namespace MVC.Pl.Controllers
{
    public class MembersController : Controller
    {
        //getall
        private readonly IMemberService _memberservice;

        public MembersController(IMemberService memberRepository)
        {
            _memberservice = memberRepository;
                }
        public   async Task<IActionResult> Index(CancellationToken ct)
        {
            var members= await _memberservice.GetAllMemberAsync(ct);
            return View(members);
        }
    }
}
