
using FixManager.Data;
using FixManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FixManager.Controllers;

[Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
public class OrdenesController(ApplicationDbContext db) : Controller
{
    private async Task Cargar()
    {
        ViewBag.EquipoId = new SelectList(
            await db.Equipos
                .Include(x => x.Cliente)
                .Select(x => new
                {
                    x.Id,
                    Nombre = x.Cliente!.Nombre + " - " + x.Tipo + " " + x.Marca + " " + x.Modelo
                })
                .ToListAsync(),
            "Id",
            "Nombre");

        ViewBag.ServicioId = new SelectList(
            await db.Servicios.Where(x => x.Activo).ToListAsync(),
            "Id",
            "Nombre");

        ViewBag.TecnicoId = new SelectList(
            await db.Tecnicos.Where(x => x.Activo).ToListAsync(),
            "Id",
            "Nombre");
    }

    // Todos los roles pueden consultar las órdenes.
    public async Task<IActionResult> Index(EstadoOrden? estado)
    {
        var q = db.OrdenesServicio
            .Include(x => x.Equipo)
            .ThenInclude(x => x!.Cliente)
            .Include(x => x.Servicio)
            .Include(x => x.Tecnico)
            .AsQueryable();

        if (estado.HasValue)
            q = q.Where(x => x.Estado == estado);

        ViewBag.Estados = Enum.GetValues<EstadoOrden>();
        ViewBag.Estado = estado;

        return View(await q
            .OrderByDescending(x => x.FechaRecepcion)
            .ToListAsync());
    }

    // Administrador y Recepcionista pueden crear órdenes.
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create()
    {
        await Cargar();
        return View(new OrdenServicio());
    }

    [Authorize(Roles = "Administrador,Recepcionista")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdenServicio x)
    {
        if (!ModelState.IsValid)
        {
            await Cargar();
            return View(x);
        }

        x.Estado = EstadoOrden.Pendiente;
        x.FechaRecepcion = DateTime.UtcNow;

        db.Add(x);
        await db.SaveChangesAsync();

        db.HistorialOrdenes.Add(new HistorialOrden
        {
            OrdenServicioId = x.Id,
            Estado = x.Estado,
            Observacion = "Orden creada",
            Usuario = User.Identity?.Name ?? "Sistema"
        });

        await db.SaveChangesAsync();

        TempData["Ok"] = $"Orden #{x.Id} creada.";

        return RedirectToAction(nameof(Index));
    }

    // Todos los roles pueden consultar los detalles.
    public async Task<IActionResult> Details(int id)
    {
        var x = await db.OrdenesServicio
            .Include(o => o.Equipo)
            .ThenInclude(e => e!.Cliente)
            .Include(o => o.Servicio)
            .Include(o => o.Tecnico)
            .Include(o => o.Historial)
            .FirstOrDefaultAsync(o => o.Id == id);

        return x == null ? NotFound() : View(x);
    }

    // Administrador y Técnico pueden editar órdenes.
    [Authorize(Roles = "Administrador,Tecnico")]
    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.OrdenesServicio.FindAsync(id);

        if (x == null)
            return NotFound();

        await Cargar();
        return View(x);
    }

    [Authorize(Roles = "Administrador,Tecnico")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdenServicio model)
    {
        var x = await db.OrdenesServicio.FindAsync(id);

        if (x == null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await Cargar();
            return View(model);
        }

        if (x.Estado != model.Estado)
        {
            var old = x.Estado;
            x.Estado = model.Estado;

            db.HistorialOrdenes.Add(new HistorialOrden
            {
                OrdenServicioId = id,
                Estado = model.Estado,
                Observacion = $"Cambio de estado: {old} → {model.Estado}",
                Usuario = User.Identity?.Name ?? "Sistema"
            });
        }

        x.TecnicoId = model.TecnicoId;
        x.Diagnostico = model.Diagnostico;
        x.CostoFinal = model.CostoFinal;

        if (x.Estado == EstadoOrden.Entregada)
            x.FechaEntrega = DateTime.UtcNow;

        await db.SaveChangesAsync();

        TempData["Ok"] = "Orden actualizada.";

        return RedirectToAction(nameof(Details), new { id });
    }
}
