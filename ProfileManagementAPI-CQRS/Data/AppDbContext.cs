using Microsoft.EntityFrameworkCore;
using ProfileManagementAPI_CQRS.Models;
using ProfileManagementAPI_CQRS.Models;

namespace ProfileManagementAPI_CQRS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}