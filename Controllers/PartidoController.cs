using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LigaA.Models;

namespace LigaA.Controllers
{
    public class PartidoController : Controller
    {
        private readonly LigaamateurContext _context;

        public PartidoController(LigaamateurContext context)
        {
            _context = context;
        }

        // GET: Partido
        public async Task<IActionResult> Index()
        {
            var ligaamateurContext = _context.Partidos.Include(p => p.IdAnfitrionNavigation).Include(p => p.IdEquipoANavigation).Include(p => p.IdEquipoBNavigation);
            return View(await ligaamateurContext.ToListAsync());
        }

        // GET: Partido/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos
                .Include(p => p.IdAnfitrionNavigation)
                .Include(p => p.IdEquipoANavigation)
                .Include(p => p.IdEquipoBNavigation)
                .FirstOrDefaultAsync(m => m.IdPartido == id);
            if (partido == null)
            {
                return NotFound();
            }

            return View(partido);
        }

        // GET: Partido/Create
        public IActionResult Create()
        {
            ViewData["IdAnfitrion"] = new SelectList(_context.Anfitrions, "IdUsuario", "IdUsuario");
            ViewData["IdEquipoA"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo");
            ViewData["IdEquipoB"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo");
            return View();
        }

        // POST: Partido/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPartido,Estado,Fecha,Hora,Lugar,ResultadoLocal,ResultadoVisitante,IdAnfitrion,IdEquipoA,IdEquipoB,Activo")] Partido partido)
        {
            if (ModelState.IsValid)
            {
                _context.Add(partido);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdAnfitrion"] = new SelectList(_context.Anfitrions, "IdUsuario", "IdUsuario", partido.IdAnfitrion);
            ViewData["IdEquipoA"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoA);
            ViewData["IdEquipoB"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoB);
            return View(partido);
        }

        // GET: Partido/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos.FindAsync(id);
            if (partido == null)
            {
                return NotFound();
            }
            ViewData["IdAnfitrion"] = new SelectList(_context.Anfitrions, "IdUsuario", "IdUsuario", partido.IdAnfitrion);
            ViewData["IdEquipoA"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoA);
            ViewData["IdEquipoB"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoB);
            return View(partido);
        }

        // POST: Partido/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdPartido,Estado,Fecha,Hora,Lugar,ResultadoLocal,ResultadoVisitante,IdAnfitrion,IdEquipoA,IdEquipoB,Activo")] Partido partido)
        {
            if (id != partido.IdPartido)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(partido);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PartidoExists(partido.IdPartido))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdAnfitrion"] = new SelectList(_context.Anfitrions, "IdUsuario", "IdUsuario", partido.IdAnfitrion);
            ViewData["IdEquipoA"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoA);
            ViewData["IdEquipoB"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoB);
            return View(partido);
        }

        // GET: Partido/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos
                .Include(p => p.IdAnfitrionNavigation)
                .Include(p => p.IdEquipoANavigation)
                .Include(p => p.IdEquipoBNavigation)
                .FirstOrDefaultAsync(m => m.IdPartido == id);
            if (partido == null)
            {
                return NotFound();
            }

            return View(partido);
        }

        // POST: Partido/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var partido = await _context.Partidos.FindAsync(id);
            if (partido != null)
            {
                _context.Partidos.Remove(partido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PartidoExists(long id)
        {
            return _context.Partidos.Any(e => e.IdPartido == id);
        }
    }
}
