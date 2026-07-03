using BLL.Services;
using DAL.EF;
using DAL.Repos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Session setup
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Database
builder.Services.AddDbContext<LawFirmContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConn")));

// Repos
builder.Services.AddScoped<AdminRepo>();
builder.Services.AddScoped<LawyerRepo>();
builder.Services.AddScoped<CustomerRepo>();
builder.Services.AddScoped<BookingRepo>();

// Services
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<LawyerService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<BookingService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();        // ✅ must be before UseAuthorization
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();