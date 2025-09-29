public class WorkoutUpdateDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; }
    public int Duration { get; set; }
    public double CaloriesBurned { get; set; }
    public int UserId { get; set; }
}
