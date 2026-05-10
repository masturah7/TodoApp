
using static TodoApp.Entity.Priority;
namespace TodoApp.Entity.DTO
{
    public class TodoResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }

        public Priority Priority { get; set; } = Medium;

    }
}
