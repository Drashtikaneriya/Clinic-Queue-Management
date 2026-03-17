using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using ClinicCMS.Models;

namespace ClinicCMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public AdminController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        private HttpClient GetClient()
        {
            var client = _http.CreateClient();
            var token = HttpContext.Session.GetString("Token");
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        private bool IsAuth() => !string.IsNullOrEmpty(HttpContext.Session.GetString("Token"));

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/admin/clinic");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            ClinicModel? clinic = null;
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                clinic = JsonSerializer.Deserialize<ClinicModel>(json, JsonOpts);
            }
            catch { }

            return View(clinic);
        }

        public async Task<IActionResult> Users()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var users = await FetchUsers();
            ViewBag.Users = users;
            return View(new CreateUserViewModel());
        }

        [HttpPost]
        [ActionName("Users")]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                ViewBag.Users = await FetchUsers();
                return View(model);
            }

            var client = GetClient();
            var body = JsonSerializer.Serialize(new
            {
                name     = model.Name,
                email    = model.Email,
                password = model.Password,
                role     = model.Role,
                phone    = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone
            });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{_config["ApiBase"]}/admin/users", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"{Capitalize(model.Role)} '{model.Name}' created successfully!";
                return RedirectToAction("Users", "Admin");
            }

            var errJson = await response.Content.ReadAsStringAsync();
            TempData["Error"] = ParseError(errJson, "Failed to create user.");
            return RedirectToAction("Users", "Admin");
        }

        private async Task<List<UserModel>> FetchUsers()
        {
            try
            {
                var client = GetClient();
                var response = await client.GetAsync($"{_config["ApiBase"]}/admin/users");
                if (!response.IsSuccessStatusCode) return new List<UserModel>();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<UserModel>>(json, JsonOpts) ?? new List<UserModel>();
            }
            catch { return new List<UserModel>(); }
        }

        private static string ParseError(string json, string fallback)
        {
            try
            {
                var el = JsonSerializer.Deserialize<JsonElement>(json);
                if (el.TryGetProperty("message", out var m)) return m.GetString() ?? fallback;
            }
            catch { }
            return fallback;
        }

        private static string Capitalize(string s) =>
            string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
    }
}
