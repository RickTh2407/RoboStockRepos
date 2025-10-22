using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoboStock.Data;
using RoboStock.Models;

namespace RoboStock.Controllers
{
    public class PaternostersController : Controller
    {
        private readonly RoboStockDB _context;

        public PaternostersController(RoboStockDB context)
        {
            _context = context;
        }

        // GET: Paternosters
        public async Task<IActionResult> Index()
        {
            var cabinets = await _context.PaternosterCabinets
                .ToListAsync();

                return View(cabinets);
        }

        // GET: Paternosters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paternoster = await _context.PaternosterCabinets
                .Include(p => p.Report)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paternoster == null)
            {
                return NotFound();
            }

            return View(paternoster);
        }

        // GET: Paternosters/Create
        public IActionResult Create()
        {
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Name");
            return View();
        }

        public async Task<string> GenerateNextPaternosterLocationAsync()
        {
            var existing = await _context.PaternosterCabinets
                .Select(p => p.Location)
                .ToListAsync();

            char nextLetter = 'A';

            if (existing.Any())
            {
                var usedLetters = existing
                    .Where(loc => !string.IsNullOrWhiteSpace(loc))
                    .Select(loc => loc.ToUpper()[0])
                    .OrderBy(c => c)
                    .ToList();

                nextLetter = (char)(usedLetters.Last() + 1);
            }

            return nextLetter.ToString();
        }

        // POST: Paternosters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Location,Capacity,ReportId")] Paternoster paternoster)
        {
            if (ModelState.IsValid)
            {
                paternoster.Location = await GenerateNextPaternosterLocationAsync();
                _context.Add(paternoster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Name", paternoster.ReportId);
            return View(paternoster);
        }

        // GET: Paternosters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paternoster = await _context.PaternosterCabinets.FindAsync(id);
            if (paternoster == null)
            {
                return NotFound();
            }
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Name", paternoster.ReportId);
            return View(paternoster);
        }

        // POST: Paternosters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Location,Capacity,ReportId")] Paternoster paternoster)
        {
            if (id != paternoster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paternoster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaternosterExists(paternoster.Id))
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
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Name", paternoster.ReportId);
            return View(paternoster);
        }

        // GET: Paternosters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paternoster = await _context.PaternosterCabinets
                .Include(p => p.Report)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paternoster == null)
            {
                return NotFound();
            }

            return View(paternoster);
        }

        // POST: Paternosters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paternoster = await _context.PaternosterCabinets.FindAsync(id);
            if (paternoster != null)
            {
                _context.PaternosterCabinets.Remove(paternoster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaternosterExists(int id)
        {
            return _context.PaternosterCabinets.Any(e => e.Id == id);
        }
    }
}
