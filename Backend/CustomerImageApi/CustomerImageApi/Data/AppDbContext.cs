using CustomerImageApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerImageApi.Data
{
    // Application database context using EF Core.
    // Holds Customers and their related images.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerImage> CustomerImages { get; set; }
    }
}
