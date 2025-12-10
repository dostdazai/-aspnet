using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations; 

namespace проект.Models
{
    // Расширяем стандартный IdentityUser
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Введите ФИО")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Укажите дату рождения")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата рождения")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Укажите пол")]
        [Display(Name = "Пол")]
        public string Gender { get; set; }
    }
}