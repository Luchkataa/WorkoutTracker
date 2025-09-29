using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkoutTracker.API.Models
{
    public class Workout
    {
        /// <summary>
        /// Unique identifier of the workout.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The date the workout was performed.
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// The type of the workout.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string Type { get; set; }

        /// <summary>
        /// The duration of the workout measured in minutes.
        /// </summary>
        public int Duration { get; set; } //minutes

        /// <summary>
        /// The burned calories during the workout.
        /// </summary>
        public double CaloriesBurned { get; set; }

        /// <summary>
        /// Foreign key referencing the user this workout was made by.
        /// </summary>
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        /// <summary>
        /// The exercises performed in the workout.
        /// </summary>
        public ICollection<Exercise> Exercises { get; set; }
    }
}
