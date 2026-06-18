using Microsoft.EntityFrameworkCore;
using System.Reflection;
using MVC.DAL.Date.Models;

namespace MVC.DAL.Date.DbContexts
{
    public class DBGYMContext : DbContext
    {
       

        public DBGYMContext(DbContextOptions<DBGYMContext> options)
           : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<Plan>(new PlanConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        public DbSet<Plan> Plans { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<HealthRecord> HealthRecords { get; set; }










    }
}
