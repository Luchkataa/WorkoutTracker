using System;
using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Web.Models
{
    public class WorkoutViewModel
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(30)]
        public string Type { get; set; }

        public int Duration { get; set; }

        public double CaloriesBurned { get; set; }

        public int UserId { get; set; }
    }
}
