using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using проект.Data;
using проект.Models;

[Authorize] // Доступно всем аутентифицированным пользователям
public class ScheduleModel : PageModel
{
    private readonly GymContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ScheduleModel(GymContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<TrainingSession> GroupSessions { get; set; } = new List<TrainingSession>();
    public string CurrentUserId { get; set; }

    public async Task OnGetAsync()
    {
        CurrentUserId = _userManager.GetUserId(User);

        // Загружаем только групповые тренировки, которые еще не прошли,
        // включая информацию о тренере, зале и записях
        GroupSessions = await _context.TrainingSessions
            .Where(s => s.Type == "Групповая" && s.StartTime >= DateTime.Now)
            .Include(s => s.Trainer)
            .Include(s => s.Room)
            .Include(s => s.Registrations)
            .OrderBy(s => s.StartTime)
            .ToListAsync();
    }

    // Хендлер для записи клиента на тренировку
    public async Task<IActionResult> OnPostRegisterAsync(int sessionId)
    {
        var session = await _context.TrainingSessions
            .Include(s => s.Registrations)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
        {
            TempData["StatusMessage"] = "Ошибка: Тренировка не найдена.";
            return RedirectToPage();
        }

        // Проверка: это точно групповая тренировка?
        if (session.Type != "Групповая" || session.MaxParticipants <= 0)
        {
            TempData["StatusMessage"] = "Ошибка: Запись возможна только на групповые занятия.";
            return RedirectToPage();
        }

        // Проверка: есть ли свободные места?
        if (session.Registrations.Count >= session.MaxParticipants)
        {
            TempData["StatusMessage"] = $"К сожалению, все места на тренировку '{session.Name}' заняты.";
            return RedirectToPage();
        }

        var userId = _userManager.GetUserId(User);

        // Проверка: не записан ли клиент уже?
        if (session.Registrations.Any(r => r.ClientId == userId))
        {
            TempData["StatusMessage"] = $"Вы уже записаны на тренировку '{session.Name}'.";
            return RedirectToPage();
        }

        // Создание записи
        var registration = new TrainingRegistration
        {
            ClientId = userId,
            SessionId = sessionId,
            RegistrationDate = DateTime.Now
        };

        _context.TrainingRegistrations.Add(registration);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = $"Вы успешно записались на тренировку '{session.Name}'!";
        return RedirectToPage();
    }
}