using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace проект.Pages
{
    // Требуем аутентификации для доступа к главной странице
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public string UserRole { get; set; } = "Гость";

        public async Task OnGetAsync()
        {
            // Определяем роль пользователя для приветствия
            if (User.IsInRole("Главный менеджер зала"))
            {
                UserRole = "Главный менеджер";
            }
            else if (User.IsInRole("Менеджер"))
            {
                UserRole = "Менеджер";
            }
            else if (User.IsInRole("Тренер"))
            {
                UserRole = "Тренер";
            }
            else if (User.IsInRole("Клиент"))
            {
                UserRole = "Клиент";
            }
        }
    }
}