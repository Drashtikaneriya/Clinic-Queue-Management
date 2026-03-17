using System.ComponentModel.DataAnnotations;

namespace ClinicCMS.Models
{
    public class BookAppointmentViewModel
    {
        [Required(ErrorMessage = "Date is required")]
        public string Date { get; set; } = "";

        [Required(ErrorMessage = "Time slot is required")]
        public string TimeSlot { get; set; } = "";
    }
}
