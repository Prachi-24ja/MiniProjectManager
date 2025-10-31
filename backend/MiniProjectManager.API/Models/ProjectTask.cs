using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.API.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }

        [Required, MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; } = false;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
