using FixManager.Data;using FixManager.Models;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;
namespace FixManager.Controllers;
public class ServiciosController(ApplicationDbContext db):Controller{
 public async Task<IActionResult> Index()=>View(await db.Servicios.OrderBy(x=>x.Nombre).ToListAsync());public IActionResult Create()=>View(new Servicio());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Create(Servicio x){if(!ModelState.IsValid)return View(x);db.Add(x);await db.SaveChangesAsync();TempData["Ok"]="Servicio registrado.";return RedirectToAction(nameof(Index));}
 public async Task<IActionResult>Edit(int id){var x=await db.Servicios.FindAsync(id);return x==null?NotFound():View(x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Edit(int id,Servicio x){if(id!=x.Id)return NotFound();if(!ModelState.IsValid)return View(x);db.Update(x);await db.SaveChangesAsync();TempData["Ok"]="Servicio actualizado.";return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Servicios.FindAsync(id);if(x!=null){if(await db.OrdenesServicio.AnyAsync(o=>o.ServicioId==id))TempData["Error"]="El servicio está asociado a órdenes.";else{db.Remove(x);await db.SaveChangesAsync();}}return RedirectToAction(nameof(Index));}
}
