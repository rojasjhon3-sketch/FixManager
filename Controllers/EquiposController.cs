using FixManager.Data;
using FixManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FixManager.Controllers;

[Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
public class EquiposController(ApplicationDbContext db) : Controller
{
    private async Task Cargar()
    {
        ViewBag.ClienteId = new SelectList(
            await db.Clientes.OrderBy(x => x.Nombre).ToListAsync(),
            "Id",
            "Nombre");
    }

    public async Task<IActionResult> Index()
    {
        return View(await db.Equipos
            .Include(x => x.Cliente)
            .OrderByDescending(x => x.Id)
            .ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await Cargar();
        return View(new Equipo());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Equipo x)
    {
        if (!ModelState.IsValid)
        {
            await Cargar();
            return View(x);
        }

        db.Add(x);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Equipo registrado.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.Equipos.FindAsync(id);

        if (x == null) return NotFound();

        await Cargar();
        return View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Equipo x)
    {
        if (id != x.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await Cargar();
            return View(x);
        }

        db.Update(x);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Equipo actualizado.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Equipos.FindAsync(id);

        if (x != null)
        {
            if (await db.OrdenesServicio.AnyAsync(o => o.EquipoId == id))
            {
                TempData["Error"] = "El equipo tiene órdenes asociadas.";
            }
            else
            {
                db.Remove(x);
                await db.SaveChangesAsync();
                TempData["Ok"] = "Equipo eliminado.";
            }
        }

        return RedirectToAction(nameof(Index));
    }
}
