using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WorkoutTracker.Web.Models;

public class WorkoutsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public WorkoutsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private void SetBearerToken(HttpClient client)
    {
        var token = HttpContext.Session.GetString("JWToken");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<IActionResult> Index(DateTime? date, string? type, int page = 1, int pageSize = 5)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var queryParams = new List<string>();
            if (date.HasValue)
                queryParams.Add($"date={date.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(type))
                queryParams.Add($"type={Uri.EscapeDataString(type)}");
            queryParams.Add($"page={page}");
            queryParams.Add($"pageSize={pageSize}");

            var queryString = queryParams.Count > 0 ? "search?" + string.Join("&", queryParams) : "";

            var response = await client.GetAsync($"workouts/{queryString}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Error loading workouts: {errorContent}";
                return View(new List<WorkoutListItemViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var workoutResult = JsonSerializer.Deserialize<WorkoutSearchResultViewModel>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.TotalCount = workoutResult?.TotalCount ?? 0;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(workoutResult?.Results ?? new List<WorkoutListItemViewModel>());
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"Error: {ex.Message}";
            return View(new List<WorkoutListItemViewModel>());
        }
    }


    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(WorkoutViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("WorkoutApi");
        SetBearerToken(client);

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("workouts", content);
        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var errorContent = await response.Content.ReadAsStringAsync();
        ModelState.AddModelError(string.Empty, $"Could not create workout: {errorContent}");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("WorkoutApi");
        SetBearerToken(client);

        var response = await client.GetAsync($"workouts/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var workout = JsonSerializer.Deserialize<WorkoutViewModel>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(workout);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(WorkoutViewModel model)
    {
        var client = _httpClientFactory.CreateClient("WorkoutApi");
        SetBearerToken(client);

        var json = JsonSerializer.Serialize(model);
        Console.WriteLine("JSON being sent: " + json);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"workouts/{model.Id}", content);
        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError(string.Empty, "Could not update workout");
       
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(
    int id,
    string? name,
    DateTime? performedAt,
    int page = 1,
    int pageSize = 5)
    {
        var client = _httpClientFactory.CreateClient("WorkoutApi");
        SetBearerToken(client);

        // Get workout details
        var workoutResponse = await client.GetAsync($"workouts/{id}");
        if (!workoutResponse.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var workoutJson = await workoutResponse.Content.ReadAsStringAsync();
        var workout = JsonSerializer.Deserialize<WorkoutViewModel>(
            workoutJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Build query string for exercises filtering and pagination
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(name))
            queryParams.Add($"name={Uri.EscapeDataString(name)}");
        if (performedAt.HasValue)
            queryParams.Add($"performedAt={performedAt.Value:yyyy-MM-dd}");
        queryParams.Add($"workoutId={id}");
        queryParams.Add($"page={page}");
        queryParams.Add($"pageSize={pageSize}");

        var queryString = "search?" + string.Join("&", queryParams);

        // Call the exercises search endpoint
        var exercisesResponse = await client.GetAsync($"exercises/{queryString}");
        var exercisesJson = await exercisesResponse.Content.ReadAsStringAsync();

        // Deserialize to a wrapper object
        var exerciseResult = JsonSerializer.Deserialize<ExerciseSearchResultViewModel>(
            exercisesJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        ViewBag.Exercises = exerciseResult?.Results ?? new List<ExerciseViewModel>();
        ViewBag.TotalCount = exerciseResult?.TotalCount ?? 0;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;

        return View(workout);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("WorkoutApi");
        SetBearerToken(client);

        await client.DeleteAsync($"workouts/{id}");
        return RedirectToAction("Index");
    }
}
