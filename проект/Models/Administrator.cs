using System.ComponentModel.DataAnnotations;
using проект.Models;

namespace проект.Models
{
    public class Administrator : ApplicationUser
    {
        [Display(Name = "Должность")]
        public string Position { get; set; } // Менеджер, Главный менеджер зала
    }
}