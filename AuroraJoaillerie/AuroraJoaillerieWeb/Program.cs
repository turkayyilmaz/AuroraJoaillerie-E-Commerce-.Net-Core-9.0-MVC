using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Models;
using AuroraJoaillerieWeb.Repositories.Abstract;
using AuroraJoaillerieWeb.Repositories.Concrete;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>
        (options => 
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllersWithViews();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<Cart>(sessionCart => SessionCart.GetCart(sessionCart));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapAreaControllerRoute(name:"Admin", areaName:"Admin", pattern:"Admin/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "product_root",
    pattern: "product",
    defaults: new { controller = "Product", action = "Index" });
//sadece ürün detayý için
app.MapControllerRoute("product_details", "{name}", new {controller="home", action="details"});
//kategori için
app.MapControllerRoute("products_in_category", "product/{category?}", new { controller = "product", action = "index" });
//bu default route her zaman en sona yazýlmalý
app.MapControllerRoute(name: "default", pattern: "{controller=home}/{action=index}/{id?}");
app.MapRazorPages();
app.Run();
