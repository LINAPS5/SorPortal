using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;

var builder = WebApplication.CreateBuilder(args);

// อ่าน connection string จาก appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// สมัคร DbContext ให้กับ DI
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// 1) เปิดใช้ Cookie Authentication (เก็บสถานะ login)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(options =>
{
    IConfigurationSection googleAuthNSection =
        builder.Configuration.GetSection("Authentication:Google");

    options.ClientId = googleAuthNSection["ClientId"]!;
    options.ClientSecret = googleAuthNSection["ClientSecret"]!;

    // ถ้าต้องการ scope เพิ่มเติม เช่นเอา profile, email
    options.Scope.Add("profile");
    options.Scope.Add("email");
});

builder.Services.AddAuthorization(options =>
{
    // policy เดิมๆ ที่อาจมีอยู่แล้ว ...

    options.AddPolicy("AdminOrDevOnly", policy =>
        policy.RequireClaim("role_id", "6", "99"));
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
