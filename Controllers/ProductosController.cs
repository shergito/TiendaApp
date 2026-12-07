using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;
namespace TiendaApp.Controllers;
// DIP: el contexto se recibe mediante inyección de dependencias.
public class ProductosController(ApplicationDbContext context) : Controller {
 public async Task<IActionResult> Index() => View(await context.Productos.AsNoTracking().OrderBy(p=>p.Id).ToListAsync());
 public IActionResult Create() => View(new Producto());
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Create([Bind("Nombre,Precio,Stock,FechaVencimiento")] Producto producto) {
 if (!ModelState.IsValid) return View(producto);
 context.Productos.Add(producto); await context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
 public async Task<IActionResult> Edit(int id) { var p=await context.Productos.FindAsync(id); return p is null ? NotFound() : View(p); }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id,[Bind("Id,Nombre,Precio,Stock,FechaVencimiento")] Producto producto) {
 if(id!=producto.Id) return BadRequest(); if(!ModelState.IsValid) return View(producto);
 var p=await context.Productos.FindAsync(id); if(p is null) return NotFound();
 p.Nombre=producto.Nombre; p.Precio=producto.Precio; p.Stock=producto.Stock; p.FechaVencimiento=producto.FechaVencimiento;
 await context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
 public async Task<IActionResult> Delete(int id) {var p=await context.Productos.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id); return p is null ? NotFound() : View(p);}
 [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
 public async Task<IActionResult> DeleteConfirmed(int id) {var p=await context.Productos.FindAsync(id); if(p is null) return NotFound(); context.Productos.Remove(p); await context.SaveChangesAsync(); return RedirectToAction(nameof(Index));}
// ACTIVIDAD 4: Ruta personalizada SEO.
// ODS 9: Facilita el acceso a las promociones.

[Route("promociones-del-mes/barrio-norte")]
[HttpGet]
public IActionResult OfertasEspeciales()
{
    ViewData["Message"] =
        "Ofertas exclusivas para los vecinos del barrio.";

    return View();
}
}
