using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeaveFlow.Data;
using SmartLeaveFlow.Models;

namespace SmartLeaveFlow.Controllers
{
    public class LeaveController : Controller
    {
        private readonly AppDbContext _context;

        public LeaveController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.LeaveRequests.ToList();
            return View(data);
        }
        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(LeaveRequest leave)
        {
            

            
var employee = _context.Employees.FirstOrDefault(x => x.EmployeeId == leave.EmployeeId);

if (employee == null)
{
    ModelState.AddModelError("", "Employee not found");
    return View(leave);
}

int days = (leave.ToDate - leave.FromDate).Days + 1;

if (employee.LeaveBalance < days)
{
    ModelState.AddModelError("", "Not enough leave balance");
    return View(leave);
}if (employee.LeaveBalance < days)
            {
                ModelState.AddModelError("", "Not enough leave balance");
                return View(leave);
            }

            employee.LeaveBalance -= days;

            leave.Status = "Pending";

            _context.LeaveRequests.Add(leave);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Approve(int id)
        {
            _context.Database.ExecuteSqlRaw("EXEC sp_ApproveLeave @p0", id);

            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            var leave = _context.LeaveRequests.Find(id);
            leave.Status = "Rejected";
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Summary()
        {
            var data = _context.LeaveSummaries.ToList();
            return View(data);
        }




    }
}