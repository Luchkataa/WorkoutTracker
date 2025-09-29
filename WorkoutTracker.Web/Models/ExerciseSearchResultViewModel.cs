namespace WorkoutTracker.Web.Models
{
    public class ExerciseSearchResultViewModel
    {
        public int TotalCount { get; set; }
        public List<ExerciseViewModel> Results { get; set; }
    }
}
