namespace WorkoutTracker.Web.Models
{
    public class WorkoutListItemViewModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; }
        public int CaloriesBurned { get; set; }
    }
}
