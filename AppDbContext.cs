using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Models;

namespace OnlineMarketplace
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<OrderedProduct> OrderedProducts { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 1200,
                    InStock = 50,
                    IsAvailable = true
                },

                new Product
                {
                    Id = 2,
                    Name = "iPhone 17 Pro",
                    Price = 700,
                    InStock = 70,
                    IsAvailable = true
                },

                new Product
                {
                    Id = 3,
                    Name = "MacBook Neo",
                    Price = 600,
                    InStock= 60,
                    IsAvailable= true
                },

                new Product
                {
                    Id = 4,
                    Name = "PlayStation 5",
                    Price = 400,
                    InStock = 150,
                    IsAvailable = true
                }
            );
        }
    }
}
