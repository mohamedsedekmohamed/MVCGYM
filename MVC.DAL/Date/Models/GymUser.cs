using System;
using System.Collections.Generic;
using System.Text;
using MVC.DAL.Date.Models.Enum;
using MVC.DAL.Date.Models.ValueObject;

namespace MVC.DAL.Date.Models
{
    public abstract class GymUser : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    
    // Gender [Male - Female]
    public Gender Gender { get; set; }
    
    // Address [Building Number - City - Street]
    public Address Address { get; set; } = default!;
}
}
