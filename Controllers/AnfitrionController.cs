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
    public class AnfitrionController : Controller
    {
        private readonly LigaamateurContext _context;

        public AnfitrionController(LigaamateurContext context)
        {
            _context = context;
        }

        // GET: Anfitrion
        public async Task<IActionResult> Index()
        {
            var ligaamateurContext = _context.Anfitrions.Include(a => a.IdUsuarioNavigation);
            return View(await ligaamateurContext.ToListAsync());
        }

        // GET: Anfitrion/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anfitrion = await _context.Anfitrions
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (anfitrion == null)
            {
                return NotFound();
            }

            return View(anfitrion);
        }

        // GET: Anfitrion/Create
        public IActionResult Create()
        {
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario");
            return View();
        }

        // POST: Anfitrion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Cedula,Ciudad,Direccion,TelefonoContacto,IdUsuario")] Anfitrion anfitrion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(anfitrion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", anfitrion.IdUsuario);
            return View(anfitrion);
        }

        // GET: Anfitrion/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anfitrion = await _context.Anfitrions.FindAsync(id);
            if (anfitrion == null)
            {
                return NotFound();
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", anfitrion.IdUsuario);
            return View(anfitrion);
        }

        // POST: Anfitrion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Cedula,Ciudad,Direccion,TelefonoContacto,IdUsuario")] Anfitrion anfitrion)
        {
            if (id != anfitrion.IdUsuario)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(anfitrion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnfitrionExists(anfitrion.IdUsuario))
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
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", anfitrion.IdUsuario);
            return View(anfitrion);
        }

        // GET: Anfitrion/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var anfitrion = await _context.Anfitrions
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (anfitrion == null)
            {
                return NotFound();
            }

            return View(anfitrion);
        }

        // POST: Anfitrion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var anfitrion = await _context.Anfitrions.FindAsync(id);
            if (anfitrion != null)
            {
                _context.Anfitrions.Remove(anfitrion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnfitrionExists(long id)
        {
            return _context.Anfitrions.Any(e => e.IdUsuario == id);
        }
    }
}
