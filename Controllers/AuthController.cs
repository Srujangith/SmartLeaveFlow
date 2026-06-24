using Microsoft.AspNetCore.Mvc;
using SmartLeaveFlow.Data;
using SmartLeaveFlow.Models;
using SmartLeaveFlow.Models.ViewModels;

namespace SmartLeaveFlow.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new Employee
            {
                FullName = vm.FullName,
                Email = vm.Email,
                Password = vm.Password, 
                Role = vm.Role
            };

            _context.Employees.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // LOGIN
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            var user = _context.Employees
                .FirstOrDefault(x => x.Email == vm.Email && x.Password == vm.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid credentials";
                return View(vm);
            }

            HttpContext.Session.SetString("UserId", user.EmployeeId.ToString());
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("Name", user.FullName);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}