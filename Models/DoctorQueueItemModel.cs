namespace ClinicCMS.Models
{
    public class DoctorQueuePatientModel
    {
        public string Name { get; set; } = "";
    }

    public class DoctorQueueItemModel
    {
        public int Token { get; set; }
        public string Status { get; set; } = "";
        public int AppointmentId { get; set; }
        public DoctorQueuePatientModel? Patient { get; set; }
    }
}
