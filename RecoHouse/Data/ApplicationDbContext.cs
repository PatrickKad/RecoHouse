using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecoHouse.Entities;

namespace RecoHouse.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Interested> Interesteds { get; set; }
        public DbSet<ProductSale> ProductSales { get; set; }
        public DbSet<GetInTouch> GetInTouches { get; set; }
    }
}