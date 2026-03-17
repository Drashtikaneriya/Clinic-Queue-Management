namespace ClinicCMS.Models
{
    public class ClinicCountsModel
    {
        public int Doctors { get; set; }
        public int Receptionists { get; set; }
        public int Patients { get; set; }
        public int Appointments { get; set; }
    }

    public class ClinicModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public ClinicCountsModel? Counts { get; set; }
    }
}
