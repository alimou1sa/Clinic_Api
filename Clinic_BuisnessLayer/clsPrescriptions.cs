using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public  class clsPrescriptions
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int PrescriptionID { set; get; }

        public int MedicalRecordID { set; get; }

        public string MedicationName { set; get; }

        public string Dosage { set; get; }

        public string Frequency { set; get; }

        public DateTime StartDate { set; get; }

        public DateTime EndDate { set; get; }

        public string SpecialInstructions { set; get; }

        public PrescriptionsDTO PDTO
        {
            get
            {
                return (new PrescriptionsDTO(this.PrescriptionID, this.MedicalRecordID, this.MedicationName, this.Dosage,this.Frequency,
                    this.StartDate ,this.EndDate,this.SpecialInstructions));
            }
        }
        public clsPrescriptions(PrescriptionsDTO PDTO, enMode cMode = enMode.AddNew)
        {
            this.PrescriptionID = PDTO.PrescriptionID;
            this.MedicalRecordID = PDTO.MedicalRecordID;
            this.MedicationName = PDTO.MedicationName;
            this.Dosage = PDTO.Dosage;
            this.Frequency = PDTO.Frequency;
            this.StartDate = PDTO.StartDate;
            this.EndDate = PDTO.EndDate;
            this.SpecialInstructions = PDTO.SpecialInstructions;

            Mode = cMode;
        }
        public static List<PrescriptionsDTO> GetAllPrescriptions()
        {
            return clsPrescriptionsData.GetAllPrescriptions();
        }
        private bool _AddNewPrescriptions()
        {
            //call DataAccess Layer 
            if (PDTO == null) return false;
                this.MedicalRecordID = clsPrescriptionsData.AddNewPrescriptions(PDTO);

            return (this.MedicalRecordID != -1);
        }

        private bool _UpdatePrescriptions()
        {
            return clsPrescriptionsData.UpdatePrescriptions(PDTO);
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPrescriptions())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePrescriptions();

            }

            return false;
        }

        public static bool Delete(int PrescriptionID)
        {
            return clsPrescriptionsData.DeletePrescriptions(PrescriptionID);
        }
        public static clsPrescriptions Find(int PrescriptionID)
        {

            PrescriptionsDTO PDTO = clsPrescriptionsData.GetPrescriptionsInfoByID(PrescriptionID);

            if (PDTO != null)

            {

                return new clsPrescriptions(PDTO, enMode.Update);
            }
            else
                return null;
        }


    }
}
