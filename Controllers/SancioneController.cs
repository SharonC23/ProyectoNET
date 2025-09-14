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
    public class SancioneController : Controller
    {
        private readonly LigaamateurContext _context;

        public SancioneController(LigaamateurContext context)
        {
            _context = context;
        }

        // GET: Sancione
        public async Task<IActionResult> Index()
        {
            var ligaamateurContext = _context.Sanciones.Include(s => s.IdJugadorNavigation);
            return View(await ligaamateurContext.ToListAsync());
        }

        // GET: Sancione/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sancione = await _context.Sanciones
                .Include(s => s.IdJugadorNavigation)
                .FirstOrDefaultAsync(m => m.IdSancion == id);
            if (sancione == null)
            {
                return NotFound();
            }

            return View(sancione);
        }

        // GET: Sancione/Create
        public IActionResult Create()
        {
            ViewData["IdJugador"] = new SelectList(_context.Jugadores, "IdJugador", "IdJugador");
            return View();
        }

        // POST: Sancione/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSancion,FechaSancion,Observacion,PartidosSuspencion,Tipo,IdJugador,Activo")] Sancione sancione)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sancione);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdJugador"] = new SelectList(_context.Jugadores, "IdJugador", "IdJugador", sancione.IdJugador);
            return View(sancione);
        }

        // GET: Sancione/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sancione = await _context.Sanciones.FindAsync(id);
            if (sancione == null)
            {
                return NotFound();
            }
            ViewData["IdJugador"] = new SelectList(_context.Jugadores, "IdJugador", "IdJugador", sancione.IdJugador);
            return View(sancione);
        }

        // POST: Sancione/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdSancion,FechaSancion,Observacion,PartidosSuspencion,Tipo,IdJugador,Activo")] Sancione sancione)
        {
            if (id != sancione.IdSancion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sancione);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SancioneExists(sancione.IdSancion))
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
            ViewData["IdJugador"] = new SelectList(_context.Jugadores, "IdJugador", "IdJugador", sancione.IdJugador);
            return View(sancione);
        }

        // GET: Sancione/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sancione = await _context.Sanciones
                .Include(s => s.IdJugadorNavigation)
                .FirstOrDefaultAsync(m => m.IdSancion == id);
            if (sancione == null)
            {
                return NotFound();
            }

            return View(sancione);
        }

        // POST: Sancione/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var sancione = await _context.Sanciones.FindAsync(id);
            if (sancione != null)
            {
                _context.Sanciones.Remove(sancione);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SancioneExists(long id)
        {
            return _context.Sanciones.Any(e => e.IdSancion == id);
        }
    }
}
