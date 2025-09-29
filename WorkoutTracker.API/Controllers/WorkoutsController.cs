using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WorkoutTracker.API.Data;
using WorkoutTracker.API.Models;
using WorkoutTracker.API.Models.DTOs;

namespace WorkoutTracker.API.Controllers
{
    /// <summary>
    /// Provides API operations for managing workouts.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkoutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all workouts with user data.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Workout>>> GetWorkouts()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .ToListAsync();

            return Ok(workouts);
        }

        /// <summary>
        /// Retrieves a specific workout by ID, including user data.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Workout>> GetWorkout(int id)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);

            var workout = await _context.Workouts
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (workout == null)
                return NotFound();

            return workout;
        }

        /// <summary>
        /// Searches for workouts by optional date and type, with pagination.
        /// </summary>
        /// <param name="date">The date of the workout.</param>
        /// <param name="type">The type of workout (e.g. "Cardio", "Strength").</param>
        /// <param name="page">Page number (starting from 1).</param>
        /// <param name="pageSize">Number of workouts per page.</param>
        /// <returns>Paged list of workouts matching the filters.</returns>
        [HttpGet("search")]
        public async Task<ActionResult> SearchWorkouts(
            [FromQuery] DateTime? date,
            [FromQuery] string? type,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var query = _context.Workouts
                .Where(w => w.UserId == userId)
                .AsQueryable();

            if (date.HasValue)
                query = query.Where(w => w.Date.Date == date.Value.Date);

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(w => w.Type.Contains(type));

            var totalCount = await query.CountAsync();

            var results = await query
                .OrderByDescending(w => w.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(w => new WorkoutListItemDto
                {
                    Id = w.Id,
                    Date = w.Date,
                    Type = w.Type,
                    Duration = w.Duration,
                    CaloriesBurned = w.CaloriesBurned
                })
                .ToListAsync();

            return Ok(new { totalCount, results });
        }

        /// <summary>
        /// Creates a new workout.
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostWorkout([FromBody] WorkoutCreateDto dto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var workout = new Workout
            {
                Date = dto.Date,
                Type = dto.Type,
                Duration = dto.Duration,
                CaloriesBurned = dto.CaloriesBurned,
                UserId = userId
            };

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkout", new { id = workout.Id }, workout);
        }

        /// <summary>
        /// Updates an existing workout.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkout(int id, [FromBody] WorkoutUpdateDto updatedWorkout)
        {
            if (id != updatedWorkout.Id)
                return BadRequest();

            var workout = await _context.Workouts.FindAsync(id);
            if (workout == null)
                return NotFound();

            workout.Date = updatedWorkout.Date;
            workout.Type = updatedWorkout.Type;
            workout.Duration = updatedWorkout.Duration;
            workout.CaloriesBurned = updatedWorkout.CaloriesBurned;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a workout by ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkout(int id)
        {
            var workout = await _context.Workouts.FindAsync(id);
            if (workout == null)
                return NotFound();

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
