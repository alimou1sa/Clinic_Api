using Library_Manegment_System;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_DataAccessLayer
{
    public class clsDoctorData
    {

        public class FullDoctorDTO:PeopleDTO
        {
            public FullDoctorDTO(int DoctorID, string Specialization, int PersonID,string NationalNo, string FirstName, string SecondName,
                string ThirdName,string LastName, DateTime DateOfBirth,byte Gendor, string Address, string Phone, string Email,
                int NationalityCountryID, string ImagePath):base(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth
                , Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
            {

               this.DoctorID = DoctorID;
               this.Specialization = Specialization;
               this.PersonID = PersonID;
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

            public int DoctorID { get; set; }
            public string Specialization { get; set; }
        }

        public class DoctorViewAllDto
        {
            public DoctorViewAllDto(int DoctorID, string Specialization, int PersonID, string NationalNo, string GenderCaption
               , string Name, string Email, string Phone)
            {
                this.DoctorID = DoctorID;
                this.Specialization = Specialization;
                this.PersonID = PersonID;
                this.NationalNo = NationalNo;
                this.GenderCaption = GenderCaption;
                this.Name = Name;
                this.Email = Email;
                this.Phone = Phone;

            }
            public int DoctorID { get; set; }
            public string Specialization { get; set; }
            public int PersonID { get; set; }
            public string NationalNo { get; set; }
            public string GenderCaption { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }

        }

        public class DoctorDTO 
        {
            public DoctorDTO(int DoctorID, string Specialization, int PersonID) 
            {

                this.DoctorID = DoctorID;
                this.Specialization = Specialization;
                this.PersonID = PersonID;
            }

            public int DoctorID { get; set; }
            public string Specialization { get; set; }
            public int PersonID { get; set; }
        }


        public static  List<DoctorViewAllDto> GetAllDoctor()
        {
            var DList = new List<DoctorViewAllDto> ();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = @"select * from DoctorInfo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader =  command.ExecuteReader())
                        {

                            while (reader.Read())
                            {

                                DoctorViewAllDto DoctorDTOe = new DoctorViewAllDto(

reader.GetInt32(reader.GetOrdinal("DoctorID")),
reader.GetString(reader.GetOrdinal("Specialization")),
reader.GetInt32(reader.GetOrdinal("PersonID")),
reader.GetString(reader.GetOrdinal("NationalNo")),
reader.GetString(reader.GetOrdinal("GenderCaption")),
reader.GetString(reader.GetOrdinal("Name")),
reader.GetString(reader.GetOrdinal("Email")),
reader.GetString(reader.GetOrdinal("Phone"))
);

                                DList.Add(DoctorDTOe);

                            }
                        }



                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return DList;
        }

        public static int AddNewDoctor(DoctorDTO DoctorDTO)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                     connection.Open();
                    string query = @"INSERT INTO [dbo].[Doctor]
([Specialization],              
 [PersonID])
  VALUES 
(@Specialization
,@PersonID )
SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"Specialization", DoctorDTO.Specialization);
                        command.Parameters.AddWithValue(@"PersonID", DoctorDTO.PersonID);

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

        public static bool UpdateDoctor(DoctorDTO doctorDTO)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();



                    string query = @"UPDATE [dbo].[Doctor]  set                   
 [Specialization] =@Specialization,                  
 [PersonID] =@PersonID
 Where DoctorID=@DoctorID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"DoctorID", doctorDTO.DoctorID);
                        command.Parameters.AddWithValue(@"Specialization", doctorDTO. Specialization);
                        command.Parameters.AddWithValue(@"PersonID", doctorDTO.PersonID);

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

        public static DoctorDTO GetDoctorInfoByID(int DoctorID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from Doctor  where DoctorID=@DoctorID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"DoctorID", DoctorID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                DoctorDTO doctorDTO = new DoctorDTO(
reader.GetInt32(reader.GetOrdinal("DoctorID")),
reader.GetString(reader.GetOrdinal("Specialization")),
reader.GetInt32(reader.GetOrdinal("PersonID"))
        );

                                return doctorDTO;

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

        public static bool DeleteDoctor(int DoctorID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();


                string query = @"Delete from Doctor  where DoctorID=@DoctorID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"DoctorID", DoctorID);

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

        public static DoctorDTO GetDoctorInfoByPersonID(int PersonID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from Doctor  where PersonID=@PersonID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PersonID", PersonID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                DoctorDTO doctorDTO = new DoctorDTO(
reader.GetInt32(reader.GetOrdinal("DoctorID")),
reader.GetString(reader.GetOrdinal("Specialization")),
reader.GetInt32(reader.GetOrdinal("PersonID"))
        );

                                return doctorDTO;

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
