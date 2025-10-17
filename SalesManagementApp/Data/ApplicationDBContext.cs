using Microsoft.EntityFrameworkCore;

namespace SalesManagementApp.Data
{
    using SalesManagementApp.Models;
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) :base(options) 
        {
        }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Productos> Productos { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<DetalleVentas> DetalleVentas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Productos>().Property(d => d.Precio).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Ventas>().Property(d => d.Total).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<DetalleVentas>().Property(d => d.SubTotal).HasColumnType("decimal(18,2)");
        }

    }
}
