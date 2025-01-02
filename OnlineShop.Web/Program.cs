using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.Service;
using OnlineShop.Utility.EmailSender;
using OnlineShop.Web.Identity;
using Parbad.Builder;
using Parbad.Gateway.ParbadVirtual;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
            );
    });

builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = $"/Identity/Account/Login";
    option.LogoutPath = $"/Identity/Account/Logout";
    option.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});
builder.Services.AddParbad().ConfigureGateways(gateway =>
{
    gateway.AddParbadVirtual();
}).ConfigureStorage(storage =>
{
    storage.UseMemoryCache();
});

//Services
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<ICategoryRepository, CategoryServices>();
builder.Services.AddScoped<IAddressRepository, AddressServices>();
builder.Services.AddScoped<ICartItemsRepository, CartItemsServices>();
builder.Services.AddScoped<ICartsRepository, CartsServices>();
builder.Services.AddScoped<IOrderItemsRepository, OrderItemsServices>();
builder.Services.AddScoped<IOrderRepository, OrdersServices>();
builder.Services.AddScoped<IProductRepository, ProductServices>();
builder.Services.AddScoped<IProductImagesRepository, ProductImagesServices>();
builder.Services.AddScoped<IProductStockRepository, ProductStockServices>();
builder.Services.AddScoped<IProductVariantRepository, ProductVariantServices>();
builder.Services.AddScoped<ITransactionRepository, TransactionsServices>();
builder.Services.AddScoped<IUserWalletsRepository, UserWalletsServices>();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddHostedService<RoleSeeder>();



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

app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{area=Main}/{controller=Home}/{action=Index}/{id?}");

app.Run();
