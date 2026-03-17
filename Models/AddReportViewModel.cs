using System.ComponentModel.DataAnnotations;

namespace ClinicCMS.Models
{
    public class AddReportViewModel
    {
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Diagnosis is required")]
        public string Diagnosis { get; set; } = "";

        public string? Tests { get; set; }
        public string? Remarks { get; set; }
    }
}
