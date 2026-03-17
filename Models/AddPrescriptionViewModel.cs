namespace ClinicCMS.Models
{
    public class AddPrescriptionViewModel
    {
        public int AppointmentId { get; set; }
        public string MedicinesJson { get; set; } = "[]";
        public string? Notes { get; set; }
    }
}
