using BlogV1.Context;
using BlogV1.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BlogDbContext>();
//Identity servislerini ekler
builder.Services.AddDbContext<BlogIdentityDbContext>(Options =>
{
    var configuration = builder.Configuration;
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    Options.UseSqlServer(connectionString);
});
//Admi giriþ yapmadýðýnda kullanýcýlarý otomatik olarak bir sayfaya yönlendirir .
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        });
builder.Services.AddIdentity<BlogIdentityUser, BlogIdentityRole>()
.AddEntityFrameworkStores<BlogIdentityDbContext>()
.AddDefaultTokenProviders();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection(); // HTTP isteklerini HTTPS'e yönlendirir.
app.UseStaticFiles();     // CSS, JavaScript, resim gibi statik dosyalarýn sunulmasýný saðlar.

app.UseRouting();         // Gelen URL'nin hangi Controller ve Action'a yönlendirileceðini belirler.

app.UseAuthentication();//kullanýcý kimkil doðrulama iþlemlerini yapar.
app.UseAuthorization();   // Kullanýcý kimlik doðrulama ve yetkilendirme iþlemlerini yapar.

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Blogs}/{action=Index}/{id?}");

app.Run();
