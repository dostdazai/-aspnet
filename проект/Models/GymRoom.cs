using System.ComponentModel.DataAnnotations;

namespace проект.Models
{
    public class GymRoom
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название зала")]
        [Display(Name = "Название зала")]
        public string Name { get; set; }

        [Display(Name = "Вместимость")]
        public int Capacity { get; set; }

        [Display(Name = "Описание")]
        public string Description { get; set; }

        // Навигационное свойство для расписания
        public ICollection<TrainingSession> TrainingSessions { get; set; }
    }
}