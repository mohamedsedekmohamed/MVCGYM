using MVC.BLL.Viewmodel.MemberViewModel;
using MVC.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.BLL.Service.Interface
{
     public interface  IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
    }
}
