using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.API.Data;
using WorkoutTracker.API.Models;
using WorkoutTracker.API.Models.DTOs;

namespace WorkoutTracker.API.Controllers
{
    /// <summary>
    /// Provides API operations for managing users.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <returns>A list of all users.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific user by ID.
        /// </summary>
        /// <param name="id">The ID of the user.</param>
        /// <returns>The user with the specified ID, or NotFound if not found.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            return user;
        }

        /// <summary>
        /// Searches users by optional name and email filters.
        /// </summary>
        /// <param name="name">Partial or full name of the user.</param>
        /// <param name="email">Partial or full email address.</param>
        /// <returns>Filtered list of users matching the criteria.</returns>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<User>>> SearchUsers([FromQuery] string? name, [FromQuery] string? email)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(u => u.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(u => u.Email.Contains(email));

            var results = await query.ToListAsync();
            return Ok(results);
        }

        /// <summary>
        /// Retrieves a paginated and sorted list of users.
        /// </summary>
        /// <param name="page">Page number (starting at 1).</param>
        /// <param name="pageSize">Number of users per page.</param>
        /// <param name="sortBy">Field to sort by (e.g. "Name", "BirthDate").</param>
        /// <param name="sortDir">Sort direction: "asc" or "desc".</param>
        /// <returns>List of users matching pagination and sort parameters.</returns>
        [HttpGet("paged")]
        public async Task<ActionResult<IEnumerable<User>>> GetPagedUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "Id",
            [FromQuery] string sortDir = "asc")
        {
            var query = _context.Users.AsQueryable();

            query = sortBy.ToLower() switch
            {
                "name" => sortDir == "desc" ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name),
                "birthdate" => sortDir == "desc" ? query.OrderByDescending(u => u.BirthDate) : query.OrderBy(u => u.BirthDate),
                _ => sortDir == "desc" ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id),
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(items);
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="user">The user to create.</param>
        /// <returns>The created user with location header.</returns>
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="id">The ID of the user to update.</param>
        /// <param name="user">The updated user information.</param>
        /// <returns>No content if successful, or NotFound/BadRequest if error.</returns>
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchUser(int id, UserUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            // Update user properties from DTO
            user.Name = dto.Name;
            if (dto.Height.HasValue) user.Height = dto.Height.Value;
            if (dto.Weight.HasValue) user.Weight = dto.Weight.Value;
            user.BirthDate = dto.BirthDate;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }



        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        /// <returns>No content if successful, or NotFound if the user doesn't exist.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
