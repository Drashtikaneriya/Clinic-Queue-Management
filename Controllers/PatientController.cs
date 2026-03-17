using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using ClinicCMS.Models;

namespace ClinicCMS.Controllers
{
    public class PatientController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public PatientController(IHttpClientFactory http, IConfiguration config)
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

        public IActionResult Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult BookAppointment()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            return View(new BookAppointmentViewModel { Date = DateTime.Today.ToString("yyyy-MM-dd") });
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointmentViewModel model)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            var body = JsonSerializer.Serialize(new { date = model.Date, timeSlot = model.TimeSlot });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{_config["ApiBase"]}/appointments", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Appointment booked successfully!";
                return RedirectToAction("MyAppointments", "Patient");
            }

            var errJson = await response.Content.ReadAsStringAsync();
            ViewBag.ApiError = ParseError(errJson, "Booking failed. This slot may be taken.");
            return View(model);
        }

        public async Task<IActionResult> MyAppointments()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/appointments/my");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            var list = new List<AppointmentModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<AppointmentModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
        }

        public async Task<IActionResult> AppointmentDetails(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/appointments/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction("MyAppointments", "Patient");
            }

            AppointmentModel? appt = null;
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                appt = JsonSerializer.Deserialize<AppointmentModel>(json, JsonOpts);
            }
            catch { }

            if (appt == null) return RedirectToAction("MyAppointments", "Patient");
            return View(appt);
        }

        public async Task<IActionResult> MyPrescriptions()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/prescriptions/my");
            var list = new List<PrescriptionModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<PrescriptionModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
        }

        public async Task<IActionResult> MyReports()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/reports/my");
            var list = new List<ReportModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<ReportModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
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
    }
}
