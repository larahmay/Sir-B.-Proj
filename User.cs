using ProductManagementSystem.Features.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Features.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public Roles Role { get; set; } = Roles.User;
        public string Username { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Password { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}