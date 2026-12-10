using CitasWeb.Data;
using CitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasWeb.Controllers;

public class CitasController(CitasDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        var viewModel = await CrearViewModel(desde, hasta);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Agendar(CitasIndexViewModel model)
    {
        if (model.FechaHora <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.FechaHora), "La fecha y hora de la cita deben ser futuras.");
        }

        if (await db.Citas.AnyAsync(cita =>
                cita.FechaHora == model.FechaHora && cita.Estado != "Cancelada"))
        {
            ModelState.AddModelError(nameof(model.FechaHora), "Ya existe una cita agendada en esa fecha y hora");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", await CrearViewModel(model.Desde, model.Hasta, model));
        }

        db.Citas.Add(new Cita
        {
            ClienteId = model.ClienteId,
            ServicioId = model.ServicioId,
            FechaHora = model.FechaHora,
            Estado = "Pendiente"
        });

        await db.SaveChangesAsync();
        TempData["Exito"] = "Cita agendada correctamente.";
        return RedirectToAction(nameof(Index), new { desde = model.Desde, hasta = model.Hasta });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string estado)
    {
        if (estado is not ("Completada" or "Cancelada"))
        {
            TempData["Error"] = "El estado indicado no es válido.";
            return RedirectToAction(nameof(Index));
        }

        var cita = await db.Citas.FindAsync(id);
        if (cita is null)
        {
            TempData["Error"] = "No se encontró la cita.";
            return RedirectToAction(nameof(Index));
        }

        cita.Estado = estado;
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Cita marcada como {estado.ToLowerInvariant()}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<CitasIndexViewModel> CrearViewModel(
        DateTime? desde,
        DateTime? hasta,
        CitasIndexViewModel? entrada = null)
    {
        var consulta = db.Citas
            .Include(cita => cita.Cliente)
            .Include(cita => cita.Servicio)
            .AsQueryable();

        if (desde.HasValue)
        {
            consulta = consulta.Where(cita => cita.FechaHora >= desde.Value.Date);
        }

        if (hasta.HasValue)
        {
            consulta = consulta.Where(cita => cita.FechaHora < hasta.Value.Date.AddDays(1));
        }

        var citas = await consulta.OrderByDescending(cita => cita.FechaHora).ToListAsync();
        return new CitasIndexViewModel
        {
            ClienteId = entrada?.ClienteId ?? 0,
            ServicioId = entrada?.ServicioId ?? 0,
            FechaHora = entrada?.FechaHora ?? DateTime.Now.AddHours(1),
            Desde = desde,
            Hasta = hasta,
            Clientes = await db.Clientes.OrderBy(cliente => cliente.Nombre).ToListAsync(),
            Servicios = await db.Servicios.OrderBy(servicio => servicio.Nombre).ToListAsync(),
            Citas = citas,
            Ingresos = citas
                .Where(cita => cita.Estado == "Completada")
                .Sum(cita => cita.Servicio?.Precio ?? 0)
        };
    }
}
