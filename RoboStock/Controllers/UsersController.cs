using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using RoboStock.Data;
using RoboStock.Models;

namespace RoboStock.Controllers
{
    public class UsersController : Controller
    {
        private readonly RoboStockDB _context;

        public UsersController(RoboStockDB context)
        {
            // Dependency injection
            _context = context;
        }

        // GET: Login
        // Displays the login page
        public IActionResult Login()
        {
            return View();
        }

        // POST: Users/Login
        // Create a cookie, autherizing a user by their name and password if it's in the database
        [HttpPost]
        public async Task<IActionResult> Login(User model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users
                    .SingleOrDefaultAsync(u => u.Name == model.Name);

                // Check if the user exists and if the password is correct
                if (user == null || user.Password != model.Password)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Uw ingevulde login gegevens kloppen niet, probeer het opnieuw."
                    );
                    return View(model);
                }

                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("AccessLevel", user.AccessLevel.ToString());

                if (user.AccessLevel == AccessLevel.Administrator)
                    return RedirectToAction("Dashboard", "Reports");

                if (user.AccessLevel == AccessLevel.Worker)
                    return RedirectToAction("OrdersWorker", "Orders");
                else
                {
                    // fallback, if something fucked with the roll
                    ModelState.AddModelError("", "Onbekend gebruikersniveau, neem contact op met de beheerder.");
                    return View(model);
                }
            }

            return View(model);
        }

        // GET: Users/Logout
        // Clears the cookie and goes back to the login page
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Users");
        }

        // GET: Users
        // Collects all users
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: Users/Settings
        // Goes to the settings page (actually just shows what kind of account it is and info about it... I didn't know what else to call it)
        public IActionResult Settings()
        {
            return View();
        }

        // GET: Users/Create
        // Sets up the form for a new user
        public IActionResult Create()
        {
            // Build dropdown list for AccessLevel enum
            ViewData["AccessLevels"] = Enum.GetValues(typeof(AccessLevel))
                .Cast<AccessLevel>()
                .Select(a => new SelectListItem
                {
                    Value = a.ToString(),
                    Text = a.ToString(),
                    Selected = a == AccessLevel.Worker
                })
                .ToList();

            return View();
        }

        // POST: Users/Create
        // Admin can create a new user based on a filled in form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Password,AccessLevel")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["AccessLevels"] = Enum.GetValues(typeof(AccessLevel))
                .Cast<AccessLevel>()
                .Select(a => new SelectListItem
                {
                    Value = a.ToString(),
                    Text = a.ToString(),
                    Selected = a == user.AccessLevel
                })
                .ToList();

            return View(user);
        }

        // GET: Users/Edit/5
        // Set up for edit of the selected user
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewData["AccessLevels"] = Enum.GetValues(typeof(AccessLevel))
               .Cast<AccessLevel>()
               .Select(a => new SelectListItem
               {
                   Value = a.ToString(),
                   Text = a.ToString(),
                   Selected = a == user.AccessLevel
               })
               .ToList();

            return View(user);
        }

        // POST: Users/Edit/5
        // Updates user based on edited data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Password,AccessLevel")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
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

            ViewData["AccessLevels"] = Enum.GetValues(typeof(AccessLevel))
            .Cast<AccessLevel>()
            .Select(a => new SelectListItem
            {
                Value = a.ToString(),
                Text = a.ToString(),
                Selected = a == user.AccessLevel
            })
            .ToList();

            return View(user);
        }

        // POST: Users/Delete/5
        // Deletes a user by their Id
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
