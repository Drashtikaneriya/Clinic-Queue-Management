namespace ClinicCMS.Models
{
    public class QueuePatientModel
    {
        public string Name { get; set; } = "";
        public string? Phone { get; set; }
    }

    public class QueueAppointmentModel
    {
        public string TimeSlot { get; set; } = "";
        public QueuePatientModel? Patient { get; set; }
    }

    public class QueueEntryModel
    {
        public int Id { get; set; }
        public int Token { get; set; }
        public string Status { get; set; } = "";
        public QueueAppointmentModel? Appointment { get; set; }
    }
}
