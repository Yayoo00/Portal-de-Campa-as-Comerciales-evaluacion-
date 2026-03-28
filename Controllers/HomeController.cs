using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalCampañas.Models;
using System.Linq;

namespace PortalCampañas.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string categoria, string estado)
    {
    var campanas = new List<Campana>
    {
        new Campana { Id=1, Nombre="Cyber Electro", Categoria="Electro", Estado="Vigente", Canal="Web", DescuentoPct=20, FechaInicio=DateTime.Now.AddDays(-5), FechaFin=DateTime.Now.AddDays(5), Descripcion="Electro" },
        new Campana { Id=2, Nombre="Hogar Feliz", Categoria="Hogar", Estado="Próxima", Canal="Tienda", DescuentoPct=15, FechaInicio=DateTime.Now.AddDays(3), FechaFin=DateTime.Now.AddDays(10), Descripcion="Hogar" },
        new Campana { Id=3, Nombre="Moda Flash", Categoria="Moda", Estado="Finalizada", Canal="App", DescuentoPct=30, FechaInicio=DateTime.Now.AddDays(-10), FechaFin=DateTime.Now.AddDays(-2), Descripcion="Moda" }
    };

    if (!string.IsNullOrEmpty(categoria))
        campanas = campanas.Where(c => c.Categoria == categoria).ToList();

    if (!string.IsNullOrEmpty(estado))
        campanas = campanas.Where(c => c.Estado == estado).ToList();

    return View(campanas);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
