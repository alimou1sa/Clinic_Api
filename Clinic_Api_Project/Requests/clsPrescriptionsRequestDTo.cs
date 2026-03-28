namespace Clinic_Api_Project.Requests
{
    public class clsPrescriptionsRequestDTo
    {
        public clsPrescriptionsRequestDTo( int MedicalRecordID, string MedicationName, string Dosage, string Frequency, DateTime StartDate
            , DateTime EndDate, string SpecialInstructions)
        {
            this.MedicalRecordID = MedicalRecordID;
            this.MedicationName = MedicationName;
            this.Dosage = Dosage;
            this.Frequency = Frequency;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.SpecialInstructions = SpecialInstructions;

        }
        public int MedicalRecordID { set; get; }

        public string MedicationName { set; get; }

        public string Dosage { set; get; }

        public string Frequency { set; get; }

        public DateTime StartDate { set; get; }

        public DateTime EndDate { set; get; }

        public string SpecialInstructions { set; get; }

    }
}
