namespace WorkoutTracker.API.Models.DTOs
{
    public class WorkoutListItemDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; }
        public double CaloriesBurned { get; set; }
    }
}
