using ComisionesVentas_MVC.Models;
using ComisionesVentas_MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace ComisionesVentas_MVC.Services;

public sealed class CommissionService
{
    private readonly string? _connectionString;

    public CommissionService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    private readonly List<Vendedor> _vendedores =
    [
        new() { IdVendedor = 1, NombreCompleto = "Ana López", Correo = "ana@empresa.test" },
        new() { IdVendedor = 2, NombreCompleto = "Bruno Torres", Correo = "bruno@empresa.test" },
        new() { IdVendedor = 3, NombreCompleto = "Carla Méndez", Correo = "carla@empresa.test" }
    ];

    private readonly List<Regla> _reglas =
    [
        new() { IdRegla = 1, Nombre = "Ventas estándar", MontoMinimo = 0, MontoMaximo = 999.99m, PorcentajeComision = 3 },
        new() { IdRegla = 2, Nombre = "Ventas preferentes", MontoMinimo = 1000, MontoMaximo = 4999.99m, PorcentajeComision = 5 },
        new() { IdRegla = 3, Nombre = "Ventas premium", MontoMinimo = 5000, MontoMaximo = decimal.MaxValue, PorcentajeComision = 8 }
    ];

    private readonly List<Venta> _ventas =
    [
        new() { IdVenta = 1, IdVendedor = 1, FechaVenta = new DateTime(2026, 12, 1), MontoVenta = 800, Producto = "Plan Básico" },
        new() { IdVenta = 2, IdVendedor = 1, FechaVenta = new DateTime(2026, 12, 4), MontoVenta = 1250, Producto = "Plan Profesional" },
        new() { IdVenta = 3, IdVendedor = 2, FechaVenta = new DateTime(2026, 12, 7), MontoVenta = 5800, Producto = "Plan Corporativo" },
        new() { IdVenta = 4, IdVendedor = 2, FechaVenta = new DateTime(2026, 12, 10), MontoVenta = 420, Producto = "Soporte adicional" },
        new() { IdVenta = 5, IdVendedor = 3, FechaVenta = new DateTime(2026, 12, 12), MontoVenta = 2300, Producto = "Plan Profesional" },
        new() { IdVenta = 6, IdVendedor = 3, FechaVenta = new DateTime(2026, 12, 15), MontoVenta = 6700, Producto = "Plan Corporativo" }
    ];

    public IReadOnlyList<Vendedor> ObtenerVendedores() => _vendedores;

    public IReadOnlyList<ComisionResultado> Calcular(DateTime inicio, DateTime fin, int? idVendedor)
    {
        if (!string.IsNullOrWhiteSpace(_connectionString))
        {
            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(_connectionString).Options;
                using var db = new AppDbContext(options);
                var ventasDb = db.Ventas.AsNoTracking().Where(v => v.FechaVenta >= inicio.Date && v.FechaVenta <= fin.Date &&
                    (!idVendedor.HasValue || v.IdVendedor == idVendedor.Value) && v.Estado == "Confirmada").ToList();
                var vendedoresDb = db.Vendedores.AsNoTracking().ToList();
                var reglasDb = db.Reglas.AsNoTracking().Where(r => r.Activa).ToList();
                return ventasDb.Select(v => new ComisionResultado
                {
                    Venta = v,
                    Vendedor = vendedoresDb.Single(x => x.IdVendedor == v.IdVendedor),
                    Regla = reglasDb.Single(r => v.MontoVenta >= r.MontoMinimo && v.MontoVenta <= r.MontoMaximo)
                }).ToList();
            }
            catch
            {
                // La demo continúa con los datos semilla si SQL Server no está disponible.
            }
        }

        var finInclusivo = fin.Date.AddDays(1).AddTicks(-1);
        var ventas = _ventas.Where(v => v.FechaVenta >= inicio.Date && v.FechaVenta <= finInclusivo &&
            (!idVendedor.HasValue || v.IdVendedor == idVendedor.Value) && v.Estado == "Confirmada");

        return ventas.Select(v =>
        {
            var vendedor = _vendedores.Single(x => x.IdVendedor == v.IdVendedor);
            var regla = _reglas.Single(r => r.Activa && v.MontoVenta >= r.MontoMinimo && v.MontoVenta <= r.MontoMaximo);
            return new ComisionResultado { Venta = v, Vendedor = vendedor, Regla = regla };
        }).ToList();
    }
}
