using проект.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace проект.Data
{
    // Наследуемся от IdentityDbContext, используя наш ApplicationUser
    public class GymContext : IdentityDbContext<ApplicationUser>
    {
        public GymContext(DbContextOptions<GymContext> options) : base(options)
        {
        }

        // DbSets для всех наших моделей
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Administrator> Administrators { get; set; }
        public DbSet<GymRoom> GymRooms { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<TrainingRegistration> TrainingRegistrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка TPT (Table Per Type) для наследования
            modelBuilder.Entity<Trainer>();
            modelBuilder.Entity<Client>();
            modelBuilder.Entity<Administrator>();

            // Установка связи один-ко-многим для TrainingSession и Trainer
            modelBuilder.Entity<TrainingSession>()
                .HasOne(ts => ts.Trainer)
                .WithMany(t => t.TrainingSessions)
                .HasForeignKey(ts => ts.TrainerId)
                .OnDelete(DeleteBehavior.Restrict); // Запрещаем удаление тренера с активными тренировками
        }
    }
}