using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Models.ValueObject
{
    [Owned]

    public class Address
    {
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public int BuildingNumber { get; set; }
    }
}
