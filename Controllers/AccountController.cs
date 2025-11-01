using Assesment.Data;
using Assesment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assesment.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View();
            }

            // Simple password check (in real app, use hashing)
            if (user.PasswordHash != password) // Assuming plain text for demo
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View();
            }

            // Check if inactive for 30 days
            if (user.LastLoginDate.HasValue && (DateTime.Now - user.LastLoginDate.Value).TotalDays > 30)
            {
                ModelState.AddModelError("", "Your account has been inactive for more than 30 days. Please contact the admin to retrieve your account.");
                return View();
            }

            // Update last login
            user.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            // Store user in session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.UserRole.ToString());

            if (user.UserRole == Role.Admin)
                return RedirectToAction("Index", "Admin");
            else if (user.UserRole == Role.Teacher)
                return RedirectToAction("Index", "Teacher");
            else
                return RedirectToAction("Index", "Exam");

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(string name, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View();
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View();
            }

            // Check if email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email is already registered.");
                return View();
            }

            // Create new student account
            var newUser = new User
            {
                Name = name,
                Email = email,
                PasswordHash = password, // In production, use proper password hashing
                UserRole = Role.Student,
                LastLoginDate = DateTime.Now
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Auto login after signup
            HttpContext.Session.SetInt32("UserId", newUser.Id);
            HttpContext.Session.SetString("UserRole", newUser.UserRole.ToString());

            return RedirectToAction("Index", "Exam");
        }
    }
}