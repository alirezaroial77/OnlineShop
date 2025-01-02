using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.DataLayer.Context
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Product_Variant> Product_Varients { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Order_Items> OrderItems { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<UserWallet> UserWallets { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Carts> Carts { get; set; }
        public DbSet<Cart_items> CartItems { get; set; }

    }
}
