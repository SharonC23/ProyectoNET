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
    public class CodigosRegistroController : Controller
    {
        private readonly LigaamateurContext _context;

        public CodigosRegistroController(LigaamateurContext context)
        {
            _context = context;
        }

        // GET: CodigosRegistro
        public async Task<IActionResult> Index()
        {
            var ligaamateurContext = _context.CodigosRegistros.Include(c => c.IdUsuarioNavigation);
            return View(await ligaamateurContext.ToListAsync());
        }

        // GET: CodigosRegistro/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigosRegistro = await _context.CodigosRegistros
                .Include(c => c.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdCodigo == id);
            if (codigosRegistro == null)
            {
                return NotFound();
            }

            return View(codigosRegistro);
        }

        // GET: CodigosRegistro/Create
        public IActionResult Create()
        {
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario");
            return View();
        }

        // POST: CodigosRegistro/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCodigo,Codigo,IdUsuario,Usado")] CodigosRegistro codigosRegistro)
        {
            if (ModelState.IsValid)
            {
                _context.Add(codigosRegistro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", codigosRegistro.IdUsuario);
            return View(codigosRegistro);
        }

        // GET: CodigosRegistro/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigosRegistro = await _context.CodigosRegistros.FindAsync(id);
            if (codigosRegistro == null)
            {
                return NotFound();
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", codigosRegistro.IdUsuario);
            return View(codigosRegistro);
        }

        // POST: CodigosRegistro/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdCodigo,Codigo,IdUsuario,Usado")] CodigosRegistro codigosRegistro)
        {
            if (id != codigosRegistro.IdCodigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(codigosRegistro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CodigosRegistroExists(codigosRegistro.IdCodigo))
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
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", codigosRegistro.IdUsuario);
            return View(codigosRegistro);
        }

        // GET: CodigosRegistro/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigosRegistro = await _context.CodigosRegistros
                .Include(c => c.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdCodigo == id);
            if (codigosRegistro == null)
            {
                return NotFound();
            }

            return View(codigosRegistro);
        }

        // POST: CodigosRegistro/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var codigosRegistro = await _context.CodigosRegistros.FindAsync(id);
            if (codigosRegistro != null)
            {
                _context.CodigosRegistros.Remove(codigosRegistro);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CodigosRegistroExists(long id)
        {
            return _context.CodigosRegistros.Any(e => e.IdCodigo == id);
        }
    }
}
