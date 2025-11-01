using Assesment.Data;
using Assesment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assesment.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId.Value);
            if (user?.UserRole != Role.Admin)
                return Unauthorized();

            var pendingExams = await _context.Exams.Where(e => e.Status == ExamStatus.Pending).ToListAsync();
            return View(pendingExams);
        }

        public async Task<IActionResult> ApproveExam(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId.Value);
            if (user?.UserRole != Role.Admin)
                return Unauthorized();

            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                exam.Status = ExamStatus.Approved;
                exam.ApprovedByUserId = userId.Value;
                exam.ApprovedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RejectExam(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId.Value);
            if (user?.UserRole != Role.Admin)
                return Unauthorized();

            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                exam.Status = ExamStatus.Rejected;
                exam.ApprovedByUserId = userId.Value;
                exam.ApprovedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Users()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId.Value);
            if (user?.UserRole != Role.Admin)
                return Unauthorized();

            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> ResetUser(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var admin = await _context.Users.FindAsync(userId.Value);
            if (admin?.UserRole != Role.Admin)
                return Unauthorized();

            var targetUser = await _context.Users.FindAsync(id);
            if (targetUser != null)
            {
                targetUser.LastLoginDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Users");
        }
    }
}