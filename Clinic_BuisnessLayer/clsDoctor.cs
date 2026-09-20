using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Clinic_DataAccessLayer.clsDoctorData;

namespace Clinic_BuisnessLayer
{
    public  class clsDoctor:clsPeople
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int DoctorID { set; get; }

        public string Specialization { set; get; }

        public DoctorViewAllDto DVDTO
        {
            get
            {
                return (new DoctorViewAllDto(this.DoctorID, this.Specialization, this.PersonID, this.NationalNo
                    , this.GenderCaption, this.FullName, this.Email, this.Phone));
            }
        }

        public FullDoctorDTO FDDTO
        {
            get
            {
                return (new FullDoctorDTO(this.DoctorID, this.Specialization, this.PersonID, this.NationalNo
                   , this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address
                   , this.Phone, this.Email, this.NationalityCountryID, this._ImagePath));
            }

        }
        public DoctorDTO DDTO
        {
            get
            {
                return (new DoctorDTO(this.DoctorID, this.Specialization, this.PersonID));
            }
        }

        public clsDoctor(FullDoctorDTO FDDTO, enMode cMode = enMode.AddNew) : base(FDDTO)
        {
            this.DoctorID = FDDTO.DoctorID;
            this.Specialization = FDDTO.Specialization;


            this.PersonID = FDDTO.PersonID;
            this.FirstName = FDDTO.FirstName;
            this.SecondName = FDDTO.SecondName;
            this.ThirdName = FDDTO.ThirdName;
            this.LastName = FDDTO.LastName;
            this.NationalNo = FDDTO.NationalNo;
            this.DateOfBirth = FDDTO.DateOfBirth;
            this.Gendor = FDDTO.Gendor;
            this.Address = FDDTO.Address;
            this.Phone = FDDTO.Phone;
            this.Email = FDDTO.Email;
            this.NationalityCountryID = FDDTO.NationalityCountryID;
            this._ImagePath = FDDTO.ImagePath;

            Mode = cMode;
        }

        public static List<DoctorViewAllDto> GetAllDoctor()
        {
            return clsDoctorData.GetAllDoctor();
        }
        private bool AddNewDoctor()
        {
            if (DDTO == null||string.IsNullOrEmpty(DDTO.Specialization))
                return false ;
            this.DoctorID = clsDoctorData.AddNewDoctor(DDTO);

            return (this.DoctorID != -1);
        }
        private bool UpdateDoctor()
        {
            return clsDoctorData.UpdateDoctor(DDTO);
        }
        public bool Save()
        {
            base._Mode = (clsPeople.enMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (AddNewDoctor())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return UpdateDoctor();

            }

            return false;
        }

        public static clsDoctor Find(int DoctorID)
        {

            DoctorDTO DDTO = clsDoctorData.GetDoctorInfoByID(DoctorID);

            if (DDTO != null)
            {
                clsPeople people = clsPeople.FindByID(DDTO.PersonID);
                if (people != null)
                {
                    FullDoctorDTO dto = new FullDoctorDTO(DDTO.DoctorID, DDTO.Specialization, DDTO.PersonID, people.NationalNo
                        , people.FirstName, people.SecondName, people.ThirdName, people.LastName, people.DateOfBirth, people.Gendor, people.Address
                        , people.Phone, people.Email, people.NationalityCountryID, people._ImagePath);

                    return new clsDoctor(dto, enMode.Update);
                }
                else
                    return null;
            }
            else
                return null;
        }

        public bool DeleteDoctor()
        {

            bool IsDoctorDeleted = false;

            IsDoctorDeleted = clsDoctorData.DeleteDoctor(this.DoctorID);
            if (!IsDoctorDeleted)
                return false;
            return clsPeople.DeletePerson(this.PersonID);
        }



        public static clsDoctor FindByPersonID(int personID)
        {
            DoctorDTO DDTO = clsDoctorData.GetDoctorInfoByPersonID(personID); 

            if (DDTO == null) return null;

            clsPeople people = clsPeople.FindByID(DDTO.PersonID);
            if (people == null) return null;

            FullDoctorDTO dto = new FullDoctorDTO(DDTO.DoctorID, DDTO.Specialization, DDTO.PersonID, people.NationalNo
                , people.FirstName, people.SecondName, people.ThirdName, people.LastName, people.DateOfBirth, people.Gendor, people.Address
                , people.Phone, people.Email, people.NationalityCountryID, people._ImagePath);

            return new clsDoctor(dto, enMode.Update);
        }


    }
}
