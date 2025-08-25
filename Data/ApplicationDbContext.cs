using Microsoft.EntityFrameworkCore;
using TaskPlanner.Models;

namespace TaskPlanner.Data
{
    // Контекст БД для работы с Entity Framework
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Таблица для хранения задач
        public DbSet<TaskItem> Tasks { get; set; } = null!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Добавляю начальные данные для демонстрации
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem 
                { 
                    Id = 1, 
                    Title = "Подготовить презентацию", 
                    Description = "Создать презентацию для защиты проекта",
                    CreatedDate = DateTime.Now.AddDays(-5),
                    DueDate = DateTime.Now.AddDays(2),
                    Priority = 5,
                    IsCompleted = false
                },
                new TaskItem 
                { 
                    Id = 2, 
                    Title = "Изучить Entity Framework", 
                    Description = "Прочитать документацию по EF Core",
                    CreatedDate = DateTime.Now.AddDays(-3),
                    DueDate = DateTime.Now.AddDays(7),
                    Priority = 3,
                    IsCompleted = true
                }
            );
        }
    }
}
