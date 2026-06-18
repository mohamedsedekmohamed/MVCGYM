using MVC.BLL.Service.Interface;
using MVC.BLL.Viewmodel.MemberViewModel;
using MVC.DAL.Date.Models;
using MVC.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.BLL.Viewmodel.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;

        // نقوم بحقن الـ Repository داخل الـ Service
        public MemberService(IGenericRepository<Member> memberRepository)
        {
            _memberRepository = memberRepository;
        }





    
        Task<IEnumerable<MemberViewModel.MemberViewModel>> IMemberService.GetAllMemberAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(tracking: false, ct);

            return members.Select(m => new MemberViewModel.MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Gender = m.Gender.ToString(),
                Phone = m.Phone,
                Photo = m.Photo
            });
        }
    }
}
