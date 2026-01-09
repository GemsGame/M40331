using System.Security.Claims;
using M40331.UI;
using M40331.UI.Data;
using M40331.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddSingleton<IEmailSender, NoOpEmailSender>();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;

}).AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.AddAuthorization(opt =>
{

    opt.AddPolicy("admin", p => p.RequireClaim(ClaimTypes.Role, "admin"));
});

//builder.Services.AddScoped<IPowerService, MemoryPowerService>();
//builder.Services.AddScoped<IHeroService, MemoryHeroService>();
builder.Services.AddHttpClient<IHeroService, ApiHeroService>(opt
=> opt.BaseAddress = new Uri("https://localhost:7002/api/heroes"));
builder.Services.AddHttpClient<IPowerService, ApiPowerService>(opt
=> opt.BaseAddress = new
Uri("https://localhost:7002/api/powers"));

builder.Services.AddDbContext<AppTempContext>(options => options.UseSqlServer("connectionString"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


await DbInit.SetupIdentityAdmin(app);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();


app.Run();
