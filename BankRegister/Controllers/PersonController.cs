
using BankRegister.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankRegister.Controllers
{
    public class PersonController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PersonController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Index (Register + Grid)
        public async Task<IActionResult> Index()
        {
            var persons = await _context.Persons.Where(p => !p.IsDeleted).ToListAsync();
            return View(persons);
        }

        // POST: Index (Save user registration)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Person person)
        {
            if (ModelState.IsValid)
            {
                _context.Add(person);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Registration successful!";
                return RedirectToAction("Login");
            }

            var persons = await _context.Persons.Where(p => !p.IsDeleted).ToListAsync();
            return View(persons);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var person = await _context.Persons.FindAsync(id);
            if (person == null) return NotFound();

            return View(person);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Person person)
        {
            if (id != person.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(person);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Persons.Any(e => e.Id == person.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(person);
        }

        // POST: Delete (Soft delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person != null)
            {
                person.IsDeleted = true;
                _context.Update(person);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Persons
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && !u.IsDeleted);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserRole", user.Role);

                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard");
                else if (user.Role == "Staff")
                    return RedirectToAction("StaffDashboard");
                else
                    return RedirectToAction("UserDashboard");
            }

            ViewBag.Error = "Invalid login credentials!";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Dashboards
        public IActionResult AdminDashboard()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login");
            return View();
        }

        public IActionResult StaffDashboard()
        {
            if (HttpContext.Session.GetString("UserRole") != "Staff")
                return RedirectToAction("Login");
            return View();
        }

        public IActionResult UserDashboard()
        {
            if (HttpContext.Session.GetString("UserRole") != "User")
                return RedirectToAction("Login");
            return View();
        }
    }
}
























//using BankRegister.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace BankRegister.Controllers
//{
//    public class PersonController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public PersonController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Index (List all non-deleted users)
//        public async Task<IActionResult> Index()
//        {
//            var persons = await _context.Persons
//                                .Where(p => !p.IsDeleted)
//                                .ToListAsync();
//            return View(persons);
//        }

//        // GET: Register
//        public IActionResult Register()
//        {
//            return View();
//        }

//        // POST: Register
//        [HttpPost]
//        public async Task<IActionResult> Register(Person person)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(person);
//                await _context.SaveChangesAsync();
//                TempData["SuccessMessage"] = "Registration successful!";
//                return RedirectToAction("Login");
//            }
//            return View(person);
//        }

//        // GET: Login
//        public IActionResult Login()
//        {
//            return View();
//        }

//        // POST: Login
//        [HttpPost]
//        public async Task<IActionResult> Login(string email, string password)
//        {
//            var user = await _context.Persons
//                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && !u.IsDeleted);

//            if (user != null)
//            {
//                HttpContext.Session.SetString("UserId", user.Id.ToString());
//                HttpContext.Session.SetString("UserRole", user.Role);

//                // Redirect based on role
//                if (user.Role == "Admin")
//                    return RedirectToAction("AdminDashboard");
//                else if (user.Role == "Staff")
//                    return RedirectToAction("StaffDashboard");
//                else
//                    return RedirectToAction("UserDashboard");
//            }

//            ViewBag.Error = "Invalid login credentials!";
//            return View();
//        }

//        // LOGOUT
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            return RedirectToAction("Login");
//        }

//        // Admin Dashboard
//        public IActionResult AdminDashboard()
//        {
//            if (HttpContext.Session.GetString("UserRole") != "Admin")
//                return RedirectToAction("Login");

//            return View();
//        }

//        // Staff Dashboard
//        public IActionResult StaffDashboard()
//        {
//            if (HttpContext.Session.GetString("UserRole") != "Staff")
//                return RedirectToAction("Login");

//            return View();
//        }

//        // User Dashboard
//        public IActionResult UserDashboard()
//        {
//            if (HttpContext.Session.GetString("UserRole") != "User")
//                return RedirectToAction("Login");

//            return View();
//        }

//        // GET: Edit
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var person = await _context.Persons.FindAsync(id);
//            if (person == null) return NotFound();

//            return View(person);
//        }

//        // POST: Edit
//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, Person person)
//        {
//            if (id != person.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(person);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Persons.Any(e => e.Id == person.Id))
//                        return NotFound();
//                    else
//                        throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            return View(person);
//        }

//        // POST: Delete (Soft delete)
//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var person = await _context.Persons.FindAsync(id);
//            if (person != null)
//            {
//                person.IsDeleted = true;
//                _context.Update(person);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}



























//using BankRegister.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace BankRegister.Controllers
//{
//    public class PersonController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public PersonController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Index (list all non-deleted users)
//        public async Task<IActionResult> Index()
//        {
//            var persons = await _context.Persons
//                                .Where(p => !p.IsDeleted)
//                                .ToListAsync();
//            return View(persons);
//        }

//        // POST: Create/Register new user
//        [HttpPost]
//        public async Task<IActionResult> Create([Bind("Name,Mobile,Email,Password,Gender,Role")] Person person)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(person);
//                await _context.SaveChangesAsync();

//                TempData["SuccessMessage"] = "Registered successfully! Please login.";

//                return RedirectToAction(nameof(Login));
//            }
//            var persons = await _context.Persons.Where(p => !p.IsDeleted).ToListAsync();
//            return View("Index", persons);
//        }

//        // GET: Login page
//        [HttpGet]
//        public IActionResult Login()
//        {
//            return View();
//        }

//        // POST: Login
//        [HttpPost]
//        public async Task<IActionResult> Login(string email, string password)
//        {
//            var user = await _context.Persons
//                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && !u.IsDeleted);

//            if (user == null)
//            {
//                ViewBag.Error = "Invalid credentials!";
//                return View();
//            }

//            // Save role & name in session
//            HttpContext.Session.SetString("Role", user.Role);
//            HttpContext.Session.SetString("UserName", user.Name);

//            // Redirect based on role
//            if (user.Role == "Admin")
//                return RedirectToAction("AdminDashboard", "Home");
//            else if (user.Role == "Staff")
//                return RedirectToAction("StaffDashboard", "Home");
//            else
//                return RedirectToAction("UserDashboard", "Home");
//        }

//        // Logout
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            return RedirectToAction("Login");
//        }

//        // GET: Edit
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var person = await _context.Persons.FindAsync(id);
//            if (person == null) return NotFound();

//            return View(person);
//        }

//        // POST: Edit
//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Mobile,Email,Password,Gender,Role,IsDeleted")] Person person)
//        {
//            if (id != person.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(person);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Persons.Any(e => e.Id == person.Id))
//                        return NotFound();
//                    else
//                        throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            return View(person);
//        }

//        // Soft Delete
//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var person = await _context.Persons.FindAsync(id);
//            if (person != null)
//            {
//                person.IsDeleted = true;
//                _context.Update(person);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}





























//using BankRegister.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace BankRegister.Controllers
//{
//    public class PersonController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public PersonController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Index
//        public async Task<IActionResult> Index()
//        {
//            var persons = await _context.Persons
//                                .Where(p => !p.IsDeleted)
//                                .ToListAsync();
//            return View(persons);
//        }

//        // POST: Create
//        [HttpPost]
//        public async Task<IActionResult> Create([Bind("Name,Mobile,Email,Gender")] Person person)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(person);
//                await _context.SaveChangesAsync();

//                // ✅ Add success message
//                TempData["SuccessMessage"] = "Saved successfully!";

//                return RedirectToAction(nameof(Index));
//            }
//            var persons = await _context.Persons.Where(p => !p.IsDeleted).ToListAsync();
//            return View("Index", persons);
//        }

//        // GET: Edit
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var person = await _context.Persons.FindAsync(id);
//            if (person == null) return NotFound();

//            return View(person);
//        }

//        // POST: Edit
//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Mobile,Email,Gender,IsDeleted")] Person person)
//        {
//            if (id != person.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(person);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Persons.Any(e => e.Id == person.Id))
//                        return NotFound();
//                    else
//                        throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            return View(person);
//        }

//        // Soft Delete
//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var person = await _context.Persons.FindAsync(id);
//            if (person != null)
//            {
//                person.IsDeleted = true;
//                _context.Update(person);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}










































































