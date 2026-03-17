namespace ClinicCMS.Models
{
    public class QueueInfoModel
    {
        public int Id { get; set; }
        public int Token { get; set; }
        public string Status { get; set; } = "";
    }

    public class AppointmentModel
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public string TimeSlot { get; set; } = "";
        public string Status { get; set; } = "";
        public QueueInfoModel? Queue { get; set; }
        public PrescriptionModel? Prescription { get; set; }
        public ReportModel? Report { get; set; }
    }
}
