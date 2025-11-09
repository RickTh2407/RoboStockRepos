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
            // Dependency injection
            _context = context;
        }

        // GET: Reservations
        // Collects all reservations and includes the possibility to see all finished up reservations
        public async Task<IActionResult> Index(bool showFinished = false)
        {
            if (!showFinished)
            {
                var reservations = await _context.Reservations
                    .Where(r => r.Status != Reservation.StatusList()[3])
                    .Include(r => r.Component)
                    .Include(r => r.Order)
                    .ToListAsync();

                ViewBag.AccessLevel = HttpContext.Session.GetString("AccessLevel") ?? "Worker";
                ViewBag.ShowFinished = showFinished;

                return View(reservations);
            }
            else
            {
                var reservations = await _context.Reservations
                    .Include(r => r.Component)
                    .Include(r => r.Order)
                    .ToListAsync();

                ViewBag.AccessLevel = HttpContext.Session.GetString("AccessLevel") ?? "Worker";
                ViewBag.ShowFinished = showFinished;

                return View(reservations);
            }     
        }

        // GET: Reservations/ReservationDetails
        // Collects reservations for display for a modal + option to show finished up reservations
        public async Task<IActionResult> GetReservationDetails(int id, bool showFinished = false)
        {
            if (!showFinished)
            {
                var reservations = await _context.Reservations
                    .Where(r => r.Id == id && r.Status != Reservation.StatusList()[3])
                    .Include(r => r.Order)
                    .Include(r => r.Component)
                        .ThenInclude(c => c.Boxes)
                        .ThenInclude(b => b.Paternoster)
                    .ToListAsync();

                ViewBag.AccessLevel = HttpContext.Session.GetString("AccessLevel");
                ViewBag.ShowFinished = showFinished;

                return PartialView("_ReservationDetailsPartial", reservations);
            }
            else
            {
                var reservations = await _context.Reservations
                    .Where(r => r.Id == id)
                    .Include(r => r.Order)
                    .Include(r => r.Component)
                        .ThenInclude(c => c.Boxes)
                        .ThenInclude(b => b.Paternoster)
                    .ToListAsync();

                ViewBag.AccessLevel = HttpContext.Session.GetString("AccessLevel");
                ViewBag.ShowFinished = showFinished;

                return PartialView("_ReservationDetailsPartial", reservations);
            }
        }

        // GET: Reservations/GetReservationStatus
        // Get the status and accessLevel for display purposes (json again for live-updates)
        [HttpGet]
        public async Task<IActionResult> GetReservationStatus(int id)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            var access = HttpContext.Session.GetString("AccessLevel") ?? "Worker";

            return Json(new
            {
                status = reservation.Status,
                accessLevel = access
            });
        }

        // POST: Reservations/MarkAsOrdered
        // Change status of reservation to 'ordered'
        [HttpPost]
        public async Task<IActionResult> MarkAsOrdered(int id)
        {
            var reservation = await _context.Reservations
                .Where(r => r.OrderId == id)
                .ToListAsync();

            foreach (var r in reservation)
                r.Status = Reservation.StatusList()[1];

            await _context.SaveChangesAsync();
            return Ok();
        }

        // POST: MarkAsArrived
        // Change status of reservation to 'arrived'
        [HttpPost]
        public async Task<IActionResult> MarkAsArrived(int id)
        {
            var reservation = await _context.Reservations
                .Where(r => r.OrderId == id)
                .ToListAsync();

            foreach (var r in reservation)
                r.Status = Reservation.StatusList()[2];

            await _context.SaveChangesAsync();
            return Ok();
        }

        // POST: MarkAsFinished
        // Change status of reservation to 'finished'
        [HttpPost]
        public async Task<IActionResult> MarkAsFinished(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Component)
                .Where(r => r.OrderId == id)
                .ToListAsync();

            foreach (var r in reservation)
            {
                r.Status = Reservation.StatusList()[3];

                // Add arrived amount to component stock
                if (r.Component != null)
                {
                    r.Component.Amount += r.Amount;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        // POST: Reservations/Create
        // can be deleted??? ♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫♫????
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
    }
}
