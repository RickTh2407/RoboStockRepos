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

        // GET: Boxes
        public async Task<IActionResult> Index()
        {
            var roboStockDB = _context.Boxes.Include(b => b.Component).Include(b => b.Paternoster).Include(b => b.Report);
            return View(await roboStockDB.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("Id,Position,MaxCapacity,MinCapacity,ComponentId,PaternosterId,ReportId")] Box box)
        {
            if (ModelState.IsValid)
            {
                _context.Add(box);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", box.ComponentId);
            ViewData["PaternosterId"] = new SelectList(_context.PaternosterCabinets, "Id", "Location", box.PaternosterId);
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Type", box.ReportId);
            return View(box);
        }

        // GET: Boxes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var box = await _context.Boxes.FindAsync(id);
            if (box == null)
            {
                return NotFound();
            }
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", box.ComponentId);
            ViewData["PaternosterId"] = new SelectList(_context.PaternosterCabinets, "Id", "Location", box.PaternosterId);
            ViewData["ReportId"] = new SelectList(_context.Reports, "Id", "Type", box.ReportId);
            return View(box);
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
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var box = await _context.Boxes.FindAsync(id);
            if (box != null)
            {
                _context.Boxes.Remove(box);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BoxExists(int id)
        {
            return _context.Boxes.Any(e => e.Id == id);
        }
    }
}
