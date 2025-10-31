using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MinLength(3), MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public List<Project> Projects { get; set; } = new();
    }
}
