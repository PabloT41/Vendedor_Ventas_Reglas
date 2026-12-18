namespace ComisionesVentas_MVC.Models;

public sealed class Regla
{
    public int IdRegla { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal MontoMinimo { get; set; }
    public decimal MontoMaximo { get; set; }
    public decimal PorcentajeComision { get; set; }
    public bool Activa { get; set; } = true;
}
