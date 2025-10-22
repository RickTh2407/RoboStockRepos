using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoboStock.Data;
using RoboStock.Models;

namespace RoboStock.Controllers
{
    public class OrdersController : Controller
    {
        private readonly RoboStockDB _context;

        public OrdersController(RoboStockDB context)
        {
            _context = context;
        }

        // GET: Orders/Index
        public async Task<IActionResult> Index()
        {
            var roboStockDB = _context.Orders.Include(o => o.User);
            return View(await roboStockDB.ToListAsync());
        }

        // GET: Orders/OrdersWorker
        public async Task<IActionResult> OrdersWorker()
        {
            var username = HttpContext.Session.GetString("UserName");
            var worker = await _context.Users
                .FirstOrDefaultAsync(u => u.Name == username);

            var workerOrders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                .Where(o => o.UserId == worker.Id)
                .ToListAsync();

            return View(workerOrders);
        }

        // GET: Orders/GetOrderDetails/5
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                        .ThenInclude(c => c.Boxes)
                            .ThenInclude(b => b.Paternoster)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return PartialView("_OrderDetailsPartial", order);
        }

        // POST: Orders/MarkAsCompleted/5
        [HttpPost]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = Order.StatusList()[2];
            await _context.SaveChangesAsync();

            return Ok();
        }
        
        // GET /Orders/GetReservationRows/5
        public async Task<IActionResult> GetReservationRows(int id)
        {
            var rows = await _context.ComponentOrder
                .Include(co => co.Component)
                .Where(co => co.OrderId == id)
                .Select(co => (dynamic)new
                {
                    co.ComponentId,
                    Component = co.Component.Category + " - " + co.Component.Type,
                    Needed = co.Quantity
                })
                .ToListAsync();

            return PartialView("_ReservationRowsPartial", rows);
        }

        // POST: Orders/MarkAsWaiting/5
        [HttpPost]
        public async Task<IActionResult> MarkAsWaiting(int id,
                          [FromBody] IEnumerable<dynamic> lines)
        {
            foreach (var l in lines)
            {
                int cmpId = (int)l.componentId;
                int toReserve = (int)l.toReserve;

                if (toReserve <= 0) continue;

                // create the reservation
                var reservation = new Reservation
                {
                    OrderId = id,
                    ComponentId = cmpId,
                    Amount = toReserve,
                    Status = Reservation.StatusList()[0]
                };

                _context.Reservations.Add(reservation);
            }

            // mark order status
            var order = await _context.Orders.FindAsync(id);
            order.Status = Order.StatusList()[1];

            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create()
        {
            var worker = await _context.Users
                .Where(c => c.AccessLevel == AccessLevel.Worker)
                .OrderBy(c => c.Id)
                .ToListAsync();

            ViewData["Users"] = new SelectList(worker, "Id", "Name");

            ViewData["Categories"] = await _context.Components
                .Select(c => c.Category)
                .Distinct()
                .ToListAsync();

            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int userId, List<ComponentOrder> components)
        {
            if (components == null || components.Count == 0)
                return BadRequest("Geen componenten gevonden.");

            var order = new Order
            {
                UserId = userId,
                Status = Order.StatusList()[0],
                Components = new List<ComponentOrder>()
            };

            foreach (var posted in components)
            {
                if (posted.ComponentId == 0 || posted.Quantity <= 0)
                    continue;

                order.Components.Add(new ComponentOrder
                {
                    ComponentId = posted.ComponentId,
                    Quantity = posted.Quantity
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> GetComponentsForCategory(string category)
        {
            if (string.IsNullOrEmpty(category))
                return Json(new List<object>());

            var comps = await _context.Components
                .Where(c => c.Category == category)
                .Select(c => new { id = c.Id, type = c.Type }) // id + display text
                .Distinct()
                .ToListAsync();

            return Json(comps);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", order.UserId);
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Status,UserId")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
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
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", order.UserId);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
