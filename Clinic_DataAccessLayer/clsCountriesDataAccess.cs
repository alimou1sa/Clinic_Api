using Library_Manegment_System;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_DataAccessLayer
{
    public class CountriesDTO
    {
        public CountriesDTO(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }

        public int CountryID { get; set; }
        public string CountryName { get; set; }
    }


    public class clsCountriesDataAccess
    {

        public static CountriesDTO GetCountriesInfoByID(int CountryID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @" Select * From Countries Where CountryID = @CountryID";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CountryID", CountryID);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                CountriesDTO CountryDTO = new CountriesDTO(

                              reader.GetInt32(reader.GetOrdinal("CountryID")),
                             reader.GetString(reader.GetOrdinal("CountryName"))

                                  );

                                return CountryDTO;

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

        public static int AddNewCountries(CountriesDTO CountriesDTO)
        {
            int InsertedID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();


                    string query = @"INSERT INTO Countries(CountryName)
                                   
                                       VALUES (@CountryName) 
                
                                SELECT SCOPE_IDENTITY();";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CountryName", CountriesDTO.CountryName);


                        object Result = command.ExecuteScalar();

                        int ID = 0;

                        if (Result != null && int.TryParse(Result.ToString(), out ID))
                        {
                            InsertedID = ID;

                        }

                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return InsertedID;

        }


        public static bool UpdateCountries(CountriesDTO CountriesDTO)
        {
            int RowsAffected = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = @"Update Countries SET CountryName = @CountryName
                                    WHERE CountryID= @CountryID";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@CountryID", CountriesDTO.CountryID);
                        command.Parameters.AddWithValue("@CountryName", CountriesDTO.CountryName);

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


        public static List<CountriesDTO> GetListCountries()
        {
      
            var CList = new List<CountriesDTO>();

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = @" Select * From Countries";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader =  command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                CountriesDTO CountriesDTOe = new CountriesDTO(

reader.GetInt32(reader.GetOrdinal("CountryID")),
reader.GetString(reader.GetOrdinal("CountryName"))

                   );

                                CList.Add(CountriesDTOe);
                            }
                        }

                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }
            return CList;

        }

        public static bool DeleteCountries(int CountryID)
        {
            int RowsAffected = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();


                    string query = @" Delete From Countries Where CountryID = @CountryID";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CountryID", CountryID);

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


        public static CountriesDTO GetCountryInfoByName(string CountryName)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {

                    if (reader.Read())
                    {

                        CountriesDTO CountryDTO = new CountriesDTO(

                          reader.GetInt32(reader.GetOrdinal("CountryID")),
                          reader.GetString(reader.GetOrdinal("CountryName"))
                         );
                        return CountryDTO;

                    }
                    else
                    {
                        return null;
                    }

                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);

                return null;
            }
            finally
            {
                connection.Close();
            }

        }



    }
}
