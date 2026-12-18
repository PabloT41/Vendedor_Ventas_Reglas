using ComisionesVentas_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ComisionesVentas_MVC.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Vendedor> Vendedores => Set<Vendedor>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<Regla> Reglas => Set<Regla>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vendedor>().ToTable("Vendedor").HasKey(x => x.IdVendedor);
        modelBuilder.Entity<Venta>().ToTable("Ventas").HasKey(x => x.IdVenta);
        modelBuilder.Entity<Regla>().ToTable("Reglas").HasKey(x => x.IdRegla);
        modelBuilder.Entity<Venta>().Property(x => x.MontoVenta).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Regla>().Property(x => x.PorcentajeComision).HasColumnType("decimal(5,2)");
        modelBuilder.Entity<Regla>().Property(x => x.MontoMinimo).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Regla>().Property(x => x.MontoMaximo).HasColumnType("decimal(18,2)");
    }
}
