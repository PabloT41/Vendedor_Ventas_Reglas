using Microsoft.AspNetCore.Mvc;
using ComisionesVentas_MVC.Models;
using ComisionesVentas_MVC.Services;

namespace ComisionesVentas_MVC.Controllers;

public class HomeController : Controller
{
    private readonly CommissionService _service;

    public HomeController(CommissionService service) => _service = service;

    [HttpGet]
    public IActionResult Index(DateTime? fechaInicio, DateTime? fechaFin, int? idVendedor)
    {
        var inicio = fechaInicio?.Date ?? DateTime.Today.AddDays(-30);
        var fin = fechaFin?.Date ?? DateTime.Today;
        var model = new ComisionesViewModel { FechaInicio = inicio, FechaFin = fin, IdVendedor = idVendedor, Vendedores = _service.ObtenerVendedores() };
        if (inicio > fin)
        {
            model.Mensaje = "La fecha inicial no puede ser posterior a la fecha final.";
            return View(model);
        }
        model.Resultados = _service.Calcular(inicio, fin, idVendedor);
        if (!model.Resultados.Any()) model.Mensaje = "No existen ventas confirmadas para los filtros seleccionados.";
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
