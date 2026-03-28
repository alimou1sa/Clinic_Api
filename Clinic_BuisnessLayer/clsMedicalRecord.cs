using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public  class clsMedicalRecord
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int MedicalRecordID { set; get; }

        public string visitDescription { set; get; }

        public string Diagnosis { set; get; }

        public string Notes { set; get; }

        public MedicalRecordDTO MRDTO
        {
            get
            {
                return (new MedicalRecordDTO(this.MedicalRecordID, this.visitDescription, this.Diagnosis, this.Notes));
            }
        }

        public clsMedicalRecord(MedicalRecordDTO MRDTO, enMode cMode = enMode.AddNew)
        {
            this.MedicalRecordID = MRDTO.MedicalRecordID;
            this.visitDescription = MRDTO.visitDescription;
            this.Diagnosis = MRDTO.Diagnosis;
            this.Notes = MRDTO.Notes;

            Mode = cMode;
        }

        public static List<MedicalRecordDTO> GetAllMedicalRecord()
        {
            return clsMedicalRecordData.GetAllMedicalRecord();
        }

        private   bool _AddNewMedicalRecord()
        {
            if (MRDTO == null)
                return false;
                this.MedicalRecordID = clsMedicalRecordData.AddNewMedicalRecord(MRDTO);

            return (this.MedicalRecordID != -1);
        }
        private bool _UpdateMedicalRecord()
        {
            return clsMedicalRecordData.UpdateMedicalRecord(MRDTO);
        }
        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMedicalRecord())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateMedicalRecord();

            }

            return false;
        }
        public static bool Delete(int MedicalRecordID)
        {
            return clsMedicalRecordData.DeleteMedicalRecord(MedicalRecordID);
        }
        public static clsMedicalRecord Find(int MedicalRecordID)
        {

            MedicalRecordDTO MRDTO = clsMedicalRecordData.GetMedicalRecordInfoByID(MedicalRecordID);

            if (MRDTO != null)

            {

                return new clsMedicalRecord(MRDTO, enMode.Update);
            }
            else
                return null;
        }

    }
}
