using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using PortalCampañas.Models;

namespace PortalCampañas.Controllers
{
    public class CampanasController : Controller
    {
        public IActionResult Index(string categoria, string estado)
        {
            var campanas = new List<Campana>
            {
                new Campana { Id = 1, Nombre = "Cyber Electro", Categoria = "Electro", Estado = "Vigente", Canal = "Web", DescuentoPct = 20, FechaInicio = DateTime.Now.AddDays(-5), FechaFin = DateTime.Now.AddDays(5), Descripcion = "Descuentos en electrodomésticos" },
                new Campana { Id = 2, Nombre = "Hogar Feliz", Categoria = "Hogar", Estado = "Próxima", Canal = "Tienda", DescuentoPct = 15, FechaInicio = DateTime.Now.AddDays(3), FechaFin = DateTime.Now.AddDays(10), Descripcion = "Ofertas en muebles" },
                new Campana { Id = 3, Nombre = "Moda Flash", Categoria = "Moda", Estado = "Finalizada", Canal = "App", DescuentoPct = 30, FechaInicio = DateTime.Now.AddDays(-10), FechaFin = DateTime.Now.AddDays(-2), Descripcion = "Moda" }
            };

            if (!string.IsNullOrEmpty(categoria))
                campanas = campanas.Where(c => c.Categoria == categoria).ToList();

            if (!string.IsNullOrEmpty(estado))
                campanas = campanas.Where(c => c.Estado == estado).ToList();

            return View(campanas);
        }

        public IActionResult Detalle(int id)
        {
            var campanas = new List<Campana>
            {
                new Campana { Id = 1, Nombre = "Cyber Electro", Categoria = "Electro", Estado = "Vigente", Canal = "Web", DescuentoPct = 20, FechaInicio = DateTime.Now.AddDays(-5), FechaFin = DateTime.Now.AddDays(5), Descripcion = "Descuentos en electrodomésticos" },
                new Campana { Id = 2, Nombre = "Hogar Feliz", Categoria = "Hogar", Estado = "Próxima", Canal = "Tienda", DescuentoPct = 15, FechaInicio = DateTime.Now.AddDays(3), FechaFin = DateTime.Now.AddDays(10), Descripcion = "Ofertas en muebles" },
                new Campana { Id = 3, Nombre = "Moda Flash", Categoria = "Moda", Estado = "Finalizada", Canal = "App", DescuentoPct = 30, FechaInicio = DateTime.Now.AddDays(-10), FechaFin = DateTime.Now.AddDays(-2), Descripcion = "Moda" }
            };

            var campana = campanas.FirstOrDefault(c => c.Id == id);
            if (campana == null)
                return NotFound();

            return View(campana);
        }
    }
}