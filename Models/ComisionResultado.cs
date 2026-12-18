namespace ComisionesVentas_MVC.Models;

public sealed class ComisionResultado
{
    public Venta Venta { get; init; } = new();
    public Vendedor Vendedor { get; init; } = new();
    public Regla Regla { get; init; } = new();
    public decimal Comision => Math.Round(Venta.MontoVenta * Regla.PorcentajeComision / 100m, 2);
}
