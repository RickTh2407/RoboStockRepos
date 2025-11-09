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
            // Dependency injection
            _context = context;
        }

        // GET: Paternosters for admins
        // Collects all cabinets with their amount of boxes for admin's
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
        // Collects all cabinets for the warehouse-workers (i know it's the same thing, but it's just for convenience purposes)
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

        // GET: Paternosters/Create
        // Opens the form to create a new cabinet and loads the next suggested location letter into the input bar
        public IActionResult Create()
        {
            ViewBag.SuggestedLetter = GenerateNextLetterAsync().Result;
            return View();
        }

        // POST: Paternosters/Create
        // Creates a new cabinet from the filled in create-form + auto-generated the location to the suggested letter if not filled in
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

        // Generated the next letter for a new cabinet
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
        // Loads the selected cabinet for editing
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
        // Updates cabinet with changed data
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

        // POST: Paternosters/Delete/5
        // Deletes selected cabinet by Id + if there are boxes, give a message that it is simply not possible (i know that the DBContext already does this, but it would either just... not do anything)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paternoster = await _context.PaternosterCabinets
                .Include(p => p.Boxes)
                .FirstOrDefaultAsync(p => p.Id == id);
            
            if (paternoster != null)
            {
                _context.PaternosterCabinets.Remove(paternoster);
            }
            if (paternoster.Boxes != null && paternoster.Boxes.Any())
            {
                return BadRequest("Kast kan niet verwijderd worden omdat er nog boxen in staan.");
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
