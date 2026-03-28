using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public class clsPeople
    { 
        public enum enMode { AddNew, Update };
        public enMode _Mode;

        public int PersonID { set; get; }
        public string NationalNo { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public DateTime DateOfBirth { set; get; }
        public byte Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }
        public  string _ImagePath { set; get; }

        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }
        public string GenderCaption { get; set; }

        public PeopleDTO PDTO
        {
            get
            {
                return (new PeopleDTO(this.PersonID,this.NationalNo,this.FirstName,this.SecondName,this.ThirdName,this.LastName
                    ,this.DateOfBirth,this.Gendor,this.Address,this.Phone,this.Email,this.NationalityCountryID,this._ImagePath));
            }
        }


        public clsPeople(PeopleDTO peopleDTO , enMode cMode = enMode.AddNew)
        {


            this.PersonID = peopleDTO.PersonID;
            this.NationalNo = peopleDTO.NationalNo;
            this.FirstName = peopleDTO.FirstName;
            if (!string.IsNullOrEmpty(this.SecondName))
                this.SecondName = peopleDTO.SecondName;
            else this.SecondName = " ";

            this.ThirdName = peopleDTO.ThirdName;
            this.LastName = peopleDTO.LastName;
            this.DateOfBirth = peopleDTO.DateOfBirth;
            this.Gendor = peopleDTO.Gendor;
            this.Address = peopleDTO.Address;
            this.Phone = peopleDTO.Phone;
            this.Email = peopleDTO.Email;


                this.NationalityCountryID = peopleDTO.NationalityCountryID;

            this._ImagePath = peopleDTO.ImagePath;

            _Mode = cMode;
        }

        public static clsPeople FindByID(int id)
        {
            PeopleDTO? p =clsPeopleData.GetPeopleInfoByID(id);
            if (p != null)
            {
                return new clsPeople(p, enMode.Update);
            }
            else
            {
                return null;
            }
        }
  
        public static clsPeople FindByNationalNo(string  NationalNo)
        {
            PeopleDTO? p = clsPeopleData.GetPeopleInfoByNationalNo(NationalNo);
            if (p != null)
            {
                return new clsPeople(p, enMode.Update);
            }
            else
            {
                return null;
            }
        }
      
        bool _AddNewPerson()
        {
            if (PDTO == null || string.IsNullOrEmpty(PDTO.NationalNo) || string.IsNullOrEmpty(PDTO.FirstName)
                || string.IsNullOrEmpty(PDTO.LastName) || string.IsNullOrEmpty(PDTO.Email)
                || PDTO.NationalityCountryID <= 0)
                return false;

                this.PersonID = clsPeopleData.AddNewPeople(PDTO);
            return (this.PersonID != -1);
        }

        bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePeople(PDTO);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    return _AddNewPerson();

                case enMode.Update:
                    return _UpdatePerson();

                default:
                    return false;
            }
        }

        public static bool DeletePerson(int id)
        {
            return clsPeopleData.DeletePeople(id);
        }

        public static bool IsPersonExistByID(int id)
        {
            return   clsPeopleData.IsPeopleExisteByID(id);
        }

        public static bool IsPersonExisByNAtionalNot(string  NationalNo)
        {
            return clsPeopleData.IsPeopleExisteByNationalNo(NationalNo);
        }
    }
}
