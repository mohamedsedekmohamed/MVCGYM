using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public HealthRecord HealthRecord { get; set; } = default!;
        public ICollection<MemberShip> MemberShips { get; set; } = default!;

        public ICollection<Booking> Bookings { get; set; } = default!;

    }
}
