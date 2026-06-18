using Microsoft.EntityFrameworkCore;
using MVC.BLL.Service.Classes;
using MVC.BLL.Service.Interface;
using MVC.DAL.Date.DbContexts;
using MVC.DAL.Repositories.Classes;
using MVC.DAL.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext (EF Core)
builder.Services.AddDbContext<DBGYMContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IMemberService,MemberService>();

//builder.Services.AddScoped<IPlanRepository, PlanRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); // مهم لو عندك CSS/JS/Images

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();