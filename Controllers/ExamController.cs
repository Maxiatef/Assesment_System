using Assesment.Data;
using Assesment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assesment.Controllers
{
    public class ExamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExamController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId.Value);
            if (user?.UserRole != Role.Student)
                return Unauthorized();

            var exams = await _context.Exams.Where(e => e.Status == ExamStatus.Approved).ToListAsync();
            return View(exams);
        }

        public async Task<IActionResult> TakeExam(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var exam = await _context.Exams.FindAsync(id);
            if (exam == null || exam.Status != ExamStatus.Approved)
                return NotFound();

            // Check if already taken
            var existingResult = await _context.ExamResults.FirstOrDefaultAsync(er => er.StudentId == userId.Value && er.ExamId == id);
            if (existingResult != null)
                return RedirectToAction("Result", new { id = existingResult.Id });

            ViewBag.Exam = exam;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitExam(int examId, int score)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null)
                return NotFound();

            var result = new ExamResult
            {
                StudentId = userId.Value,
                ExamId = examId,
                Score = score,
                CompletedDate = DateTime.Now
            };

            _context.ExamResults.Add(result);
            await _context.SaveChangesAsync();

            return RedirectToAction("Result", new { id = result.Id });
        }

        public async Task<IActionResult> Result(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var result = await _context.ExamResults
                .Include(er => er.Exam)
                .Include(er => er.Student)
                .FirstOrDefaultAsync(er => er.Id == id && er.StudentId == userId.Value);

            if (result == null)
                return NotFound();

            // Get all results for this exam with Student navigation property loaded
            var allResults = await _context.ExamResults
                .Include(er => er.Student)
                .Where(er => er.ExamId == result.ExamId)
                .OrderByDescending(er => er.Score)
                .ThenBy(er => er.CompletedDate)
                .ToListAsync();

            var rank = allResults.FindIndex(r => r.Id == result.Id) + 1;
            var totalStudents = allResults.Count;

            string rankTitle = "";
            if (rank <= 50)
                rankTitle = "Platinum";
            else if (rank <= 200)
                rankTitle = "Gold";
            else
                rankTitle = "No Rank";

            ViewBag.Rank = rank;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.RankTitle = rankTitle;
            ViewBag.AllResults = allResults.Select(r => new
            {
                Name = r.Student?.Name ?? "Unknown",
                r.Score,
                Rank = allResults.IndexOf(r) + 1
            }).ToList();

            return View(result);
        }
    }
}