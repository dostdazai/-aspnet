using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using проект.Data;
using проект.Models;

[Authorize(Policy = "RequireManagerRole")]
public class CreateTrainingSessionModel : PageModel
{
    private readonly GymContext _context;

    public CreateTrainingSessionModel(GymContext context)
    {
        _context = context;
    }

    [BindProperty]
    public TrainingSession TrainingSession { get; set; } = default!;

    public SelectList TrainerOptions { get; set; }
    public SelectList RoomOptions { get; set; }

    public async Task<IActionResult> OnGet()
    {
        // Загружаем тренеров и залы для выпадающих списков
        TrainerOptions = new SelectList(await _context.Trainers.ToListAsync(), "Id", "FullName");
        RoomOptions = new SelectList(await _context.GymRooms.ToListAsync(), "Id", "Name");

        // Устанавливаем дату по умолчанию на сегодня и время +1 час
        TrainingSession = new TrainingSession
        {
            StartTime = DateTime.Now.AddHours(1).AddMinutes(-DateTime.Now.Minute),
            DurationMinutes = 60
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Если тип Индивидуальная, сбрасываем MaxParticipants и RoomId
        if (TrainingSession.Type == "Индивидуальная")
        {
            TrainingSession.MaxParticipants = 0;
            TrainingSession.RoomId = null;
        }
        else if (TrainingSession.Type == "Групповая" && (TrainingSession.MaxParticipants <= 0 || TrainingSession.RoomId == null))
        {
            ModelState.AddModelError("TrainingSession.MaxParticipants", "Для групповой тренировки необходимо указать максимальное количество участников и зал.");
        }

        // Проверка на пересечение расписания
        if (!ModelState.IsValid)
        {
            // Перезагружаем списки, если валидация не прошла
            TrainerOptions = new SelectList(await _context.Trainers.ToListAsync(), "Id", "FullName");
            RoomOptions = new SelectList(await _context.GymRooms.ToListAsync(), "Id", "Name");
            return Page();
        }

        _context.TrainingSessions.Add(TrainingSession);
        await _context.SaveChangesAsync();

        // Перенаправление на страницу расписания или список
        return RedirectToPage("/Schedule/Index");
    }
}