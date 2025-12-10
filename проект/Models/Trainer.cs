using System.ComponentModel.DataAnnotations;
using проект.Models;

namespace проект.Models
{
    public class Trainer : ApplicationUser
    {
        [Display(Name = "Статус")]
        public string Status { get; set; } // Тренер, Главный тренер зала и т. д.

        [Display(Name = "Специализация")]
        public string Specialization { get; set; } // Индивидуальные тренировки, Йога и т. д.

        // Предположим, что время работы будет строкой для простоты ("Пн-Пт 9:00-18:00")
        [Display(Name = "Время работы")]
        public string WorkingHours { get; set; }

        // Навигационное свойство для расписания
        public ICollection<TrainingSession> TrainingSessions { get; set; }
    }
}