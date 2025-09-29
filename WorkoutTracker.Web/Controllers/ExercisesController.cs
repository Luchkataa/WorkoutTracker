using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WorkoutTracker.API.DTOs;
using WorkoutTracker.Web.Models;

namespace WorkoutTracker.Web.Controllers
{
    public class ExercisesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _contextAccessor;

        public ExercisesController(IHttpClientFactory httpClientFactory, IHttpContextAccessor contextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _contextAccessor = contextAccessor;
        }
        public async Task<IActionResult> Index(string? name, int? workoutId, DateTime? performedAt)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("WorkoutApi");
                SetBearerToken(client);

                var queryParams = new List<string>();
                if (!string.IsNullOrWhiteSpace(name))
                    queryParams.Add($"name={Uri.EscapeDataString(name)}");
                if (workoutId.HasValue)
                    queryParams.Add($"workoutId={workoutId.Value}");
                if (performedAt.HasValue)
                    queryParams.Add($"performedAt={performedAt.Value:yyyy-MM-dd}");

                var queryString = queryParams.Count > 0 ? "search?" + string.Join("&", queryParams) : "";

                var response = await client.GetAsync($"exercises/{queryString}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Error loading exercises: {errorContent}";
                    return View(new List<ExerciseListItemViewModel>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var exercises = JsonSerializer.Deserialize<List<ExerciseListItemViewModel>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return View(exercises ?? new List<ExerciseListItemViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return View(new List<ExerciseListItemViewModel>());
            }
        }

        private void SetBearerToken(HttpClient client)
        {
            var token = _contextAccessor.HttpContext.Session.GetString("JWToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        [HttpGet]
        public IActionResult Create(int workoutId)
        {
            return View(new ExerciseViewModel
            {
                WorkoutId = workoutId,
                PerformedAt = DateTime.Now
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExerciseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("exercises", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Details", "Workouts", new { id = model.WorkoutId });

            ModelState.AddModelError(string.Empty, "Could not create exercise");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var response = await client.GetAsync($"exercises/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<ExerciseCreateDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (dto == null) return BadRequest("Failed to deserialize exercise.");

            var viewModel = new ExerciseViewModel
            {
                Id = id,
                Name = dto.Name,
                Reps = dto.Reps,
                Sets = dto.Sets,
                Weight = dto.Weight,
                Duration = dto.Duration,
                PerformedAt = dto.PerformedAt,
                WorkoutId = dto.WorkoutId
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ExerciseViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var dto = new ExerciseCreateDto
            {
                Name = model.Name!,
                Reps = model.Reps,
                Sets = model.Sets,
                Weight = model.Weight,
                Duration = model.Duration,
                PerformedAt = model.PerformedAt,
                WorkoutId = model.WorkoutId
            };

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"exercises/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Details", "Workouts", new { id = model.WorkoutId });

            ViewBag.Error = "Failed to update exercise.";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var response = await client.DeleteAsync($"exercises/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Workouts");

            return BadRequest("Failed to delete exercise");
        }
    }
}
