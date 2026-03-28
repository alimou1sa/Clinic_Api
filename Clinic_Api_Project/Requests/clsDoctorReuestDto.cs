using Clinic_DataAccessLayer;

namespace Clinic_Api_Project.Requests
{
    public class clsDoctorReuestDto:clsPersonRequestDto
    {
      
            public clsDoctorReuestDto( string Specialization, string NationalNo, string FirstName, string SecondName,
                string ThirdName, string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email,
                int NationalityCountryID, string ImagePath) : base( NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth
                , Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
            {


                this.Specialization = Specialization;
                this.NationalNo = NationalNo;
                this.FirstName = FirstName;
                this.SecondName = SecondName;
                this.ThirdName = ThirdName;
                this.LastName = LastName;
                this.DateOfBirth = DateOfBirth;
                this.Gendor = Gendor;
                this.Address = Address;
                this.Phone = Phone;
                this.Email = Email;
                this.NationalityCountryID = NationalityCountryID;
                this.ImagePath = ImagePath;
            }

            public string Specialization { get; set; }
    }


}
