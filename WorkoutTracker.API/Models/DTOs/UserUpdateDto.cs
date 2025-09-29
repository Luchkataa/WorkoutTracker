using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.API.Models.DTOs
{
    public class UserUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public double? Height { get; set; }

        public double? Weight { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }
    }
}
