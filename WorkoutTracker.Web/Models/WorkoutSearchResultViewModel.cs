namespace WorkoutTracker.Web.Models
{
    public class WorkoutSearchResultViewModel
    {
        public int TotalCount { get; set; }
        public List<WorkoutListItemViewModel> Results { get; set; }
    }
}
