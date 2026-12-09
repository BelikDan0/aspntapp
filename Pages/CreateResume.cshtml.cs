using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; // <-- Добавлено
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Models;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

[Authorize]
public class CreateResumeModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager; // <-- Добавлено

    // Обновленный конструктор
    public CreateResumeModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager) 
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty] public string Name { get; set; } = "";
    [BindProperty] public string Phone { get; set; } = "";
    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string City { get; set; } = "";
    [BindProperty] public string Speciality { get; set; } = "";
    [BindProperty] public string Language { get; set; } = "";
    [BindProperty] public string Format { get; set; } = "";
    [BindProperty] public string Course { get; set; } = "";
    [BindProperty] public string BirthDate { get; set; } = "";
    [BindProperty] public string[] Technologies { get; set; } = Array.Empty<string>();

    // Заменили void OnGet() на async Task OnGetAsync()
    public async Task OnGetAsync() 
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            // Подставляем данные из профиля (Identity)
            Name = user.FullName ?? ""; 
            Phone = user.PhoneNumber ?? "";
            Email = user.Email ?? "";
        }
    }

    // POST: создание резюме (вызывается из fetch в CreateResume.cshtml)
    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        var student = new Student
        {
            Name = Name,
            Phone = Phone,
            Email = Email,
            City = City,
            Speciality = Speciality,
            Language = Language,
            Format = Format,
            Course = Course,
            BirthDate = BirthDate,
            Technologies = Technologies ?? Array.Empty<string>(),
            UserId = userId
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return new JsonResult(student);
    }

    // GET: ?handler=Students — список резюме (для Resumes.cshtml)
    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var students = await _db.Students
            .AsNoTracking()
            .ToListAsync();
        return new JsonResult(students);
    }

    // POST: ?handler=Delete&id=5 — удаление с проверкой владельца
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null)
        {
            return new JsonResult(new { success = false, message = "Не найдено" });
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId) || student.UserId != currentUserId)
        {
            return new JsonResult(new { success = false, message = "Нет прав на удаление" });
        }

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
}