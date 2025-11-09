using System;
using System.Collections.Generic;
using System.Diagnostics;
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
            // Dependency injection
            _context = context;
        }

        // GET: Reports/Dashboard
        // DIsplays the dashboard for admins and already has the base for a report function
        public IActionResult Dashboard()
        {
            var report = new Report
            {
                Name = "Administrator Dashboard",
                GeneratedAt = DateTime.Now
            };
            return View(report);
        }

        // GET: Reports/GetDashboardData
        // Collects dashboard data like boxes which are in low stock and the 10 most recent reservations + JSON for live-updated dashboard while work is being done
        [HttpGet]
        public IActionResult GetDashboardData()
        {
            // Dashboard for low boxes
            var lowStockBoxes = _context.Boxes
                .Include(b => b.Component)
                .Include(b => b.Paternoster)
                .Where(b => b.Component.Amount <= b.MinCapacity)
                .Select(b => new
                {
                    BoxId = b.Id,
                    CabinetLocation = b.Paternoster.Location,
                    Position = b.Position,
                    Component = b.Component.Category + " - " + b.Component.Type,
                    Quantity = b.Component.Amount
                })
                .ToList();

            // Dashboard for 10 recent reservations
            var recentReservations = _context.Reservations
               .Include(r => r.Component)
               .Include(r => r.Order)
               .OrderByDescending(r => r.Id)
               .Take(10)
               .Select(r => new
               {
                   r.Id,
                   Component = r.Component.Category + " - " + r.Component.Type,
                   r.Amount,
                   Status = r.Status,
                   OrderId = r.OrderId
               })
               .ToList();

            return Json(new
            {
                boxes = lowStockBoxes,
                reservations = recentReservations
            });
        }

        // Everything below is for a possible Reports tab, but since i didn't have the time to make one, let's just keep this commented... till i ever want to finish this

        //// GET: Reports
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Reports.ToListAsync());
        //}

        //// GET: Reports/Details/5
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var report = await _context.Reports
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (report == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(report);
        //}

        //// GET: Reports/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: Reports/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Type,Category,GeneratedAt")] Report report)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(report);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(report);
        //}

        //// GET: Reports/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var report = await _context.Reports.FindAsync(id);
        //    if (report == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(report);
        //}

        //// POST: Reports/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Type,Category,GeneratedAt")] Report report)
        //{
        //    if (id != report.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(report);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!ReportExists(report.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(report);
        //}

        //// GET: Reports/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var report = await _context.Reports
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (report == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(report);
        //}

        //// POST: Reports/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var report = await _context.Reports.FindAsync(id);
        //    if (report != null)
        //    {
        //        _context.Reports.Remove(report);
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool ReportExists(int id)
        //{
        //    return _context.Reports.Any(e => e.Id == id);
        //}
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
