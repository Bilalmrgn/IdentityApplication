using IdentityApplication.Web.EmailService;
using IdentityApplication.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Db connection
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection"));
});

builder.Services.AddIdentity<User, Role>(options =>
{
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);//5 dakika sonra tekrar dene şeklinde olur
    options.Lockout.MaxFailedAccessAttempts = 5;//5 kez üst üste yanlış girerse kitlenecek



}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();



//cookie ayarları
builder.Services.ConfigureApplicationCookie(opt =>
{
    //burada şunu belirticez: eğer kullanıcı üye olmadan sadece üyelerin olduğu sayfaya erişmek istiyorsa kullanıcıyı login sayfasına yönlendir
    opt.LoginPath = new PathString("Home/Login");

    //cookie ömrünü belirle
    var cookieBuilder = new CookieBuilder();
    cookieBuilder.Name = "ApplicationCookie";
    opt.Cookie = cookieBuilder;
    opt.ExpireTimeSpan = TimeSpan.FromMinutes(5); //cookie de 5 dakika tutulur
    opt.SlidingExpiration = true; // eğer kullanıcı siteye bir daha girerse örneğin 5 dk idi. bu bir kere daha girerse 5+5=10 dakika olur


});


builder.Services.Configure<DataProtectionTokenProviderOptions>(opt =>
{
    opt.TokenLifespan = TimeSpan.FromHours(5); //5 saatlik token süresi ekledik
});

builder.Services.AddScoped<IEmailService, EmailService>();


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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
