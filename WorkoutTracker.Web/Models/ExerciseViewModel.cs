using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Web.Models
{
    public class ExerciseViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Name { get; set; }
        public int Reps { get; set; }
        public int Sets { get; set; }
        public double Weight { get; set; }
        public long Duration { get; set; }
        public DateTime PerformedAt { get; set; }
        public int WorkoutId { get; set; }
    }
}
