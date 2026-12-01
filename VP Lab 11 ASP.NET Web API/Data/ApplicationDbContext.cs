using Microsoft.EntityFrameworkCore;
using VP_lab_11_MVP_WEB_API.Models;

namespace VP_lab_11_MVP_WEB_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}