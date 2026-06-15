using EparkAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EparkAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Esta línea le dice a .NET que busque o administre una tabla llamada "Users"
        public DbSet<User> Users { get; set; }
    }
}