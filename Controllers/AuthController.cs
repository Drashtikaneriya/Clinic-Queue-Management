using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using ClinicCMS.Models;

namespace ClinicCMS.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;

        public AuthController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectByRole(HttpContext.Session.GetString("UserRole") ?? "");

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _http.CreateClient();
            var body = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync($"{_config["ApiBase"]}/auth/login", content);
            }
            catch
            {
                ViewBag.ApiError = "Cannot reach the server. Please try again.";
                return View(model);
            }

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.ApiError = ParseErrorMessage(json, "Invalid email or password.");
                return View(model);
            }

            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<JsonElement>(json);

            var token = data.GetProperty("token").GetString() ?? "";
            var user = data.GetProperty("user");

            HttpContext.Session.SetString("Token", token);
            HttpContext.Session.SetString("UserName", user.GetProperty("name").GetString() ?? "");
            HttpContext.Session.SetString("UserRole", user.GetProperty("role").GetString() ?? "");
            HttpContext.Session.SetString("ClinicName", user.GetProperty("clinicName").GetString() ?? "");

            return RedirectByRole(user.GetProperty("role").GetString() ?? "");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        private IActionResult RedirectByRole(string role) => role switch
        {
            "admin"        => RedirectToAction("Index", "Admin"),
            "patient"      => RedirectToAction("Index", "Patient"),
            "receptionist" => RedirectToAction("Queue", "Receptionist"),
            "doctor"       => RedirectToAction("Queue", "Doctor"),
            _              => RedirectToAction("Login", "Auth")
        };

        private static string ParseErrorMessage(string json, string fallback)
        {
            try
            {
                var el = JsonSerializer.Deserialize<JsonElement>(json);
                if (el.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? fallback;
            }
            catch { }
            return fallback;
        }
    }
}
