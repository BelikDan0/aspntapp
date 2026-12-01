using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Models;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

[Authorize]
public class EditResumeModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public EditResumeModel(ApplicationDbContext db) => _db = db;

    [BindProperty] public int Id { get; set; }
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

    // Для отображения в форме (EditResume.cshtml использует Model.Name и т.д.)
    public Student? Student { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Student = await _db.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (Student == null) return NotFound();

        // Проверка владельца
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId) || Student.UserId != currentUserId)
            return Forbid();

        // Заполняем BindProperty-поля, чтобы форма отобразила текущие значения
        Id = Student.Id;
        Name = Student.Name;
        Phone = Student.Phone;
        Email = Student.Email;
        City = Student.City;
        Speciality = Student.Speciality;
        Language = Student.Language;
        Format = Student.Format;
        Course = Student.Course;
        BirthDate = Student.BirthDate;
        Technologies = Student.Technologies;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var student = await _db.Students.FindAsync(Id);
        if (student == null) return NotFound();

        // Проверка владельца
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId) || student.UserId != currentUserId)
        {
            return new JsonResult(new { success = false, message = "Нет прав на редактирование" });
        }

        student.Name = Name;
        student.Phone = Phone;
        student.Email = Email;
        student.City = City;
        student.Speciality = Speciality;
        student.Language = Language;
        student.Format = Format;
        student.Course = Course;
        student.BirthDate = BirthDate;
        student.Technologies = Technologies ?? Array.Empty<string>();

        await _db.SaveChangesAsync();

        return new JsonResult(student);
    }
}