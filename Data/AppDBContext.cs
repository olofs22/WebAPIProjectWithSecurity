using Microsoft.EntityFrameworkCore;
using WebAPIProjectWithSecurity.Models;
namespace WebAPIProjectWithSecurity.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Item> Items { get; set; } //DbSet for Tournament model
        public AppDbContext(DbContextOptions<AppDbContext> options) //constructor for dependency injection
            : base(options)
        {

        }
    }
}
