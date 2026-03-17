using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using ClinicCMS.Models;

namespace ClinicCMS.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public DoctorController(IHttpClientFactory http, IConfiguration config)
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

        public async Task<IActionResult> Queue()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var response = await client.GetAsync($"{_config["ApiBase"]}/doctor/queue");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            var list = new List<DoctorQueueItemModel>();
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                list = JsonSerializer.Deserialize<List<DoctorQueueItemModel>>(json, JsonOpts) ?? new();
            }
            catch { }

            return View(list);
        }

        public IActionResult AddPrescription(int? appointmentId)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            return View(new AddPrescriptionViewModel { AppointmentId = appointmentId ?? 0 });
        }

        [HttpPost]
        public async Task<IActionResult> AddPrescription(AddPrescriptionViewModel model)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            if (model.AppointmentId == 0)
            {
                ViewBag.ApiError = "Please enter a valid Appointment ID.";
                return View(model);
            }

            List<MedicineModel> medicines;
            try
            {
                medicines = JsonSerializer.Deserialize<List<MedicineModel>>(model.MedicinesJson, JsonOpts) ?? new();
            }
            catch
            {
                ViewBag.ApiError = "Medicines data is invalid. Please try again.";
                return View(model);
            }

            var client = GetClient();
            var body = JsonSerializer.Serialize(new { medicines, notes = model.Notes });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{_config["ApiBase"]}/prescriptions/{model.AppointmentId}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Prescription saved successfully!";
                return RedirectToAction("Queue", "Doctor");
            }

            var errJson = await response.Content.ReadAsStringAsync();
            ViewBag.ApiError = ParseError(errJson, "Failed to save prescription.");
            return View(model);
        }

        public IActionResult AddReport(int? appointmentId)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            return View(new AddReportViewModel { AppointmentId = appointmentId ?? 0 });
        }

        [HttpPost]
        public async Task<IActionResult> AddReport(AddReportViewModel model)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            var body = JsonSerializer.Serialize(new
            {
                diagnosis = model.Diagnosis,
                tests     = model.Tests,
                remarks   = model.Remarks
            });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{_config["ApiBase"]}/reports/{model.AppointmentId}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Report saved successfully!";
                return RedirectToAction("Queue", "Doctor");
            }

            var errJson = await response.Content.ReadAsStringAsync();
            ViewBag.ApiError = ParseError(errJson, "Failed to save report.");
            return View(model);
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
