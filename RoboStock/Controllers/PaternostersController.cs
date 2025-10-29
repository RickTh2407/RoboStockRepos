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

        // GET: Paternosters for admins
        public async Task<IActionResult> Index()
        {
            var cabinets = await _context.PaternosterCabinets
                .Include(p => p.Boxes)
                .ToListAsync();

            var model = cabinets.Select(p => new
            {
                Paternoster = p,
                ActiveBoxCount = p.Boxes?.Count ?? 0
            }).ToList();

            ViewBag.ActiveBoxCounts = model.ToDictionary(x => x.Paternoster.Id, x => x.ActiveBoxCount);

            return View(cabinets);
        }

        // GET: Paternosters for workers
        public async Task<IActionResult> IndexWorker()
        {
            var cabinets = await _context.PaternosterCabinets
                .Include(p => p.Boxes)
                .ToListAsync();

            var model = cabinets.Select(p => new
            {
                Paternoster = p,
                ActiveBoxCount = p.Boxes?.Count ?? 0
            }).ToList();

            ViewBag.ActiveBoxCounts = model.ToDictionary(x => x.Paternoster.Id, x => x.ActiveBoxCount);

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
            ViewBag.SuggestedLetter = GenerateNextLetterAsync().Result;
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
        public async Task<IActionResult> Create(Paternoster model)
        {
            if (string.IsNullOrWhiteSpace(model.Location))
                model.Location = await GenerateNextLetterAsync();

            if (await _context.PaternosterCabinets.AnyAsync(p => p.Location == model.Location))
                ModelState.AddModelError(nameof(model.Location), "Deze locatie bestaat al.");

            if (!ModelState.IsValid)
            {
                ViewBag.SuggestedLetter = model.Location;
                return View(model);
            }

            _context.PaternosterCabinets.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> GenerateNextLetterAsync()
        {
            var used = await _context.PaternosterCabinets
                                     .Select(p => p.Location.ToUpper())
                                     .ToListAsync();

            char next = 'A';
            while (used.Contains(next.ToString()))
                next++;
            return next.ToString();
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
            ViewBag.CabinetLocation = paternoster.Location;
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paternoster = await _context.PaternosterCabinets.FindAsync(id);
            if (paternoster != null)
            {
                _context.PaternosterCabinets.Remove(paternoster);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        private bool PaternosterExists(int id)
        {
            return _context.PaternosterCabinets.Any(e => e.Id == id);
        }
    }
}
