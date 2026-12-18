namespace ComisionesVentas_MVC.Models;

public sealed class Vendedor
{
    public int IdVendedor { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
