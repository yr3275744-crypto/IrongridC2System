using IrongridApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IrongridApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetLiveStatus> AssetLiveStatus { get; set; }
    }
}
