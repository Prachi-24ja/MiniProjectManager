using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.API.DTOs
{
    public class CreateTaskDto
    {
        [Required, MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskDto
    {
        [Required, MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}
