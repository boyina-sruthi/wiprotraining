using Microsoft.EntityFrameworkCore;
using Repository;
using Services; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 🔹 Add DbContext (SQL Server connection from appsettings.json)
builder.Services.AddDbContext<RepoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<BSwebApp.Data.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EntityConnection")));


// 🔹 Register Repositories & Services
builder.Services.AddScoped<IDept, Dept>();
builder.Services.AddScoped<IEmp, Emp>();
builder.Services.AddScoped<IDeptService, DeptService>();
builder.Services.AddScoped<IEmpService, EmpService>();
builder.Services.AddScoped(typeof(IRepoGeneric<>), typeof(RepoGeneric<>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
