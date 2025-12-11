using HRMS.Web.Data;
using HRMS.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HRMS.Web.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LeaveController> _logger;

        public LeaveController(ApplicationDbContext context, ILogger<LeaveController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            
            if (employee == null) return NotFound();

            var leaveBalance = new Dictionary<string, int>
            {
                { "Annual Leave", 20 },
                { "Sick Leave", 10 },
                { "Emergency Leave", 5 },
                { "Maternity Leave", 90 }
            };

            var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.EmployeeId == employee.EmployeeId)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();

            ViewBag.LeaveBalance = leaveBalance;
            ViewBag.LeaveRequests = leaveRequests;
            ViewBag.EmployeeId = employee.EmployeeId;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestLeave(LeaveRequestViewModel model)
        {
            if (!ModelState.IsValid) return RedirectToAction(nameof(Index));

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            if (employee == null) return NotFound();

            var overlapping = await _context.LeaveRequests
                .AnyAsync(lr => lr.EmployeeId == employee.EmployeeId && 
                    lr.Status == "Pending" &&
                    (model.StartDate <= lr.EndDate && model.EndDate >= lr.StartDate));

            if (overlapping)
            {
                TempData["ErrorMessage"] = "You have a pending leave request for overlapping dates.";
                return RedirectToAction(nameof(Index));
            }

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = employee.EmployeeId,
                LeaveType = model.LeaveType,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Reason = model.Reason,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };

            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Leave request submitted successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Manager,HRAdmin,SystemAdmin")]
        public async Task<IActionResult> Approvals()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var manager = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            if (manager == null) return NotFound();

            var teamLeaveRequests = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
                .Where(lr => _context.Employees
                    .Any(e => e.EmployeeId == lr.EmployeeId && e.ManagerId == manager.EmployeeId))
                .Where(lr => lr.Status == "Pending")
                .OrderBy(lr => lr.StartDate)
                .ToListAsync();

            return View(teamLeaveRequests);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,HRAdmin,SystemAdmin")]
        public async Task<IActionResult> ApproveLeave(int leaveRequestId, string decision)
        {
            var leaveRequest = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .FirstOrDefaultAsync(lr => lr.LeaveRequestId == leaveRequestId);
            if (leaveRequest == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var approver = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            
            var isAuthorized = leaveRequest.Employee.ManagerId == approver?.EmployeeId ||
                              User.IsInRole("HRAdmin") || User.IsInRole("SystemAdmin");
            if (!isAuthorized) return Forbid();

            leaveRequest.Status = decision == "approve" ? "Approved" : "Rejected";
            leaveRequest.ApprovalDate = DateTime.UtcNow;
            leaveRequest.ApprovedBy = approver?.EmployeeId;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Leave request {leaveRequest.Status.ToLower()} successfully!";
            return RedirectToAction(nameof(Approvals));
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            if (employee == null) return NotFound();

            var leaveHistory = await _context.LeaveRequests
                .Where(lr => lr.EmployeeId == employee.EmployeeId)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();

            return View(leaveHistory);
        }

        [HttpGet]
        public async Task<IActionResult> Balance()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
            if (employee == null) return NotFound();

            var balance = new Dictionary<string, int>
            {
                { "Annual Leave", 20 },
                { "Sick Leave", 10 },
                { "Emergency Leave", 5 },
                { "Maternity Leave", 90 }
            };

            return View(balance);
        }
    }
}