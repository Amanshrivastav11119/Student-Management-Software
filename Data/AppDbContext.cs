using Microsoft.EntityFrameworkCore;
using visual_softech_your_name_backend.Model;

namespace visual_softech_your_name_backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
