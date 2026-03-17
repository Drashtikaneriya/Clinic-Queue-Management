namespace ClinicCMS.Models
{
    public class PrescriptionModel
    {
        public int Id { get; set; }
        public List<MedicineModel> Medicines { get; set; } = new();
        public string? Notes { get; set; }
        public string? CreatedAt { get; set; }
    }
}
