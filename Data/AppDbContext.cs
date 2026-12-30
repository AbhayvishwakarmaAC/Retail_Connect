using Microsoft.EntityFrameworkCore;
using RetailConnect.Models;

namespace RetailConnect.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Products> Products { get; set; }
    }
}
