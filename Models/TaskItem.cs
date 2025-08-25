using System.ComponentModel.DataAnnotations;

namespace TaskPlanner.Models
{
    // Модель для задачи в планировщике
    public class TaskItem
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Название задачи обязательно")]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        [Display(Name = "Название задачи")]
        public string Title { get; set; } = string.Empty;
        
        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Дата создания обязательна")]
        [Display(Name = "Дата создания")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }
        
        [Display(Name = "Срок выполнения")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
        
        [Display(Name = "Выполнено")]
        public bool IsCompleted { get; set; }
        
        [Display(Name = "Приоритет")]
        [Range(1, 5, ErrorMessage = "Приоритет должен быть от 1 до 5")]
        public int Priority { get; set; } = 3;
        
        public TaskItem()
        {
            CreatedDate = DateTime.Now;
            IsCompleted = false;
        }
    }
}
