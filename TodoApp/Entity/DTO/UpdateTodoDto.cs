using System.ComponentModel.DataAnnotations;
using static TodoApp.Entity.Priority;
namespace TodoApp.Entity.DTO
{
    public class UpdateTodoDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime? DueDate { get; set; } = DateTime.UtcNow;
            public Priority Priority { get; set; } = Medium;
    }
}
