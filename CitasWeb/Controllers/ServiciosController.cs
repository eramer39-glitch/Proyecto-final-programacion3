using CitasWeb.Data;
using CitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasWeb.Controllers;

public class ServiciosController(CitasDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Servicios = await db.Servicios.OrderBy(servicio => servicio.Nombre).ToListAsync();
        return View(new Servicio { DuracionMinutos = 30 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Servicio servicio)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Servicios = await db.Servicios.OrderBy(actual => actual.Nombre).ToListAsync();
            return View("Index", servicio);
        }

        db.Servicios.Add(servicio);
        await db.SaveChangesAsync();
        TempData["Exito"] = "Servicio creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null)
        {
            TempData["Error"] = "No se encontró el servicio.";
            return RedirectToAction(nameof(Index));
        }

        if (await db.Citas.AnyAsync(cita => cita.ServicioId == id))
        {
            TempData["Error"] = "No se puede eliminar un servicio que tiene citas asociadas.";
            return RedirectToAction(nameof(Index));
        }

        db.Servicios.Remove(servicio);
        await db.SaveChangesAsync();
        TempData["Exito"] = "Servicio eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
