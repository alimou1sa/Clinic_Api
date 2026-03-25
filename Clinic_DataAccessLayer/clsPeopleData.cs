using Library_Manegment_System;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_DataAccessLayer
{
    public class PeopleDTO
    {
        public PeopleDTO(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email,
            int   NationalityCountryID, string ImagePath)
        {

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
        public string ImagePath { set; get; }
    }


    public class clsPeopleData
    {
        public static int AddNewPeople(PeopleDTO peopleDTO)
        {
            int InsertedID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    using (SqlCommand command = new SqlCommand("SP_AddNewPerson", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@NationalNo", peopleDTO.NationalNo);
                        command.Parameters.AddWithValue("@FirstName", peopleDTO.FirstName);
                        command.Parameters.AddWithValue("@SecondName", peopleDTO.SecondName);

                        if (string.IsNullOrEmpty(peopleDTO.ThirdName))
                        {
                            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@ThirdName", peopleDTO.ThirdName);

                        }

                        command.Parameters.AddWithValue("@LastName", peopleDTO.LastName);
                        command.Parameters.AddWithValue("@DateOfBirth", peopleDTO.DateOfBirth);
                        command.Parameters.AddWithValue("@Gendor", peopleDTO.Gendor);
                        command.Parameters.AddWithValue("@Address", peopleDTO.Address);
                        command.Parameters.AddWithValue("@Phone",  peopleDTO.Phone);

                        if (string.IsNullOrEmpty(peopleDTO.Email))
                        {
                            command.Parameters.AddWithValue("@Email", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Email", peopleDTO.Email);

                        }

                        command.Parameters.AddWithValue("@NationalityCountryID", peopleDTO.NationalityCountryID);

                        if (string.IsNullOrEmpty(peopleDTO.ImagePath))
                        {
                            command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@ImagePath", peopleDTO.ImagePath);

                        }


                        SqlParameter outputIdParam = new SqlParameter("@NewPersonID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.Add(outputIdParam);
                         command.ExecuteNonQuery();
                        InsertedID = (int)command.Parameters["@NewPersonID"].Value;

                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return InsertedID;

        }

        public static bool UpdatePeople(PeopleDTO peopleDTO)
        {
            int RowsAffected = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();


                    string query = @"Update People SET NationalNo = @NationalNo,FirstName = @FirstName,SecondName = @SecondName,ThirdName = @ThirdName,LastName = @LastName,DateOfBirth = @DateOfBirth,Gendor = @Gendor,Address = @Address,Phone = @Phone,Email = @Email,NationalityCountryID = @NationalityCountryID,ImagePath = @ImagePath

                                    WHERE PersonID= @PersonID";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@PersonID", peopleDTO.PersonID);
                        command.Parameters.AddWithValue("@NationalNo", peopleDTO.NationalNo);
                        command.Parameters.AddWithValue("@FirstName", peopleDTO.FirstName);
                        command.Parameters.AddWithValue("@SecondName", peopleDTO.SecondName);

                        if (string.IsNullOrEmpty(peopleDTO.ThirdName))
                        {
                            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@ThirdName", peopleDTO.ThirdName);

                        }
                        command.Parameters.AddWithValue("@LastName", peopleDTO.LastName);
                        command.Parameters.AddWithValue("@DateOfBirth", peopleDTO.DateOfBirth);
                        command.Parameters.AddWithValue("@Gendor", peopleDTO.Gendor);
                        command.Parameters.AddWithValue("@Address", peopleDTO.Address);
                        command.Parameters.AddWithValue("@Phone", peopleDTO.Phone);

                        if (string.IsNullOrEmpty(peopleDTO.Email))
                        {
                            command.Parameters.AddWithValue("@Email", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Email", peopleDTO.Email);
                        }
                        command.Parameters.AddWithValue("@NationalityCountryID", peopleDTO.NationalityCountryID);

                        if (string.IsNullOrEmpty(peopleDTO.ImagePath))
                        {
                            command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@ImagePath", peopleDTO.ImagePath);
                        }

                        RowsAffected = command.ExecuteNonQuery();

                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return (RowsAffected != -1);

        }

        public static bool DeletePeople(int PersonID)
        {
            int RowsAffected = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = @" Delete From People Where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);
                        RowsAffected =  command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return (RowsAffected != -1);

        }

        public static bool IsPeopleExisteByID(int PersonID)
        {
            bool IsFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = @" Select Found = 1 From People Where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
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

        public static bool IsPeopleExisteByNationalNo(string NationalNo)
        {
            bool IsFound = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();


                    string query = @" Select Found = 1 From People Where NationalNo = @NationalNo";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNo", NationalNo);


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


        public static PeopleDTO GetPeopleInfoByNationalNo(string NationalNo)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @" Select * From People Where NationalNo = @NationalNo";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNo", NationalNo);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {

                                string SecondNamee = " ";
                                string ImagePathe = "";
                                if (reader["SecondName"] != DBNull.Value)
                                    SecondNamee = reader.GetString(reader.GetOrdinal("SecondName"));
                                else
                                    SecondNamee = " ";
                                if (reader["ImagePath"] != DBNull.Value)
                                    ImagePathe = reader.GetString(reader.GetOrdinal("ImagePath"));
                                else
                                    ImagePathe = " ";

                                PeopleDTO _PeopleDTO = new PeopleDTO(

                                  reader.GetInt32(reader.GetOrdinal("PersonID")),
                                  reader.GetString(reader.GetOrdinal("NationalNo")),
                                  reader.GetString(reader.GetOrdinal("FirstName")),
                                  SecondNamee,
                                  reader.GetString(reader.GetOrdinal("ThirdName")),
                                  reader.GetString(reader.GetOrdinal("LastName")),
                                  reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                  reader.GetByte(reader.GetOrdinal("Gendor")),
                                  reader.GetString(reader.GetOrdinal("Address")),
                                  reader.GetString(reader.GetOrdinal("Phone")),
                                  reader.GetString(reader.GetOrdinal("Email")),
                                  reader.GetInt32(reader.GetOrdinal("NationalityCountryID")),
                                ImagePathe
                                   );
                                return _PeopleDTO;
                            }
                        }



                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);

                return null;            }

            return null;
        }

        public static PeopleDTO GetPeopleInfoByID(int PersonID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @" Select * From People Where PersonID = @PersonID";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                string SecondNamee = " ";
                                string ImagePathe = "";
                                if (reader["SecondName"] != DBNull.Value )
                                    SecondNamee = reader.GetString(reader.GetOrdinal("SecondName"));
                                else
                                    SecondNamee = " ";
                                if (reader["ImagePath"] != DBNull.Value)
                                    ImagePathe = reader.GetString(reader.GetOrdinal("ImagePath"));
                                else
                                    ImagePathe = " ";

                                PeopleDTO _PeopleDTO = new PeopleDTO(

                                  reader.GetInt32(reader.GetOrdinal("PersonID")),
                                  reader.GetString(reader.GetOrdinal("NationalNo")),
                                  reader.GetString(reader.GetOrdinal("FirstName")),
                                  SecondNamee,
                                  reader.GetString(reader.GetOrdinal("ThirdName")),
                                  reader.GetString(reader.GetOrdinal("LastName")),
                                  reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                  reader.GetByte(reader.GetOrdinal("Gendor")),
                                  reader.GetString(reader.GetOrdinal("Address")),
                                  reader.GetString(reader.GetOrdinal("Phone")),
                                  reader.GetString(reader.GetOrdinal("Email")),
                                  reader.GetInt32(reader.GetOrdinal("NationalityCountryID")),
                                ImagePathe
                                   );

                                return _PeopleDTO;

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

            return null; ;

        }




    }
}
