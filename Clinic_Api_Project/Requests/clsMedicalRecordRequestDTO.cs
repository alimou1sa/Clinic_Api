namespace Clinic_Api_Project.Requests
{
    public class clsMedicalRecordRequestDTO
    {
        public clsMedicalRecordRequestDTO( string visitDescription, string Diagnosis, string Notes)
        {
            this.visitDescription = visitDescription;
            this.Diagnosis = Diagnosis;
            this.Notes = Notes;
        }

        public string visitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string Notes { get; set; }
    }
}
