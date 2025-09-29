using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Web.Models
{
    public class UserUpdateViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        public double Height { get; set; }

        public double Weight { get; set; }
    }
}
