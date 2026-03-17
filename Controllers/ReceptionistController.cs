using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using ClinicCMS.Models;

namespace ClinicCMS.Controllers
{
    public class ReceptionistController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public ReceptionistController(IHttpClientFactory http, IConfiguration config)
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

        public async Task<IActionResult> Queue(string? date)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var selectedDate = date ?? DateTime.Today.ToString("yyyy-MM-dd");
            ViewBag.SelectedDate = selectedDate;

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/queue?date={selectedDate}");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            var list = new List<QueueEntryModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<QueueEntryModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status, string date)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var body = JsonSerializer.Serialize(new { status });
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{_config["ApiBase"]}/queue/{id}")
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            await client.SendAsync(request);

            return RedirectToAction("Queue", "Receptionist", new { date });
        }

        public async Task<IActionResult> Display(string? date)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var selectedDate = date ?? DateTime.Today.ToString("yyyy-MM-dd");
            ViewBag.SelectedDate = selectedDate;

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/queue?date={selectedDate}");

            var list = new List<QueueEntryModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<QueueEntryModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
        }
    }
}
