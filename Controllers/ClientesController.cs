using FixManager.Data;
using FixManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FixManager.Controllers;

[Authorize(Roles = "Administrador,Recepcionista")]
public class ClientesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var data = db.Clientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            data = data.Where(x => x.Nombre.Contains(q) || x.Telefono.Contains(q));

        ViewBag.Q = q;
        return View(await data.OrderBy(x => x.Nombre).ToListAsync());
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente model)
    {
        if (!ModelState.IsValid) return View(model);

        db.Add(model);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cliente registrado.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.Clientes.FindAsync(id);
        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        db.Update(model);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cliente actualizado.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Clientes
            .Include(c => c.Equipos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (x == null) return NotFound();

        if (x.Equipos.Count > 0)
        {
            TempData["Error"] = "No se puede eliminar: el cliente tiene equipos asociados.";
            return RedirectToAction(nameof(Index));
        }

        db.Remove(x);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cliente eliminado.";

        return RedirectToAction(nameof(Index));
    }
}