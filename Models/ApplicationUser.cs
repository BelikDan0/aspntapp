using Microsoft.AspNetCore.Identity;

namespace aspnetWebApp.Models;

public class ApplicationUser : IdentityUser
{
    // Добавляем имя пользователя (IdentityUser не имеет этого поля)
    public string FullName { get; set; } = "";
}