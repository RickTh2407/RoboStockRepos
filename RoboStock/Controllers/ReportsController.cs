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
    public class ReportsController : Controller
    {
        private readonly RoboStockDB _context;

        public ReportsController(RoboStockDB context)
        {
            _context = context;
        }

        // GET: /Reports/Dashboard
        public IActionResult Dashboard()
        {
            var report = new Report
            {
                Type = "Administrator Dashboard",
                GeneratedAt = DateTime.Now
            };
            return View(report);
        }

        [HttpGet]
        public IActionResult GetDashboardData()
        {
            var boxes = _context.Boxes
                .Select(b => new
                {
                    id = b.Id,
                    position = b.Position,
                    component = b.Component.Name,
                    quantity = b.Component.Amount,
                    status = b.Component.Amount <= b.MinCapacity ? "Low" : "OK"
                })
                .ToList();

            var paternosters = _context.PaternosterCabinets
                .Select(p => new
                {
                    id = p.Id,
                    location = p.Location,
                    totalBoxes = p.Boxes.Count(),
                    occupied = p.Boxes.Count(b => b.Component != null),
                    available = p.Boxes.Count(b => b.Component == null)
                })
                .ToList();

            var reports = _context.Reports
                .OrderByDescending(r => r.GeneratedAt)
                .Take(5)
                .Select(r => new
                {
                    id = r.Id,
                    type = r.Type,
                    category = r.Category,
                    generatedAt = r.GeneratedAt.ToString("yyyy-MM-dd HH:mm")
                })
                .ToList();

            var workers = _context.Users
                .Where(u => u.AccessLevel == AccessLevel.Worker)
                .Select(u => new
                {
                    name = u.Name,
                    lastAction = "N/A", // placeholder until worker activity
                    time = "—"
                })
                .ToList();

            return Json(new { boxes, paternosters, reports, workers });
        }


        // GET: Reports
        public async Task<IActionResult> Index()
        {
            return View(await _context.Reports.ToListAsync());
        }

        // GET: Reports/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var report = await _context.Reports
                .FirstOrDefaultAsync(m => m.Id == id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        // GET: Reports/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Reports/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Type,Category,GeneratedAt")] Report report)
        {
            if (ModelState.IsValid)
            {
                _context.Add(report);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(report);
        }

        // GET: Reports/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var report = await _context.Reports.FindAsync(id);
            if (report == null)
            {
                return NotFound();
            }
            return View(report);
        }

        // POST: Reports/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Type,Category,GeneratedAt")] Report report)
        {
            if (id != report.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(report);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReportExists(report.Id))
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
            return View(report);
        }

        // GET: Reports/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var report = await _context.Reports
                .FirstOrDefaultAsync(m => m.Id == id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        // POST: Reports/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report != null)
            {
                _context.Reports.Remove(report);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReportExists(int id)
        {
            return _context.Reports.Any(e => e.Id == id);
        }
    }
}
