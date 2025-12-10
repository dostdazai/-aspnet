using проект.Models;

namespace проект.Models
{
    public class Client : ApplicationUser
    {
        // Клиент может иметь список своих записей на тренировки
        public ICollection<TrainingRegistration> Registrations { get; set; }
    }
}