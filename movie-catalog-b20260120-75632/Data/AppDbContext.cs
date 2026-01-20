using Microsoft.EntityFrameworkCore;
using movie_catalog_b20260120_75632.Models; // Add this using directive

namespace movie_catalog_b20260120_75632.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Movie> Movies =>  Set<Movie>();
    }
}
