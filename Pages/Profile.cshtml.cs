using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using aspnetWebApp.Models;

namespace aspnetWebApp.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfileModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Введите имя")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [Display(Name = "Номер телефона")]
        public string? PhoneNumber { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound("Пользователь не найден");

        Input = new InputModel
        {
            FullName = user.FullName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound("Пользователь не найден");

        // Обновляем имя
        if (user.FullName != Input.FullName)
        {
            user.FullName = Input.FullName;
        }

        // Обновляем телефон
        if (user.PhoneNumber != Input.PhoneNumber)
        {
            user.PhoneNumber = Input.PhoneNumber;
        }

        // Обновляем Email (в Identity Email и UserName обычно одинаковые)
        if (user.Email != Input.Email)
        {
            var setEmailResult = await _userManager.SetEmailAsync(user, Input.Email);
            if (!setEmailResult.Succeeded)
            {
                foreach (var error in setEmailResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            var setUserNameResult = await _userManager.SetUserNameAsync(user, Input.Email);
            if (!setUserNameResult.Succeeded)
            {
                foreach (var error in setUserNameResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }
            
            // Если почту поменяли, нужно обновить сессию (куки)
            await _signInManager.RefreshSignInAsync(user);
        }

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Профиль успешно обновлен!";
            return RedirectToPage();
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return Page();
    }
}