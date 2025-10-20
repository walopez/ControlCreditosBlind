using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace WebAPI.backend.Data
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
