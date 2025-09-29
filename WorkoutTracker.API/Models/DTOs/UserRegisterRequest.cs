using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.API.Models.DTOs
{
    public class UserRegisterRequest
    {
        /// <summary>
        /// The user's name used for registration.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// The user's email address used for registration.
        /// </summary>
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// The user's Birth date used for registration.
        /// </summary>
        [Required]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// The user's Height used for registration.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// The user's Weight used for registration.
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// The user's password used for registration.
        /// </summary>
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
