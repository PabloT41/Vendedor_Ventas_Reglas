namespace ComisionesVentas_MVC.Models;

public sealed class ComisionesViewModel
{
    public DateTime FechaInicio { get; set; } = DateTime.Today.AddDays(-30);
    public DateTime FechaFin { get; set; } = DateTime.Today;
    public int? IdVendedor { get; set; }
    public IReadOnlyList<Vendedor> Vendedores { get; set; } = [];
    public IReadOnlyList<ComisionResultado> Resultados { get; set; } = [];
    public string? Mensaje { get; set; }
    public decimal TotalVentas => Resultados.Sum(x => x.Venta.MontoVenta);
    public decimal TotalComisiones => Resultados.Sum(x => x.Comision);
}
