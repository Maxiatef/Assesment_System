using System.ComponentModel.DataAnnotations;

namespace Assesment.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        public Role UserRole { get; set; }

        public DateTime? LastLoginDate { get; set; }
    }

    public enum Role
    {
        Admin,
        Teacher,
        Student
    }
}