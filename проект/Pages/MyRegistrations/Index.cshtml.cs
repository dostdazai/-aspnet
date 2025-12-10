using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using проект.Data;
using проект.Models;

[Authorize(Roles = "Клиент")] // Доступно только Клиентам
public class MyRegistrationsModel : PageModel
{
    private readonly GymContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyRegistrationsModel(GymContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<TrainingRegistration> Registrations { get; set; } = new List<TrainingRegistration>();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        // Загружаем все записи текущего клиента
        Registrations = await _context.TrainingRegistrations
            .Where(r => r.ClientId == userId)
            .Include(r => r.Session)
                .ThenInclude(s => s.Trainer)
            .Include(r => r.Session)
                .ThenInclude(s => s.Room)
            .OrderByDescending(r => r.Session.StartTime)
            .ToListAsync();
    }

    // Хендлер для отмены записи
    public async Task<IActionResult> OnPostCancelAsync(int registrationId)
    {
        var registration = await _context.TrainingRegistrations
            .Include(r => r.Session)
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
        {
            TempData["StatusMessage"] = "Ошибка: Запись не найдена.";
            return RedirectToPage();
        }

        // Проверка: можно ли отменить? (Например, если до начала > 2 часа)
        if (registration.Session.StartTime <= DateTime.Now.AddHours(2))
        {
            TempData["StatusMessage"] = "Ошибка: Отмена записи возможна не позднее чем за 2 часа до начала тренировки.";
            return RedirectToPage();
        }

        _context.TrainingRegistrations.Remove(registration);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = $"Запись на тренировку '{registration.Session.Name}' успешно отменена.";
        return RedirectToPage();
    }
}