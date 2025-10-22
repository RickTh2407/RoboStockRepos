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
    public class ReservationsController : Controller
    {
        private readonly RoboStockDB _context;

        public ReservationsController(RoboStockDB context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var list = await _context.Reservations
                .Include(r => r.Order)
                .Select(r => new
                {
                    Reservation = r,
                    Total = r.Amount
                })
                .ToListAsync();

            return View(list);
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Component)
                .Include(r => r.Order)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // GET: Reservations/ReservationDetails
        public async Task<IActionResult> GetReservationDetails(int id)
        {
            var rows = await _context.Reservations
                .Where(r => r.Id == id)
                .Include(r => r.Component)
                .ThenInclude(c => c.Boxes)
                .ThenInclude(b => b.Paternoster)
                .Select(r => new
                {
                     ComponentInfo = r.Component.Category + " - " + r.Component.Type,
                     Place = r.Component.Boxes.FirstOrDefault().Paternoster.Location + r.Component.Boxes.FirstOrDefault().Position,
                     Reserved = r.Amount
                })
                .ToListAsync();

            return PartialView("_ReservationDetailsPartial", rows);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsOrdered(int id)
        {
            var r = await _context.Reservations.FindAsync(id);
            if (r == null) return NotFound();

            r.Status = Reservation.StatusList()[1];
            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET: Reservations/Create
        public IActionResult Create()
        {
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name");
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Status");
            return View();
        }

        // POST: Reservations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Amount,OrderId,ComponentId,Status")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", reservation.ComponentId);
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Status", reservation.OrderId);
            return View(reservation);
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", reservation.ComponentId);
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Status", reservation.OrderId);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,OrderId,ComponentId,Status")] Reservation reservation)
        {
            if (id != reservation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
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
            ViewData["ComponentId"] = new SelectList(_context.Components, "Id", "Name", reservation.ComponentId);
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Status", reservation.OrderId);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Component)
                .Include(r => r.Order)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
