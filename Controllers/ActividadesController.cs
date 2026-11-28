using FestivalComics.Data;
using FestivalComics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestivalComics.Controllers;

public class ActividadesController : Controller
{
    private readonly FestivalContext _context;
    public ActividadesController(FestivalContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Actividades.Include(a => a.Personas).ToListAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Actividad actividad)
    {
        if (ModelState.IsValid)
        {
            _context.Add(actividad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(actividad);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var actividad = await _context.Actividades.Include(a => a.Personas).FirstOrDefaultAsync(a => a.ActividadId == id);
        return actividad == null ? NotFound() : View(actividad);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var actividad = await _context.Actividades.FindAsync(id);
        return actividad == null ? NotFound() : View(actividad);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Actividad actividad)
    {
        if (id != actividad.ActividadId) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(actividad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(actividad);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var actividad = await _context.Actividades.FirstOrDefaultAsync(a => a.ActividadId == id);
        return actividad == null ? NotFound() : View(actividad);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actividad = await _context.Actividades.FindAsync(id);
        if (actividad != null)
        {
            if (await _context.Personas.AnyAsync(p => p.ActividadId == id))
            {
                ModelState.AddModelError(string.Empty, "No puedes eliminar esta actividad porque tiene personas inscritas.");
                return View("Delete", actividad);
            }
            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
