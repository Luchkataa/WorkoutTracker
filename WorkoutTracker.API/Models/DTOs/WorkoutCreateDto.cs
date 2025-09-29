namespace WorkoutTracker.API.Models.DTOs
{
    public class WorkoutCreateDto
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; }
        public int CaloriesBurned { get; set; }

        public List<int> ExerciseIds { get; set; } = new List<int>();
    }
}
