namespace ComisionesVentas_MVC.Models;

public sealed class Venta
{
    public int IdVenta { get; set; }
    public int IdVendedor { get; set; }
    public DateTime FechaVenta { get; set; }
    public decimal MontoVenta { get; set; }
    public string Producto { get; set; } = string.Empty;
    public string Estado { get; set; } = "Confirmada";
}
