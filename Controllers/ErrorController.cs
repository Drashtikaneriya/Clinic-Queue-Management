using Microsoft.AspNetCore.Mvc;

namespace ClinicCMS.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index(int code = 500)
        {
            ViewBag.Code = code;
            return View();
        }
    }
}
