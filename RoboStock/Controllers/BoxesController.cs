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
    public class BoxesController : Controller
    {
        private readonly RoboStockDB _context;

        public BoxesController(RoboStockDB context)
        {
            _context = context;
        }

        // GET: Boxes for admins
        public async Task<IActionResult> Index(int? paternosterId)
        {
            var query = _context.Boxes
                .Include(b => b.Component)
                .Include(b => b.Paternoster)
                .AsQueryable();

            if (paternosterId.HasValue)
                query = query.Where(b => b.PaternosterId == paternosterId);

            var boxes = await query.ToListAsync();

            ViewBag.PaternosterId = paternosterId;
            ViewBag.CabinetLocation = paternosterId.HasValue
                ? await _context.PaternosterCabinets
                      .Where(p => p.Id == paternosterId)
                      .Select(p => p.Location)
                      .FirstOrDefaultAsync()
                : null;
            ViewBag.MaxPosition = paternosterId.HasValue
                ? await _context.PaternosterCabinets
                      .Where(p => p.Id == paternosterId)
                      .Select(p => p.Capacity)
                      .FirstOrDefaultAsync()
                : 0;
            ViewBag.Categories = Component.CategoryListed() ?? new List<string>();
            ViewBag.Types = Component.TypeListed() ?? new List<string>();

            int? maxPos = await _context.Boxes
                      .Where(b => b.PaternosterId == paternosterId.GetValueOrDefault())
                      .MaxAsync(b => (int?)b.Position);

            int nextPos = (maxPos ?? 0) + 1;

            ViewBag.NextPosition = nextPos;

            return View(boxes);
        }

        // GET: Boxes for workers
        public async Task<IActionResult> IndexWorker(int? paternosterId)
        {
            var query = _context.Boxes
                .Include(b => b.Component)
                .Include(b => b.Paternoster)
                .AsQueryable();

            if (paternosterId.HasValue)
                query = query.Where(b => b.PaternosterId == paternosterId);

            var boxes = await query.ToListAsync();
            var cabinetQuery = _context.PaternosterCabinets.AsQueryable();

            ViewBag.PaternosterId = paternosterId;
            ViewBag.CabinetLocation = paternosterId.HasValue
                ? await _context.PaternosterCabinets
                      .Where(p => p.Id == paternosterId)
                      .Select(p => p.Location)
                      .FirstOrDefaultAsync()
                : null;
            ViewBag.MaxPosition = paternosterId.HasValue
                ? await _context.PaternosterCabinets
                      .Where(p => p.Id == paternosterId)
                      .Select(p => p.Capacity)
                      .FirstOrDefaultAsync()
                : 0;
            ViewBag.Categories = Component.CategoryListed() ?? new List<string>();
            ViewBag.Types = Component.TypeListed() ?? new List<string>();

            Console.WriteLine($"[IndexWorker] Found {boxes.Count} boxes for Paternoster {paternosterId}");

            return View(boxes);
        }

        // GET: Boxes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var box = await _context.Boxes
                .Include(b => b.Component)
                .Include(b => b.Paternoster)
                .Include(b => b.Report)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (box == null)
            {
                return NotFound();
            }

            return View(box);
        }

        // GET: Boxes/Create
        public IActionResult Create()
        {
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name");
            ViewData["PaternosterId"] = new SelectList(_context.PaternosterCabinets, "Id", "Location");
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Type");
            return View();
        }

        // POST: Boxes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateModal(Box box)
        {
            ModelState.Remove(nameof(box.Paternoster));

            // If user cleared the box, inject next number
            if (box.Position == 0)
            {
                box.Position = await _context.Boxes
                                    .Where(b => b.PaternosterId == box.PaternosterId)
                                    .Select(b => b.Position)
                                    .DefaultIfEmpty(0)
                                    .MaxAsync() + 1;
            }

            // Duplicate check
            bool exists = await _context.Boxes
                .AnyAsync(b => b.PaternosterId == box.PaternosterId &&
                               b.Position == box.Position);
            if (exists)
                return BadRequest("Deze positie bestaat al in deze kast.");

            // Component logic
            var component = await _context.Components
                .FirstOrDefaultAsync(c => c.Category == box.Component.Category &&
                                            c.Type == box.Component.Type);
            if (component == null)
            {
                component = new Component
                {
                    Category = box.Component.Category,
                    Type = box.Component.Type,
                    Amount = box.Component.Amount,
                };
                _context.Components.Add(component);
                await _context.SaveChangesAsync();
            }
            box.ComponentId = component.Id;

            box.Component = component;
            box.Paternoster = await _context.PaternosterCabinets
                                .FirstAsync(p => p.Id == box.PaternosterId);

            // Create box
            _context.Boxes.Add(box);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> CanCreateBox()
        {
            var fullCabinets = await _context.PaternosterCabinets
                .Where(p => p.Boxes.Count >= p.Capacity)
                .Select(p => p.Location)
                .ToListAsync();

            if (fullCabinets.Any())
                return BadRequest($"Geen ruimte meer in kast(en): {string.Join(", ", fullCabinets)}");

            return Ok();
        }

        // GET: Boxes/Edit/5
        public async Task<IActionResult> EditModal(int? id)
        {
            var box = await _context.Boxes
        .Include(b => b.Component)
        .FirstOrDefaultAsync(b => b.Id == id);

            if (box == null)
                return NotFound();

            return PartialView("_EditPartial", box);
        }

        // POST: Boxes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Position,MaxCapacity,MinCapacity,ComponentId,PaternosterId,ReportId")] Box box)
        {
            if (id != box.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(box);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BoxExists(box.Id))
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
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", box.ComponentId);
            ViewData["PaternosterId"] = new SelectList(_context.PaternosterCabinets, "Id", "Location", box.PaternosterId);
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Type", box.ReportId);
            return View(box);
        }

        // GET: Boxes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var box = await _context.Boxes
                .Include(b => b.Component)
                .Include(b => b.Paternoster)
                .Include(b => b.Report)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (box == null)
            {
                return NotFound();
            }

            return View(box);
        }

        // POST: Boxes/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var box = await _context.Boxes.FindAsync(id);
            if (box != null) _context.Boxes.Remove(box);
            await _context.SaveChangesAsync();
            return Ok();
        }

        private bool BoxExists(int id)
        {
            return _context.Boxes.Any(e => e.Id == id);
        }
    }
}
