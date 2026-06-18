using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Models
{
    public class MemberShip : BaseEntity
    {
        public Member Member { get; set; }
        public int MemberId { get; set; }

        public Plan Plan { get; set; } = default!;
        public int Planid { get; set; }

        public DateTime EndDate { get; set; }

        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";

        public bool IsActive => EndDate > DateTime.Now;
    }
}
