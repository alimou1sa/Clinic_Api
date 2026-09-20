using Library_Manegment_System;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Clinic_DataAccessLayer.clsDoctorData;

namespace Clinic_DataAccessLayer
{

    public class UserViewAllDto
    {
        public UserViewAllDto(int UserID, DateTime DateOfBirth, byte Gendor, string Phone , string Email, string  Addrees,
            string UserName,string PasswordHash, int Permissions, string Role, string RefreshTokenHash,
            DateTime? RefreshTokenExpiresAt, DateTime? RefreshTokenRevokedAt)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.PasswordHash = PasswordHash;
            this.Permissions = Permissions;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Phone = Phone;
            this.Email = Email;
            this.Addrees = Addrees;
            this.Role = Role;
            this.RefreshTokenHash = RefreshTokenHash;
            this.RefreshTokenExpiresAt = RefreshTokenExpiresAt;
            this .RefreshTokenRevokedAt = RefreshTokenRevokedAt;
        }
        public int UserID{ get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor { get; set; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string  Addrees { set; get; }
        public string  UserName { get; set; }
        public string PasswordHash { set; get; }
        public int Permissions { set; get; }
        public string Role { set; get; }
        public string RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenRevokedAt { get; set; }
    }

    public class UserDto : PeopleDTO
    { 
        public UserDto(int UserID,string UserName,  string PasswordHash,int Permissions, int PersonID, string Role,
            string RefreshTokenHash, DateTime? RefreshTokenExpiresAt, DateTime? RefreshTokenRevokedAt, string NationalNo, 
            string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath):base(PersonID,NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth
                ,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
        {
            this.UserID = UserID;
            this.UserName = UserName;
           this.PasswordHash = PasswordHash;
            this.Permissions = Permissions;
            this.PersonID = PersonID;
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
            this.Role = Role;
            this.RefreshTokenHash = RefreshTokenHash;
            this.RefreshTokenExpiresAt = RefreshTokenExpiresAt;
            this.RefreshTokenRevokedAt = RefreshTokenRevokedAt;

        }


        public int UserID { set; get; }

        public string UserName { set; get; }

        public string PasswordHash { set; get; }

        public string Role { set; get; }
        public int Permissions { set; get; }
        public string RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenRevokedAt { get; set; }
    }

    public class AddUserDto
    {
        public AddUserDto(int UserID, string UserName, string PasswordHash, int Permissions, int PersonID, string Role)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.PasswordHash = PasswordHash;
            this.Permissions = Permissions;
            this.PersonID = PersonID;
            this.Role = Role;

        }


        public int UserID { set; get; }
        public string UserName { set; get; }
        public string PasswordHash { set; get; }
        public int Permissions { set; get; }
        public int PersonID { get; set; }
        public string Role { set; get; }
    }

    public class UsersByPersonIDDto
    {
        public UsersByPersonIDDto(int UserID, string UserName, string PasswordHash, int Permissions, int PersonID, string Role
            , string RefreshTokenHash, DateTime? RefreshTokenExpiresAt, DateTime? RefreshTokenRevokedAt)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.PasswordHash = PasswordHash;
            this.Permissions = Permissions;
            this.PersonID = PersonID;
            this.Role = Role;
            this.RefreshTokenHash = RefreshTokenHash;
            this.RefreshTokenExpiresAt = RefreshTokenExpiresAt;
            this.RefreshTokenRevokedAt = RefreshTokenRevokedAt;
        }


        public int UserID { set; get; }
        public string UserName { set; get; }
        public string PasswordHash { set; get; }
        public int Permissions { set; get; }
        public int PersonID { get; set; }
        public string Role { set; get; }
        public string RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenRevokedAt { get; set; }
    }

    public class clsUsersData
    {
        public static List<UserViewAllDto> GetAllUsers()
        {

            List<UserViewAllDto> UList = new List<UserViewAllDto>();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = "select * from UserInfo ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())

                            {   string RefreshTokenHash = "";
                                DateTime RefreshTokenExpiresAt = DateTime.Now;
                                DateTime RefreshTokenRevokedAt = DateTime.Now;

                                if (reader["RefreshTokenHash"] != DBNull.Value)
                                    RefreshTokenHash = reader.GetString(reader.GetOrdinal("RefreshTokenHash"));
                                else
                                    RefreshTokenHash = "NULL";

                                if (reader["RefreshTokenExpiresAt"] != DBNull.Value)
                                    RefreshTokenExpiresAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenExpiresAt"));
                                else
                                    RefreshTokenExpiresAt = DateTime.MinValue;

                                if (reader["RefreshTokenRevokedAt"] != DBNull.Value)
                                    RefreshTokenRevokedAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenRevokedAt"));
                                else
                                    RefreshTokenRevokedAt = DateTime.MinValue;



                                UserViewAllDto UserViewAllDto = new UserViewAllDto( 
reader.GetInt32(reader.GetOrdinal("UserID")),
reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
reader.GetByte(reader.GetOrdinal("Gendor")),
reader.GetString(reader.GetOrdinal("Phone")),
reader.GetString(reader.GetOrdinal("Email")),
reader.GetString(reader.GetOrdinal("Address")),
reader.GetString(reader.GetOrdinal("UserName")),
reader.GetString(reader.GetOrdinal("PasswordHash")),
reader.GetInt32(reader.GetOrdinal("Permissions"))
, reader.GetString(reader.GetOrdinal("Role")), RefreshTokenHash, RefreshTokenExpiresAt, RefreshTokenRevokedAt
);
                                UList.Add(UserViewAllDto);
                            }

                        }
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                UList = null;
            }
            return UList;

        }


        public static int AddNewUsers(AddUserDto AddUserDto)
        {
            int ID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();

                    string query = @"INSERT INTO [dbo].[Users] 
(              
 [UserName],              
 [PasswordHash],              
 [Permissions],   
 [PersonID],
[Role]
)
  VALUES 
(

@UserName 
,@PasswordHash
,@Permissions 
,@PersonID ,
@Role

)
SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"UserName", AddUserDto.UserName);
                        command.Parameters.AddWithValue(@"PasswordHash", AddUserDto.PasswordHash);
                        command.Parameters.AddWithValue(@"Permissions", AddUserDto.Permissions);
                        command.Parameters.AddWithValue(@"PersonID", AddUserDto. PersonID);
                        command.Parameters.AddWithValue(@"Role", AddUserDto.Role);

                        object result =  command.ExecuteScalar();

                        int insertedID = -1;
                        if (result != null && int.TryParse(result.ToString(), out insertedID))
                        {
                            ID = insertedID;
                        }

                    }
                }

            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                return 0;
            }

            return ID;
        }

        public static bool UpdateUsers(UsersByPersonIDDto UsersByPersonIDDto)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = @"UPDATE [dbo].[Users]  set                   
 [UserName] =@UserName,                  
[Permissions]=@Permissions,
 [PersonID] =@PersonID,
[RefreshTokenHash]=@RefreshTokenHash,
[RefreshTokenExpiresAt]=@RefreshTokenExpiresAt,
[RefreshTokenRevokedAt]=@RefreshTokenRevokedAt
 Where UserID=@UserID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"UserID", UsersByPersonIDDto.UserID);
                        command.Parameters.AddWithValue(@"UserName", UsersByPersonIDDto.UserName);
                        command.Parameters.AddWithValue(@"Permissions", UsersByPersonIDDto. Permissions);
                        command.Parameters.AddWithValue(@"PersonID", UsersByPersonIDDto.PersonID);


                        if (UsersByPersonIDDto.RefreshTokenHash != "" && UsersByPersonIDDto.RefreshTokenHash != null)
                            command.Parameters.AddWithValue(@"RefreshTokenHash", UsersByPersonIDDto.RefreshTokenHash);
                        else
                            command.Parameters.AddWithValue(@"RefreshTokenHash", System.DBNull.Value);

                        if (UsersByPersonIDDto.RefreshTokenExpiresAt != DateTime.MinValue && UsersByPersonIDDto.RefreshTokenExpiresAt != null)
                            command.Parameters.AddWithValue(@"RefreshTokenExpiresAt", UsersByPersonIDDto.RefreshTokenExpiresAt);
                        else
                            command.Parameters.AddWithValue(@"RefreshTokenExpiresAt", System.DBNull.Value);

                        if (UsersByPersonIDDto.RefreshTokenRevokedAt != DateTime.MinValue && UsersByPersonIDDto.RefreshTokenRevokedAt != null)
                            command.Parameters.AddWithValue(@"RefreshTokenRevokedAt", UsersByPersonIDDto.RefreshTokenRevokedAt);
                        else
                            command.Parameters.AddWithValue(@"RefreshTokenRevokedAt", System.DBNull.Value);


                        rowsAffected =  command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                rowsAffected = -1;
            }
            return (rowsAffected > 0);
        }
    
        public static UsersByPersonIDDto GetUsersInfoByID(int UserID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from Users  where UserID=@UserID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"UserID", UserID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                string RefreshTokenHash = "";
                                DateTime RefreshTokenExpiresAt = DateTime.Now;
                                DateTime RefreshTokenRevokedAt = DateTime.Now;

                                if (reader["RefreshTokenHash"] != DBNull.Value)
                                    RefreshTokenHash = reader.GetString(reader.GetOrdinal("RefreshTokenHash"));
                                else
                                    RefreshTokenHash = "NULL";

                                if (reader["RefreshTokenExpiresAt"] != DBNull.Value)
                                    RefreshTokenExpiresAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenExpiresAt"));
                                else
                                    RefreshTokenExpiresAt = DateTime.MinValue;

                                if (reader["RefreshTokenRevokedAt"] != DBNull.Value)
                                    RefreshTokenRevokedAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenRevokedAt"));
                                else
                                    RefreshTokenRevokedAt = DateTime.MinValue;

                                UsersByPersonIDDto FullUserDto = new UsersByPersonIDDto(

reader.GetInt32(reader.GetOrdinal("UserID")),
reader.GetString(reader.GetOrdinal("UserName")),
reader.GetString(reader.GetOrdinal("PasswordHash")),
reader.GetInt32(reader.GetOrdinal("Permissions")),
reader.GetInt32(reader.GetOrdinal("PersonID")),
reader.GetString(reader.GetOrdinal("Role")),
RefreshTokenHash, RefreshTokenExpiresAt
, RefreshTokenRevokedAt);

                                return FullUserDto;

                            }
                            else
                            {
                                return null;
                            }


                        }
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                return null;
            }

        }

        public static bool  DeleteUsers(int UserID)
        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();

                string query = @"Delete Users  where UserID=@UserID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"UserID", UserID);

                    try
                    {
                        rowsAffected =  command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        clsErrorEventLog.LogError(ex.Message);
                        rowsAffected = -1;
                    }

                }

                return (rowsAffected > 0);

            }
        }

        public static bool IsUserExisteByUserName(string UserName)
        {
            bool IsFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();


                    string query = @" Select Found = 1 From Users Where UserName = @UserName";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", UserName);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                IsFound = true;
                            }
                        }



                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);

                IsFound = false;

            }

            return IsFound;

        }

        public static UsersByPersonIDDto GetUserInfoByUsernameAndPassword(string UserName, string PasswordHash)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users  WHERE Username = @Username and PasswordHash=@PasswordHash;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", UserName);
            command.Parameters.AddWithValue("@PasswordHash", PasswordHash);


            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string RefreshTokenHash = "";
                        DateTime RefreshTokenExpiresAt = DateTime.Now;
                        DateTime RefreshTokenRevokedAt = DateTime.Now;

                        if (reader["RefreshTokenHash"] != DBNull.Value)
                            RefreshTokenHash = reader.GetString(reader.GetOrdinal("RefreshTokenHash"));
                        else
                            RefreshTokenHash = "NULL";

                        if (reader["RefreshTokenExpiresAt"] != DBNull.Value)
                            RefreshTokenExpiresAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenExpiresAt"));
                        else
                            RefreshTokenExpiresAt = DateTime.MinValue;

                        if (reader["RefreshTokenRevokedAt"] != DBNull.Value)
                            RefreshTokenRevokedAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenRevokedAt"));
                        else
                            RefreshTokenRevokedAt = DateTime.MinValue;

                        UsersByPersonIDDto FullUserDto = new UsersByPersonIDDto(

reader.GetInt32(reader.GetOrdinal("UserID")),
reader.GetString(reader.GetOrdinal("UserName")),
reader.GetString(reader.GetOrdinal("PasswordHash")),
reader.GetInt32(reader.GetOrdinal("Permissions")),
reader.GetInt32(reader.GetOrdinal("PersonID")),
reader.GetString(reader.GetOrdinal("Role")),
RefreshTokenHash, RefreshTokenExpiresAt
, RefreshTokenRevokedAt);
                        return FullUserDto;
                    }
                    else
                    {
                        return null;
                    }

                }

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                clsErrorEventLog.LogError(ex.Message);
                return null;
            }
            finally
            {
                connection.Close();
            }

          
        }

        public static UsersByPersonIDDto GetUsersInfoEmail(string Email)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"

                  SELECT Users.UserID, Users.UserName, Users.PasswordHash, Users.Permissions, Users.Role, Users.PersonID
                  ,Users.RefreshTokenHash        ,Users.RefreshTokenExpiresAt      ,Users.RefreshTokenRevokedAt
FROM     Users INNER JOIN
                  People ON Users.PersonID = People.PersonID
WHERE  (People.Email =@Email) ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"Email", Email);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                string RefreshTokenHash = " ";
                                DateTime RefreshTokenExpiresAt = DateTime.Now;
                                DateTime RefreshTokenRevokedAt = DateTime.Now;

                                if (reader["RefreshTokenHash"] != DBNull.Value)
                                    RefreshTokenHash = reader.GetString(reader.GetOrdinal("RefreshTokenHash"));
                                else
                                    RefreshTokenHash = "NULL";

                                if (reader["RefreshTokenExpiresAt"] != DBNull.Value)
                                    RefreshTokenExpiresAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenExpiresAt"));
                                else
                                    RefreshTokenExpiresAt = DateTime.MinValue;

                                if (reader["RefreshTokenRevokedAt"] != DBNull.Value)
                                    RefreshTokenRevokedAt = reader.GetDateTime(reader.GetOrdinal("RefreshTokenRevokedAt"));
                                else
                                    RefreshTokenRevokedAt = DateTime.MinValue;

                                UsersByPersonIDDto FullUserDto = new UsersByPersonIDDto(

reader.GetInt32(reader.GetOrdinal("UserID")),
reader.GetString(reader.GetOrdinal("UserName")),
reader.GetString(reader.GetOrdinal("PasswordHash")),
reader.GetInt32(reader.GetOrdinal("Permissions")),
reader.GetInt32(reader.GetOrdinal("PersonID")),
reader.GetString(reader.GetOrdinal("Role")),
RefreshTokenHash, RefreshTokenExpiresAt
, RefreshTokenRevokedAt);
                                return FullUserDto;
                            }
                            else
                            {
                                return null;
                            }


                        }
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                return null;
            }

        }

    }
}
