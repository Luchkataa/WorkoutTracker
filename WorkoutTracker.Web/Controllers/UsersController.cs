using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WorkoutTracker.Web.Models;

namespace WorkoutTracker.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private void SetBearerToken(HttpClient client)
        {
            var token = HttpContext.Session.GetString("JWToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        // GET: Users/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            var response = await client.GetAsync($"users/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Dashboard"); // Or some other fallback

            var json = await response.Content.ReadAsStringAsync();
            var user = JsonSerializer.Deserialize<UserUpdateViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserUpdateViewModel model)
        {
            var client = _httpClientFactory.CreateClient("WorkoutApi");
            SetBearerToken(client);

            if (!ModelState.IsValid)
                return View(model);

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"users/{model.Id}")
            {
                Content = content
            };

            var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Dashboard");

            ModelState.AddModelError(string.Empty, "Could not update user");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var token = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkoutApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"users/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Could not delete user.";
                return RedirectToAction("Edit", new { id });
            }

            // Clear session and redirect to login
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

    }
}
