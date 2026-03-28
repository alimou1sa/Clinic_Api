using Clinic_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_BuisnessLayer
{
    public  class clsUsers:clsPeople
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int UserID { set; get; }

        public string UserName { set; get; }

        public string Password { set; get; }

        public int Permissions { set; get; }

        public UsersByPersonIDDto UPDTO
        {
            get
            {
                return (new UsersByPersonIDDto(this.UserID,this.UserName,this.Password,this.Permissions,this.PersonID));
            }
        }

        public UserDto UDTO
        {
            get
            {
                return (new UserDto(this.UserID, this.UserName, this.Password, this.Permissions, this.PersonID,this.NationalNo
                   ,this.FirstName,this.SecondName,this.ThirdName,this.LastName,this.DateOfBirth,this.Gendor,this.Address
                   ,this.Phone,this.Email,this.NationalityCountryID,this._ImagePath));
            }

        }

        public UserViewAllDto UVDTO
        {
            get
            {
                return (new UserViewAllDto(this.UserID,  this.DateOfBirth,this.Gendor,this.Phone,this.Email,
                   this.Address,this.UserName, this.Password, this.Permissions));
            }
        }

        public clsUsers(UserDto UDTO, enMode cMode = enMode.AddNew):base(UDTO)
        {
            this.UserID = UDTO.UserID;
            this.UserName = UDTO.UserName;
            this.Password = UDTO.Password;
            this.Permissions = UDTO.Permissions;

            this.PersonID = UDTO.PersonID;
            this.FirstName = UDTO.FirstName;
            this.SecondName = UDTO.SecondName;
            this.ThirdName = UDTO.ThirdName;
            this.LastName = UDTO.LastName;
            this.NationalNo = UDTO.NationalNo;
            this.DateOfBirth = UDTO.DateOfBirth;
            this.Gendor = UDTO.Gendor;
            this.Address = UDTO.Address;
            this.Phone = UDTO.Phone;
            this.Email = UDTO.Email;
            this.NationalityCountryID = UDTO.NationalityCountryID;
            this._ImagePath = UDTO.ImagePath;

            Mode = cMode;
        }
       
        public static List<UserViewAllDto> GetAllUsers()
        {
            return  clsUsersData.GetAllUsers();
        }

        private bool _AddNewUsers()
        {
            if (UPDTO == null || string.IsNullOrEmpty(UPDTO.UserName) || string.IsNullOrEmpty(UPDTO.Password))
                return false ;
            this.UserID = clsUsersData.AddNewUsers(UPDTO);

            return (this.UserID != -1);
        }

        private bool _UpdateUsers()
        {
            return  clsUsersData.UpdateUsers(UPDTO);
        }

        public bool Save()
        {
            base._Mode = (clsPeople.enMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUsers())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return  _UpdateUsers();

            }

            return false;
        }

        public  bool DeleteUser()
        {

            bool IsUserrDeleted = false;

            IsUserrDeleted =  clsUsersData.DeleteUsers(this .UserID);
            if (!IsUserrDeleted)
                return false;
            return  clsPeople.DeletePerson(this.PersonID);

        }

        public static bool IsUserExisteByUserName(string UserName)
        {
            return  clsUsersData.IsUserExisteByUserName(UserName);
        }

        public static clsUsers Find(int UserID)
        {

            UsersByPersonIDDto UPDTO = clsUsersData.GetUsersInfoByID(UserID);

            if (UPDTO != null)
            {
                clsPeople people= clsPeople.FindByID(UPDTO.PersonID);
                if(people!=null)
                {
                    UserDto dto = new UserDto(UPDTO.UserID, UPDTO.UserName, UPDTO.Password, UPDTO.Permissions, UPDTO.PersonID, people.NationalNo
                        , people.FirstName, people.SecondName, people.ThirdName, people.LastName, people.DateOfBirth, people.Gendor, people.Address
                        , people.Phone, people.Email, people.NationalityCountryID, people._ImagePath);

                    return new clsUsers(dto, enMode.Update);
                }
                else
                                    return null;
            }
            else
                return null;
        }
   
    
    
    
    }
}
