using FixManager.Data;
using FixManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FixManager.Controllers;

[Authorize(Roles = "Administrador")]
public class TecnicosController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await db.Tecnicos
            .OrderBy(x => x.Nombre)
            .ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new Tecnico());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tecnico x)
    {
        if (!ModelState.IsValid)
            return View(x);

        db.Add(x);
        await db.SaveChangesAsync();

        TempData["Ok"] = "Técnico registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.Tecnicos.FindAsync(id);
        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tecnico x)
    {
        if (id != x.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(x);

        db.Update(x);
        await db.SaveChangesAsync();

        TempData["Ok"] = "Técnico actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Tecnicos.FindAsync(id);

        if (x != null)
        {
            db.Remove(x);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
