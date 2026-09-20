using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public  class clsPatients:clsPeople
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int PatientID { set; get; }

        public PatientDto PDTO
        {
            get
            {
                return (new PatientDto(this.PatientID,this.PersonID));
            }
        }

        public FullPatientDto FPDTO
        {
            get
            {
                return (new FullPatientDto(this.PatientID, this.PersonID, this.NationalNo
                   , this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address
                   , this.Phone, this.Email, this.NationalityCountryID, this._ImagePath));
            }

        }

        public PatientViewAllDto PVDTO
        {
            get
            {
                return (new PatientViewAllDto(this.PatientID,this.FirstName, this.DateOfBirth, this.GenderCaption, this.Phone, this.Email,
                   this.Address));
            }
        }


        public clsPatients(FullPatientDto  FPDTO, enMode cMode = enMode.AddNew) : base(FPDTO)
        {
            this.PatientID = FPDTO.PatientID;


            this.PersonID = FPDTO.PersonID;
            this.FirstName = FPDTO.FirstName;
            this.SecondName = FPDTO.SecondName;
            this.ThirdName = FPDTO.ThirdName;
            this.LastName = FPDTO.LastName;
            this.NationalNo = FPDTO.NationalNo;
            this.DateOfBirth = FPDTO.DateOfBirth;
            this.Gendor = FPDTO.Gendor;
            this.Address = FPDTO.Address;
            this.Phone = FPDTO.Phone;
            this.Email = FPDTO.Email;
            this.NationalityCountryID = FPDTO.NationalityCountryID;
            this._ImagePath = FPDTO.ImagePath;

            Mode = cMode;
        }
        public static List<PatientViewAllDto> GetAllPatients()
        {
            return clsPatientsData.GetAllPatients();
        }
    
        private bool _AddNewPatient()
        {
            if (PDTO == null) return false;
            this.PatientID = clsPatientsData.AddNewPatient(PDTO);

            return (this.PatientID != -1);
        }
     
        private bool _UpdatePatient()
        {
            return clsPatientsData.UpdatePatient(PDTO);
        }

        public bool Save()
        {
            base._Mode = (clsPeople.enMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPatient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePatient();

            }

            return false;
        }
    
        public bool DeletePatient()
        {

            bool IsPatientDeleted = false;

            IsPatientDeleted = clsPatientsData.DeletePatient(this.PatientID);
            if (!IsPatientDeleted)
                return false;
            return clsPeople.DeletePerson(this.PersonID);
        }

        public static clsPatients Find(int PatientID)
        {

            PatientDto PDTO = clsPatientsData.GetPatientInfoByID(PatientID);

            if (PDTO != null)
            {
                clsPeople people = clsPeople.FindByID(PDTO.PersonID);
                if (people != null)
                {
                    FullPatientDto Fdto = new FullPatientDto(PDTO.PatientID, PDTO.PersonID, people.NationalNo
                        , people.FirstName, people.SecondName, people.ThirdName, people.LastName, people.DateOfBirth, people.Gendor, people.Address
                        , people.Phone, people.Email, people.NationalityCountryID, people._ImagePath);

                    return new clsPatients(Fdto, enMode.Update);
                }
                else
                    return null;
            }
            else
                return null;
        }

        public static clsPatients FindByPersonID(int personID)
        {
            PatientDto PDTO = clsPatientsData.GetPatientInfoByPersonID(personID); 

            if (PDTO == null) return null;

            clsPeople people = clsPeople.FindByID(PDTO.PersonID);
            if (people == null) return null;

            FullPatientDto Fdto = new FullPatientDto(PDTO.PatientID, PDTO.PersonID, people.NationalNo
                , people.FirstName, people.SecondName, people.ThirdName, people.LastName, people.DateOfBirth, people.Gendor, people.Address
                , people.Phone, people.Email, people.NationalityCountryID, people._ImagePath);

            return new clsPatients(Fdto, enMode.Update);
        }
    }
}
