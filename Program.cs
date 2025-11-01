using Assesment.Data;
using Assesment.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    if (!context.Users.Any())
    {
        context.Users.AddRange(
            new User { Name = "Admin User", Email = "admin@example.com", PasswordHash = "admin123", UserRole = Role.Admin, LastLoginDate = DateTime.Now },
            new User { Name = "Teacher User", Email = "teacher@example.com", PasswordHash = "teacher123", UserRole = Role.Teacher, LastLoginDate = DateTime.Now },
            new User { Name = "Student 1", Email = "student1@example.com", PasswordHash = "student123", UserRole = Role.Student, LastLoginDate = DateTime.Now },
            new User { Name = "Student 2", Email = "student2@example.com", PasswordHash = "student123", UserRole = Role.Student, LastLoginDate = DateTime.Now },
            new User { Name = "Student 3", Email = "student3@example.com", PasswordHash = "student123", UserRole = Role.Student, LastLoginDate = DateTime.Now }
        );
        context.SaveChanges();
    }

    if (!context.Exams.Any())
    {
        var teacher = context.Users.First(u => u.UserRole == Role.Teacher);
        context.Exams.AddRange(
            new Exam { Title = "Math Exam 1", Description = "Basic Math", FilePath = "exams/math1.docx", CreatedByUserId = teacher.Id, Status = ExamStatus.Approved },
            new Exam { Title = "Science Exam 1", Description = "Basic Science", FilePath = "exams/science1.docx", CreatedByUserId = teacher.Id, Status = ExamStatus.Approved },
            new Exam { Title = "History Exam 1", Description = "World History", FilePath = "exams/history1.docx", CreatedByUserId = teacher.Id, Status = ExamStatus.Pending }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
