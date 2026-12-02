using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

[Authorize]
public class MyResumesModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public MyResumesModel(ApplicationDbContext db)=> _db=db;
    public void OnGet(){}

    public async Task<IActionResult> OnGetMyStudentsAsync()
    {
        var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return new JsonResult(Array.Empty<object>());
        }
        var students=await _db.Students
        .Where(s=>s.UserId==userId)
        .AsNoTracking()
        .ToListAsync();

        return new JsonResult(students);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null)
            return new JsonResult(new { success = false, message = "Не найдено" });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || student.UserId != userId)
            return new JsonResult(new { success = false, message = "Нет прав на удаление" });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
}