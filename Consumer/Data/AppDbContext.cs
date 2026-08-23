using Consumer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetLiveStatus> AssetLiveStatuses { get; set; }
    }
}
