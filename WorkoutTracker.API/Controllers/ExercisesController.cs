using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using WorkoutTracker.API.Data;
using WorkoutTracker.API.DTOs;
using WorkoutTracker.API.Models;
using WorkoutTracker.API.Models.DTOs;

namespace WorkoutTracker.API.Controllers
{
    /// <summary>
    /// Manages CRUD operations and advanced queries for exercises.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all exercises including their associated workouts.
        /// </summary>
        /// <returns>A list of exercises.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exercise>>> GetExercises()
        {
            return await _context.Exercises
                .Include(e => e.Workout)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific exercise by ID.
        /// </summary>
        /// <param name="id">The ID of the exercise.</param>
        /// <returns>The requested exercise, or NotFound if it doesn't exist.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Exercise>> GetExercise(int id)
        {
            var exercise = await _context.Exercises
                .Include(e => e.Workout)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null)
                return NotFound();

            return exercise;
        }

        [HttpGet("byWorkout/{workoutId}")]
        public async Task<ActionResult<IEnumerable<Exercise>>> GetExercisesByWorkout(int workoutId)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var exercises = await _context.Exercises
                .Where(e => e.WorkoutId == workoutId && e.Workout.UserId == userId)
                .ToListAsync();

            return Ok(exercises);
        }

        /// <summary>
        /// Searches exercises based on optional filters.
        /// </summary>
        /// <param name="minSets">Minimum number of sets.</param>
        /// <param name="date">Date the exercise was performed.</param>
        /// <returns>Filtered list of exercises.</returns>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ExerciseListItemDto>>> SearchExercises(
            [FromQuery] string? name,
            [FromQuery] int? workoutId,
            [FromQuery] DateTime? performedAt,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _context.Exercises.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(e => e.Name.Contains(name));
            if (workoutId.HasValue)
                query = query.Where(e => e.WorkoutId == workoutId.Value);
            if (performedAt.HasValue)
                query = query.Where(e => e.PerformedAt.Date == performedAt.Value.Date);

            var totalCount = await query.CountAsync();

            var results = await query
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ExerciseListItemDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Reps = e.Reps,
                    Sets = e.Sets,
                    Weight = e.Weight,
                    Duration = e.Duration,
                    PerformedAt = e.PerformedAt,
                    WorkoutId = e.WorkoutId
                })
                .ToListAsync();

            // Optionally, return totalCount for UI
            return Ok(new { totalCount, results });
        }



        /// <summary>
        /// Retrieves a paginated and sorted list of exercises.
        /// </summary>
        /// <param name="page">Page number (starting from 1).</param>
        /// <param name="pageSize">Number of items per page.</param>
        /// <param name="sortBy">Property to sort by (e.g., name, sets).</param>
        /// <param name="sortDir">Sort direction ("asc" or "desc").</param>
        /// <returns>Paged and sorted exercises.</returns>
        [HttpGet("paged")]
        public async Task<ActionResult<IEnumerable<Exercise>>> GetPagedExercises(
            [FromQuery] int workoutId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "Id",
            [FromQuery] string sortDir = "asc")
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out int parsedUserId))
                return Unauthorized();

            var workout = await _context.Workouts.FindAsync(workoutId);
            if (workout == null || workout.UserId != parsedUserId)
                return Forbid();

            var query = _context.Exercises
                .Where(e => e.WorkoutId == workoutId)
                .AsQueryable();

            query = sortBy.ToLower() switch
            {
                "name" => sortDir == "desc" ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                "sets" => sortDir == "desc" ? query.OrderByDescending(e => e.Sets) : query.OrderBy(e => e.Sets),
                "performedat" => sortDir == "desc" ? query.OrderByDescending(e => e.PerformedAt) : query.OrderBy(e => e.PerformedAt),
                _ => sortDir == "desc" ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id),
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(items);
        }

        /// <summary>
        /// Adds a new exercise.
        /// </summary>
        /// <param name="exercise">The exercise to add.</param>
        /// <returns>The created exercise with location header.</returns>
        [HttpPost]
        public async Task<ActionResult<Exercise>> PostExercise(ExerciseCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(kvp => kvp.Value.Errors.Any())
                    .Select(kvp => new {
                        Field = kvp.Key,
                        Errors = kvp.Value.Errors.Select(e => e.ErrorMessage)
                    });

                return BadRequest(new { message = "Model validation failed", errors });
            }

            var workoutExists = await _context.Workouts.AnyAsync(w => w.Id == dto.WorkoutId);
            if (!workoutExists)
            {
                return BadRequest(new { message = "WorkoutId does not exist" });
            }

            var exercise = new Exercise
            {
                Name = dto.Name,
                Reps = dto.Reps,
                Sets = dto.Sets,
                Weight = dto.Weight,
                Duration = dto.Duration,
                PerformedAt = dto.PerformedAt,
                WorkoutId = dto.WorkoutId
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetExercise), new { id = exercise.Id }, exercise);
        }



        /// <summary>
        /// Updates an existing exercise.
        /// </summary>
        /// <param name="id">The ID of the exercise to update.</param>
        /// <param name="exercise">The updated exercise data.</param>
        /// <returns>No content if successful, or error if not.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExercise(int id, ExerciseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null)
                return NotFound();

            // Update properties
            exercise.Name = dto.Name;
            exercise.Reps = dto.Reps;
            exercise.Sets = dto.Sets;
            exercise.Weight = dto.Weight;
            exercise.Duration = dto.Duration;
            exercise.PerformedAt = dto.PerformedAt;
            exercise.WorkoutId = dto.WorkoutId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Exercises.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }


        /// <summary>
        /// Deletes an exercise by ID.
        /// </summary>
        /// <param name="id">The ID of the exercise to delete.</param>
        /// <returns>No content if successful, or NotFound if the exercise doesn't exist.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExercise(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null)
                return NotFound();

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
