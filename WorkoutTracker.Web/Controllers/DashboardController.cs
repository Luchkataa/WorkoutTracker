using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using WorkoutTracker.Web.Models;


namespace WorkoutTracker.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Account");
            }

            // Parse the JWT token to get user ID claim
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Assuming the user ID is stored in the "sub" claim (standard)
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub");
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(userIdClaim.Value);

            ViewBag.UserId = userId; // Pass it to the view

            var client = _httpClientFactory.CreateClient("WorkoutApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("workouts");

            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var errorText = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Unable to load workouts. Status code: {statusCode}. Details: {errorText}";
                return View(new List<WorkoutViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var workouts = JsonSerializer.Deserialize<List<WorkoutViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (workouts == null || !workouts.Any())
            {
                ViewBag.Error = "No workouts found in response JSON.";
            }

            return View(workouts);
        }
    }
}
