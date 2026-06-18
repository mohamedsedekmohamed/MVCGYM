using MVC.DAL.Date.Models.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Models
{
    public class Trainer : GymUser
    {
        public Specialty Specialty { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
