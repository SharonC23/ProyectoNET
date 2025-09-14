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
    public class JugadoreController : Controller
    {
        private readonly LigaamateurContext _context;

        public JugadoreController(LigaamateurContext context)
        {
            _context = context;
        }

        // GET: Jugadore
        public async Task<IActionResult> Index()
        {
            var ligaamateurContext = _context.Jugadores.Include(j => j.IdEquipoNavigation);
            return View(await ligaamateurContext.ToListAsync());
        }

        // GET: Jugadore/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugadore = await _context.Jugadores
                .Include(j => j.IdEquipoNavigation)
                .FirstOrDefaultAsync(m => m.IdJugador == id);
            if (jugadore == null)
            {
                return NotFound();
            }

            return View(jugadore);
        }

        // GET: Jugadore/Create
        public IActionResult Create()
        {
            ViewData["IdEquipo"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo");
            return View();
        }

        // POST: Jugadore/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdJugador,Dorsal,FechaNacimiento,Nombre,Posicion,IdEquipo,Activo")] Jugadore jugadore)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jugadore);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEquipo"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", jugadore.IdEquipo);
            return View(jugadore);
        }

        // GET: Jugadore/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugadore = await _context.Jugadores.FindAsync(id);
            if (jugadore == null)
            {
                return NotFound();
            }
            ViewData["IdEquipo"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", jugadore.IdEquipo);
            return View(jugadore);
        }

        // POST: Jugadore/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdJugador,Dorsal,FechaNacimiento,Nombre,Posicion,IdEquipo,Activo")] Jugadore jugadore)
        {
            if (id != jugadore.IdJugador)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jugadore);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JugadoreExists(jugadore.IdJugador))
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
            ViewData["IdEquipo"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", jugadore.IdEquipo);
            return View(jugadore);
        }

        // GET: Jugadore/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugadore = await _context.Jugadores
                .Include(j => j.IdEquipoNavigation)
                .FirstOrDefaultAsync(m => m.IdJugador == id);
            if (jugadore == null)
            {
                return NotFound();
            }

            return View(jugadore);
        }

        // POST: Jugadore/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var jugadore = await _context.Jugadores.FindAsync(id);
            if (jugadore != null)
            {
                _context.Jugadores.Remove(jugadore);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JugadoreExists(long id)
        {
            return _context.Jugadores.Any(e => e.IdJugador == id);
        }
    }
}
