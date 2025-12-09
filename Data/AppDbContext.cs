using Microsoft.EntityFrameworkCore;
using RRHH.Demo.Api.Models;

namespace RRHH.Demo.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Colaborador> Colaboradores { get; set; }
        public DbSet<TipoColaborador> TiposColaboradores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Colaborador>()
                .ToTable("Colaboradores", "dbo");

            modelBuilder.Entity<TipoColaborador>()
                .ToTable("TiposColaboradores", "dbo");

            modelBuilder.Entity<Colaborador>()
                .HasOne<TipoColaborador>()
                .WithMany(t => t.Colaboradores)
                .HasForeignKey(c => c.TipoEmpleado);
        }
    }
}
