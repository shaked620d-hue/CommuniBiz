using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class UserUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}