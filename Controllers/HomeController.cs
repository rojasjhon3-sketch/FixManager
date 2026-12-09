using FixManager.Data;
using FixManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FixManager.Controllers;

[Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalOrdenes = await db.OrdenesServicio.CountAsync();

        ViewBag.Pendientes = await db.OrdenesServicio
            .CountAsync(x => x.Estado == EstadoOrden.Pendiente);

        ViewBag.Reparacion = await db.OrdenesServicio
            .CountAsync(x => x.Estado == EstadoOrden.EnReparacion);

        ViewBag.Terminadas = await db.OrdenesServicio
            .CountAsync(x => x.Estado == EstadoOrden.Terminada);

        ViewBag.Clientes = await db.Clientes.CountAsync();

        ViewBag.Recientes = await db.OrdenesServicio
            .Include(x => x.Equipo)
            .ThenInclude(x => x!.Cliente)
            .OrderByDescending(x => x.FechaRecepcion)
            .Take(6)
            .ToListAsync();

        return View();
    }

    public IActionResult AccesoDenegado()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
