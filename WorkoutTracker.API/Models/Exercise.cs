using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkoutTracker.API.Models
{
    /// <summary>
    /// Represents an exercise performed as part of a workout session.
    /// </summary>
    public class Exercise
    {
        /// <summary>
        /// Unique identifier for the exercise.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the exercise.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Number of repetitions performed per set.
        /// </summary>
        public int Reps { get; set; }

        /// <summary>
        /// Number of sets performed.
        /// </summary>
        public int Sets { get; set; }

        /// <summary>
        /// Weight used during the exercise, in kilograms.
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// Duration of the exercise in seconds (for time-based activities).
        /// </summary>
        public long Duration { get; set; }

        /// <summary>
        /// The date and time when the exercise was performed.
        /// </summary>
        public DateTime PerformedAt { get; set; }

        /// <summary>
        /// Foreign key referencing the workout this exercise belongs to.
        /// </summary>
        [ForeignKey("Workout")]
        public int WorkoutId { get; set; }

        /// <summary>
        /// The workout that this exercise is associated with.
        /// </summary>
        public Workout Workout { get; set; }
    }
}
