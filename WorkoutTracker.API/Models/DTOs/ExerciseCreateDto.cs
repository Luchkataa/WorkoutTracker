// DTOs/ExerciseCreateDto.cs
namespace WorkoutTracker.API.DTOs
{
    public class ExerciseCreateDto
    {
        public string Name { get; set; }
        public int Reps { get; set; }
        public int Sets { get; set; }
        public double Weight { get; set; }
        public long Duration { get; set; }
        public DateTime PerformedAt { get; set; }
        public int WorkoutId { get; set; }
    }
}
