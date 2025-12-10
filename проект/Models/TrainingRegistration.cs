using System.ComponentModel.DataAnnotations;
using проект.Models;

namespace проект.Models
{
    public class TrainingRegistration
    {
        public int Id { get; set; }

        [Display(Name = "Дата записи")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Связь с Клиентом
        public string ClientId { get; set; } // FK к ApplicationUser
        public Client Client { get; set; }

        // Связь с Тренировкой
        public int SessionId { get; set; }
        public TrainingSession Session { get; set; }
    }
}