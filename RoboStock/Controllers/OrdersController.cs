using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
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
            // Dependency injection
            _context = context;
        }

        // GET: Orders/Index
        // Displays all orders with their respectful users and components for admins
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                .ToListAsync();

            return View(orders);
        }

        // GET: Orders/OrdersWorker
        // Displays all orders assigned to the logged-in warehouse-worker + a filter button to show all unnecesary completed orders
        public async Task<IActionResult> OrdersWorker(bool showCompleted = false)
        {
            var username = HttpContext.Session.GetString("UserName");
            var worker = await _context.Users
                .FirstOrDefaultAsync(u => u.Name == username);


            if (!showCompleted)
            {
                var workerOrders = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.Components)
                        .ThenInclude(co => co.Component)
                            .ThenInclude(c => c.Boxes)
                                .ThenInclude(b => b.Paternoster)
                    .Where(o => o.UserId == worker.Id && o.Status == Order.StatusList()[0])
                    .ToListAsync();

                ViewBag.ShowCompleted = showCompleted;
                return View(workerOrders);
            }
            else
            {
                var workerOrders = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.Components)
                        .ThenInclude(co => co.Component)
                            .ThenInclude(c => c.Boxes)
                                .ThenInclude(b => b.Paternoster)
                    .Where(o => o.UserId == worker.Id)
                    .ToListAsync();

                ViewBag.ShowCompleted = showCompleted;
                return View(workerOrders);
            }
        }

        // GET: Orders/GetOrderDetails/5
        // Loads all detailed info for an order like components, their requested amounts and related cabinets (so the workers doesn't need to search for so long or start remembering every component's location like a Dark Souls veteran)
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                        .ThenInclude(c => c.Boxes)
                            .ThenInclude(b => b.Paternoster)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return PartialView("_OrderDetailsPartial", order);
        }

        // POST: Orders/MarkAsCompleted/5
        // Updates the order's status, which results into subtracting the amount within the box, or adding to it, depending on the order type
        [HttpPost]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            foreach (var oc in order.Components)
            {
                var comp = oc.Component;
                if (comp == null) continue;

                if (order.Type == "Verdelen")
                {
                    // Restocking adds to stock
                    comp.Amount += oc.Quantity;
                }
                else
                {
                    // Collecting removes from stock
                    comp.Amount = Math.Max(0, comp.Amount - oc.Quantity);
                }
            }

            order.Status = Order.StatusList()[2];

            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET /Orders/GetReservationRows/5
        // Loads the form to select what the warehouse-worker is missing for their active orders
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

        //POST: Orders/MarkAsWaiting/5
        // Marks an order's status as waiting and stores a reservation for the needed components
        [HttpPost]
        public async Task<IActionResult> MarkAsWaiting(int id, [FromBody] JsonElement[] lines)
        {
            Console.WriteLine($"Received {lines.Length} lines");
            foreach (var i in lines)
            {
                int cmpId = i.GetProperty("componentId").GetInt32();
                int toReserve = i.GetProperty("toReserve").GetInt32();

                if (toReserve <= 0) continue;

                _context.Reservations.Add(new Reservation
                {
                    OrderId = id,
                    ComponentId = cmpId,
                    Amount = toReserve,
                    Status = Reservation.StatusList()[0]
                });
            }

            var order = await _context.Orders.FindAsync(id);
            order.Status = Order.StatusList()[1];
            var saved = await _context.SaveChangesAsync();
            Console.WriteLine($"Saved {saved} rows");
            return Ok();
        }

        // GET: Orders/Create
        // Loads the form for creating a new order + loads list of warehouse-workers and active component categories and corresponding types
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
        // Creates a new order from earlier requested info inside of the GET part
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int userId, string type, List<ComponentOrder> components)
        {
            if (components == null || components.Count == 0)
                return BadRequest("Geen componenten gevonden.");

            var order = new Order
            {
                UserId = userId,
                Type = type,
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

        // GET: Orders/GetComponentsForCategory
        // Collects all components for a dropdown list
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

        // GET: Orders/GetOrderWithComponents
        // Retrieves all components from a selected order
        [HttpGet]
        public async Task<IActionResult> GetOrderWithComponents(int id)
        {
            var order = await _context.Orders
        .Include(o => o.Components)
            .ThenInclude(co => co.Component)
        .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return Json(new
            {
                id = order.Id,
                userId = order.UserId,
                type = order.Type,
                components = order.Components.Select(co => new
                {
                    quantity = co.Quantity,
                    category = co.Component.Category,
                    componentId = co.ComponentId,
                    componentType = co.Component.Type
                }).ToList(),
                categories = await _context.Components
                    .Select(c => c.Category)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync()
            });
        }

        // GET: Orders/EditModal/5
        // Loads the order + associated components into modal for editing + list loads
        public async Task<IActionResult> EditModal(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Components)
                    .ThenInclude(co => co.Component)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);

            ViewBag.Categories = await _context.Components
                .Select(c => c.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            if (order == null) return NotFound();

            var workers = await _context.Users
                .Where(u => u.AccessLevel == AccessLevel.Worker)
                .ToListAsync();

            ViewBag.Users = new SelectList(workers, "Id", "Name", order.UserId);
            return PartialView("_OrderEditPartial", order);
        }

        // POST: Order/EditSave
        // Saves edits from the modal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSave(int Id, int UserId, List<ComponentOrder> components)
        {
            if (components == null)
                return BadRequest("Geen componenten ontvangen.");

            var order = await _context.Orders
                .Include(o => o.Components)
                .FirstOrDefaultAsync(o => o.Id == Id);

            if (order == null)
                return NotFound();

            order.UserId = UserId;

            var postedIds = components
                .Where(c => c.ComponentId != 0 && c.Quantity > 0)
                .Select(c => c.ComponentId)
                .ToList();

            var toRemove = order.Components
                .Where(c => !postedIds.Contains(c.ComponentId))
                .ToList();

            if (toRemove.Any())
                _context.ComponentOrder.RemoveRange(toRemove);

            foreach (var posted in components)
            {
                if (posted.ComponentId == 0 || posted.Quantity <= 0)
                    continue;

                var existing = order.Components.FirstOrDefault(c => c.ComponentId == posted.ComponentId);
                if (existing != null)
                {
                    existing.Quantity = posted.Quantity;
                }
                else
                {
                    order.Components.Add(new ComponentOrder
                    {
                        OrderId = order.Id,
                        ComponentId = posted.ComponentId,
                        Quantity = posted.Quantity
                    });
                }
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        // POST: Orders/Delete/5
        // Deletes the order by Id
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Order deleted successfully" });
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
