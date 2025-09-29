using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.API.Models
{
    /// <summary>
    /// Represents a user in the application.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Unique identifier for the user.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the user.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// The email of the user.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        /// <summary>
        /// The password of the user, but Hashed, for security.
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        /// <summary>
        /// The Birth date of the user.
        /// </summary>
        [Required]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// The Height of the user.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// The Weight of the user.
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// The workouts this user is associated with.
        /// </summary>
        public ICollection<Workout> Workouts { get; set; }
    }
}
