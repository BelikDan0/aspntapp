using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

public class ResumesModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public ResumesModel(ApplicationDbContext db) => _db = db;

    public void OnGet() { }

    // GET: ?handler=Students — список всех резюме из БД
    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var students = await _db.Students
            .AsNoTracking()
            .ToListAsync();
        return new JsonResult(students);
    }

    // POST: ?handler=Delete&id=5 — удаление с проверкой владельца
    [Authorize]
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