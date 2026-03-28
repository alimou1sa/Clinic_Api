namespace Clinic_Api_Project.Requests
{
    public class clsAppointmentRequestDTO
    {

            public clsAppointmentRequestDTO(int PatientID, int StatusID, int MedicalRecordID,
                int PaymentID, int DoctorID, DateTime AppointmentDateAndTime)
            {
                this.PatientID = PatientID;
                this.StatusID = StatusID;
                this.MedicalRecordID = MedicalRecordID;
                this.PaymentID = PaymentID;
                this.DoctorID = DoctorID;
                this.AppointmentDateAndTime = AppointmentDateAndTime;
            }

            public int PatientID { get; set; }
            public int StatusID { get; set; }
            public int MedicalRecordID { get; set; }
            public int PaymentID { get; set; }
            public int DoctorID { get; set; }
            public DateTime AppointmentDateAndTime { get; set; }
        }
    
}
