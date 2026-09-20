using Library_Manegment_System;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_DataAccessLayer
{
    public class  PatientViewAllDto
    {
        public PatientViewAllDto(int PatientID, string  Name,DateTime DateOfBirth, string  Gendor, string Phone, string Email, string Addrees)
        {
            this.PatientID = PatientID;
            this.Name = Name;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Phone = Phone;
            this.Email = Email;
            this.Addrees = Addrees;
        }
        public int PatientID { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string  Gendor { get; set; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string Addrees { set; get; }
    }

    public class PatientDto
    {
        public PatientDto(int PatientID,int PersonID)
        {
            this.PatientID = PatientID;
            this.PersonID = PersonID;
        }

        public int PatientID { set; get; }
        public int PersonID { get; set; }

    }

    public class FullPatientDto : PeopleDTO
    {
        public FullPatientDto(int PatientID, int PersonID, string NationalNo,
            string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath) : base(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth
                , Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
        {
            this.PatientID = PatientID;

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
        }


        public int PatientID { set; get; }

    }

    public class clsPatientsData
    {

        public static List<PatientViewAllDto> GetAllPatients()
        {

            List<PatientViewAllDto> PList = new List<PatientViewAllDto>();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = "select * from PatientInfo ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                PatientViewAllDto PatientViewAllDto = new PatientViewAllDto(

reader.GetInt32(reader.GetOrdinal("PatientID")),
reader.GetString(reader.GetOrdinal("Name")),
reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
reader.GetString(reader.GetOrdinal("GenderCaption")),
reader.GetString(reader.GetOrdinal("Phone")),
reader.GetString(reader.GetOrdinal("Email")),
reader.GetString(reader.GetOrdinal("Address"))

);

                                PList.Add(PatientViewAllDto);
                            }

                        }
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                PList = null;
            }
            return PList;
        }

        public static int AddNewPatient(PatientDto patientDto)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                     connection.Open();
                    string query = @"INSERT INTO [dbo].[Patient] 
(              
 [PersonID])
  VALUES 
(
@PersonID 
)
SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"PersonID", patientDto.PersonID);
                        object result =  command.ExecuteScalar();

                        int insertedID = 0;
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

        public static bool UpdatePatient(PatientDto patientDto)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();

                    string query = @"UPDATE [dbo].[Patient]  set                   
 [PersonID] =@PersonID
 Where PatientID=@PatientID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PatientID", patientDto.PatientID);

                        if (patientDto.PersonID != -1 && patientDto.PersonID != null)
                            command.Parameters.AddWithValue(@"PersonID", patientDto.PersonID);
                        else
                            command.Parameters.AddWithValue(@"PersonID", System.DBNull.Value);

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


        public static PatientDto GetPatientInfoByID(int PatientID)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from Patient  where PatientID=@PatientID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PatientID", PatientID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int PersonID =-1;
                                if (reader["PersonID"] != DBNull.Value)
                                    PersonID = reader.GetInt32(reader.GetOrdinal("PersonID"));
                                else
                                    PersonID =-1;

                                PatientDto patientDto = new PatientDto
                                (
                                    
                                    reader.GetInt32(reader.GetOrdinal("PatientID")),
                                    PersonID
                                    
                                    );

                                return patientDto;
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

        public static bool DeletePatient(int PatientID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();


                string query = @"Delete Patient  where PatientID=@PatientID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PatientID", PatientID);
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


        public static PatientDto GetPatientInfoByPersonID(int PersonID)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from Patient  where PersonID=@PersonID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PersonID", PersonID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                PatientDto patientDto = new PatientDto
                                (

                                    reader.GetInt32(reader.GetOrdinal("PatientID")),
                                    reader.GetInt32(reader.GetOrdinal("PersonID"))

                                    );

                                return patientDto;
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
