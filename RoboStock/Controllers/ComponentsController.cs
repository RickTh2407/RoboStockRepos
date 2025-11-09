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
    public class ComponentsController : Controller
    {
        private readonly RoboStockDB _context;

        public ComponentsController(RoboStockDB context)
        {
            // Dependency injection
            _context = context;
        }

        // GET: Components

        public async Task<IActionResult> Index()
        {
            var roboStockDB = _context.Components;
            ViewBag.Categories = Component.CategoryListed();
            ViewBag.Types = Component.TypeListed;
            return View(await roboStockDB.ToListAsync());
        }

        // GET: Components/GetComponentDetails
        // Returns specific component data used in modals
        public async Task<IActionResult> GetComponentDetails(int id)
        {
            var component = await _context.Components
                .FirstOrDefaultAsync(c => c.Id == id);

            if (component == null) return NotFound();

            return PartialView("_ComponentDetailsPartial", component);
        }

        // GET: Components/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var component = await _context.Components
                .FirstOrDefaultAsync(m => m.Id == id);
            if (component == null)
            {
                return NotFound();
            }

            return View(component);
        }

        // GET: Components/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Components
                .Select(c => c.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return View(categories);
        }

        // POST: Components/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Component component)
        {
            if (!ModelState.IsValid)
                return View(await _context.Components.Select(c => c.Category).Distinct().ToListAsync());

            _context.Components.Add(component);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Components/GetTypesByCategory
        // Returns a JSON list of component types belonging to the associated category (it's hard to use a list for a list item, so i had to go with Json dictionaries)
        [HttpGet]
        public async Task<IActionResult> GetTypesByCategory(string category)
        {
            var types = await _context.Components
                .Where(c => c.Category == category)
                .Select(c => c.Type)
                .Distinct()
                .ToListAsync();

            return Json(types);
        }

        // POST: Components/AddCategory
        // Creates a new category
        public async Task<IActionResult> AddCategory([FromBody] string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return BadRequest("Categorie mag niet leeg zijn.");

            bool exists = await _context.Components.AnyAsync(c => c.Category == category);
            if (!exists)
            {
                var newCategory = new Component
                {
                    Category = category,
                    Type = "-",
                    Amount = 0
                };
                _context.Components.Add(newCategory);
                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        //POST: Components/AddType
        //Adds a new type to an existing category
        [HttpPost]
        public async Task<IActionResult> AddType([FromBody] dynamic data)
        {
            string category = data.category;
            string type = data.type;

            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(type))
                return BadRequest("Categorie of type is leeg.");

            bool exists = await _context.Components.AnyAsync(c => c.Category == category && c.Type == type);
            if (!exists)
            {
                var newType = new Component
                {
                    Category = category,
                    Type = type,
                    Amount = 0
                };
                _context.Components.Add(newType);
                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        // GET: Components/LoadData
        // Loads categories and types for dropdowns within modals (Yes, i wanted to try something fancy)
        private async Task LoadData(Component? component = null)
        {
            ViewBag.Categories = await _context.Components
                .Select(c => c.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Types = await _context.Components
                .Select(c => c.Type)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
        }

        // POST: Components/CreateComponentModal
        // Adds new component to form within modal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateComponentModal(Component model)
        {
            //fallback to LoadData
            if (!ModelState.IsValid)
            {
                await LoadData();
                return BadRequest(ModelState);
            }

            _context.Components.Add(model);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // GET: Components/Edit/5
        // Opens the edit view + dropdown data will be loaded
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var component = await _context.Components.FindAsync(id);
            if (component == null) return NotFound();

            await LoadData(component);
            return View(component);
        }

        // POST: Components/Edit/5
        // Updates a component's category, type or amount (Sidenote: Amount is practicly automatic and is only meant for "whoops, i stole a screw" (typical ADHD) or if something didn't save)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Category,Type,Amount")] Component component)
        {
            if (id != component.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadData(component);
                return View(component);
            }

            try
            {
                _context.Update(component);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComponentExists(component.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Components/Delete/5
        // Removes a component by Id
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var component = await _context.Components.FindAsync(id);
            if (component != null)
            {
                _context.Components.Remove(component);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ComponentExists(int id)
        {
            return _context.Components.Any(e => e.Id == id);
        }
    }
}
