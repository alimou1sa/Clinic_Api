using Clinic_DataAccessLayer;

namespace Clinic_BuisnessLayer
{
    public class clsAppointment
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int AppointmentID { set; get; }
        public int PatientID { set; get; }
        public int StatusID { set; get; }
        public int MedicalRecordID { set; get; }
        public int PaymentID { set; get; }
        public int DoctorID { set; get; }
        public DateTime AppointmentDateAndTime { set; get; }
   
        public AppointmentDTO ADTO
        {
            get
            {
                return (new AppointmentDTO(this.AppointmentID, this.PatientID, this.StatusID, this.MedicalRecordID, this.PaymentID
                , this.DoctorID, this.AppointmentDateAndTime));
            }
        }

        public clsAppointment(AppointmentDTO ADTO, enMode cMode = enMode.AddNew)
        {
            this.AppointmentID = ADTO.AppointmentID;
            this.PatientID = ADTO. PatientID;
            this.StatusID = ADTO.StatusID;
            this.MedicalRecordID = ADTO.MedicalRecordID;
            this.PaymentID = ADTO.PaymentID;
            this.DoctorID = ADTO.DoctorID;
            this.AppointmentDateAndTime = ADTO.AppointmentDateAndTime;
            Mode = cMode;
        }
        public static List<AppointmentDTO> GetAllAppointment()
        {
            return clsAppointmentData.GetAllAppointment();
        }
        private bool _AddNewAppointment()
        {
            if (ADTO == null ||
                    ADTO.PatientID <= 0 || ADTO.DoctorID <= 0 || ADTO.AppointmentID <= 0)
                return false;
                this.AppointmentID=clsAppointmentData.AddNewAppointment(ADTO);

            return (this.AppointmentID != -1);
        }

        public  bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if ( _AddNewAppointment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return  _UpdateAppointment();

            }

            return false;
        }
        public static bool Delete(int AppointmentID)
        {
            return  clsAppointmentData.DeleteAppointment(AppointmentID);
        }

        public static clsAppointment Find(int AppointmentID)
        {

            AppointmentDTO ADTO = clsAppointmentData.GetAppointmentInfoByID(AppointmentID);

            if (ADTO != null)
      
            {

                return new clsAppointment(ADTO, enMode.Update);
            }
            else
                return null;
        }
        private bool _UpdateAppointment()
        {
            return clsAppointmentData.UpdateAppointment(ADTO);
        }

        public static bool IsActiveAppointmentExisteByPatientIDAndDoctorID(int PatientID, int DoctorID)
        {
            return clsAppointmentData.IsActiveAppointmentExisteByPatientIDAndDoctorID(PatientID, DoctorID);
        }
    }
}
