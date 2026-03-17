namespace ClinicCMS.Models
{
    public class ReportModel
    {
        public int Id { get; set; }
        public string Diagnosis { get; set; } = "";
        public string? Tests { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedAt { get; set; }
    }
}
