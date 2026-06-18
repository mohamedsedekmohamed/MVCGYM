using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Models
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; } = default!;

        public ICollection<Session> Sessions { get; set; } =default!;
    }
}
