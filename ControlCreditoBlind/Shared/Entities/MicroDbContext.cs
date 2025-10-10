using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Entities
{
    public class MicroDbContext:DbContext
    {
        public DbSet<Establecimiento> Unidades { get; set; }

        public MicroDbContext(DbContextOptions<MicroDbContext> options):base(options)
        {
                
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Establecimiento>().HasIndex(u => u.Nombre).IsUnique();
        }

}
}
