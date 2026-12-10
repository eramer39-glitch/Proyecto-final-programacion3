using CitasWeb.Data;
using CitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasWeb.Controllers;

public class ClientesController(CitasDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? busqueda, int? editar)
    {
        ViewBag.Busqueda = busqueda;
        ViewBag.Clientes = await db.Clientes
            .Where(cliente => string.IsNullOrWhiteSpace(busqueda) ||
                              EF.Functions.Like(cliente.Nombre, $"%{busqueda}%") ||
                              EF.Functions.Like(cliente.Telefono, $"%{busqueda}%"))
            .OrderBy(cliente => cliente.Nombre)
            .ToListAsync();

        return View(editar.HasValue
            ? await db.Clientes.FindAsync(editar.Value) ?? new Cliente()
            : new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(Cliente cliente)
    {
        if (await db.Clientes.AnyAsync(actual =>
                actual.Telefono == cliente.Telefono && actual.Id != cliente.Id))
        {
            ModelState.AddModelError(nameof(cliente.Telefono), "Ya existe un cliente con ese teléfono.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Busqueda = null;
            ViewBag.Clientes = await db.Clientes.OrderBy(actual => actual.Nombre).ToListAsync();
            return View("Index", cliente);
        }

        if (cliente.Id == 0)
        {
            db.Clientes.Add(cliente);
        }
        else
        {
            db.Clientes.Update(cliente);
        }

        await db.SaveChangesAsync();
        TempData["Exito"] = cliente.Id == 0 ? "Cliente creado correctamente." : "Cliente actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
