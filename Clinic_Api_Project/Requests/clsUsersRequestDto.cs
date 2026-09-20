namespace Clinic_Api_Project.Requests
{
    public class clsUsersRequestDto:clsPersonRequestDto
    {
        public clsUsersRequestDto( string UserName, string Password, int Permissions,string Role, string NationalNo,
            string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath) : base( NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth
                , Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
        {

            this.UserName = UserName;
            this.Password = Password;
            this.Permissions = Permissions;
            this.Role = Role;

            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
        }

        public string UserName { set; get; }

        public string Password { set; get; }

        public int Permissions { set; get; }

        public string Role { set; get; }
    }
}
