using System.ComponentModel.DataAnnotations;
using проект.Models;

namespace проект.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название тренировки")]
        [Display(Name = "Название")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Укажите тип тренировки")]
        [Display(Name = "Тип")]
        public string Type { get; set; } // Групповая/Индивидуальная

        [Required(ErrorMessage = "Укажите дату и время")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Начало")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Укажите продолжительность (мин)")]
        [Display(Name = "Продолжительность (мин)")]
        public int DurationMinutes { get; set; }

        // Связь с Тренером
        public string TrainerId { get; set; } // FK к ApplicationUser
        public Trainer Trainer { get; set; }

        // Связь с Залом (если это групповая тренировка)
        public int? RoomId { get; set; } // FK к GymRoom. Может быть null для индивидуальных
        public GymRoom? Room { get; set; }

        [Display(Name = "Макс. участников")]
        public int MaxParticipants { get; set; } = 0; // 0 для индивидуальных

        // Список записей на эту тренировку
        public ICollection<TrainingRegistration> Registrations { get; set; }
    }
}