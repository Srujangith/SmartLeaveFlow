using Microsoft.AspNetCore.Mvc;
using SmartLeaveFlow.Data;

namespace SmartLeaveFlow.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();
            ViewBag.TotalLeaves = _context.LeaveRequests.Count();

            ViewBag.PendingLeaves = _context.LeaveRequests.Count(x => x.Status == "Pending");

            ViewBag.Pending = _context.LeaveRequests.Count(x => x.Status == "Pending");
            ViewBag.Approved = _context.LeaveRequests.Count(x => x.Status == "Approved");
            ViewBag.Rejected = _context.LeaveRequests.Count(x => x.Status == "Rejected");

            return View();
        }
    }
}