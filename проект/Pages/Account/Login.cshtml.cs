using System.ComponentModel.DataAnnotations;
using проект.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace проект.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Введите Email (Логин)")]
            [EmailAddress]
            public string Email { get; set; }

            [Required(ErrorMessage = "Введите пароль")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Запомнить меня?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            // Очищаем существующую внешнюю схему аутентификации
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                // Поиск пользователя по Email (который является UserName)
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password,
                                                                     isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Логика получения ролей или дополнительной информации о пользователе
                    var user = await _userManager.FindByEmailAsync(Input.Email);
                    // var roles = await _userManager.GetRolesAsync(user);

                    // Перенаправление на Главную или на запрашиваемую страницу
                    return LocalRedirect(returnUrl);
                }

                ModelState.AddModelError(string.Empty, "Неверная попытка входа. Проверьте логин и пароль.");
                return Page();
            }

            // Если модель не валидна, возвращаемся на страницу
            return Page();
        }
    }
}