using GymProject.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using проект.Data;
using проект.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Конфигурация базы данных SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Data Source=GymProject.db";
builder.Services.AddDbContext<GymContext>(options =>
    options.UseSqlite(connectionString));

// Добавление поддержки Identity UI
builder.Services.AddRazorPages();

// 2. Конфигурация Identity (Аутентификация и Авторизация)
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Настройки пароля:
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
})
.AddRoles<IdentityRole>() // Добавляем поддержку ролей
.AddEntityFrameworkStores<GymContext>()
.AddDefaultTokenProviders();


// 3. Конфигурация авторизации (Разграничение доступа)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireManagerRole", policy => policy.RequireRole("Главный менеджер зала", "Менеджер"));
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Главный менеджер зала"));
});

var app = builder.Build();

// Настройка конвейера HTTP-запросов

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Включаем Аутентификацию и Авторизацию
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Инициализация ролей и тестовых пользователей
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<GymContext>();
        context.Database.Migrate();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Запуск инициализатора данных
        await DataInitializer.Initialize(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Произошла ошибка при применении миграций или заполнении БД.");
    }
}

app.Run();