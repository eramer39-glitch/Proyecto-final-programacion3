using CitasWeb.Data;
using CitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasWeb.Controllers;

public class HomeController(CitasDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var inicio = DateTime.Today;
        var fin = inicio.AddDays(1);
        ViewBag.TotalClientes = await db.Clientes.CountAsync();
        ViewBag.TotalServicios = await db.Servicios.CountAsync();
        ViewBag.CitasHoy = await db.Citas
            .Include(cita => cita.Cliente)
            .Include(cita => cita.Servicio)
            .Where(cita => cita.FechaHora >= inicio && cita.FechaHora < fin)
            .OrderBy(cita => cita.FechaHora)
            .ToListAsync();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
