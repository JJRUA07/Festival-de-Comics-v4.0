using FestivalComics.Data;
using FestivalComics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FestivalComics.Controllers;

public class InscripcionesController : Controller
{
    private readonly FestivalContext _context;

    public InscripcionesController(FestivalContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var personas = await _context.Personas.Include(p => p.Actividad).ToListAsync();
        return View(personas);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarActividades();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Persona persona)
    {
        if (ModelState.IsValid)
        {
            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = persona.IdPersona });
        }
        await CargarActividades(persona.ActividadId);
        return View(persona);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var persona = await _context.Personas.Include(p => p.Actividad)
            .FirstOrDefaultAsync(p => p.IdPersona == id);
        return persona == null ? NotFound() : View(persona);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var persona = await _context.Personas.FindAsync(id);
        if (persona == null) return NotFound();
        await CargarActividades(persona.ActividadId);
        return View(persona);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Persona persona)
    {
        if (id != persona.IdPersona) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(persona);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await CargarActividades(persona.ActividadId);
        return View(persona);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var persona = await _context.Personas.Include(p => p.Actividad)
            .FirstOrDefaultAsync(p => p.IdPersona == id);
        return persona == null ? NotFound() : View(persona);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var persona = await _context.Personas.FindAsync(id);
        if (persona != null)
        {
            _context.Personas.Remove(persona);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarActividades(int? seleccionada = null)
    {
        ViewBag.Actividades = new SelectList(
            await _context.Actividades.OrderBy(a => a.Nombre).ToListAsync(),
            "ActividadId", "Nombre", seleccionada);
    }
}
