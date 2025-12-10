using проект.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using проект.Data;
using проект.Models;

namespace GymProject.Data
{
    public static class DataInitializer
    {
        public static async Task Initialize(GymContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Создание ролей
            string[] roleNames = { "Клиент", "Тренер", "Менеджер", "Главный менеджер зала" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Создание тестового Главного менеджера зала
            string adminEmail = "admin@gym.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new Administrator
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Иванов Иван Главный",
                    DateOfBirth = new DateTime(1980, 1, 1),
                    Gender = "М",
                    PhoneNumber = "100-00-00",
                    Position = "Главный менеджер зала"
                };

                IdentityResult result = await userManager.CreateAsync(admin, "Pass1234");

                if (result.Succeeded)
                {
                    // Назначение роли
                    await userManager.AddToRoleAsync(admin, "Главный менеджер зала");
                }
            }
        }
    }
}