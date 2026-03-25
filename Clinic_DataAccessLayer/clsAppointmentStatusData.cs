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
    public class AppointmentStatusDTO
    {
        public AppointmentStatusDTO(int StatusID, string  StatusName)
        {
            this.StatusID = StatusID;
            this.StatusName = StatusName;
        }

        public int StatusID { get; set; }
        public string StatusName { get; set; }
    }


    public  class clsAppointmentStatusData
    {

        public static List<AppointmentStatusDTO> GetAllAppointmentStatus()
        {

            var AppointmentStatusList = new List<AppointmentStatusDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = "select * from AppointmentStatus ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                AppointmentStatusDTO appointmentStatDTO = new AppointmentStatusDTO(

  reader.GetInt32(reader.GetOrdinal("StatusID")),
  reader.GetString(reader.GetOrdinal("StatusName"))

                               );

                                AppointmentStatusList.Add(appointmentStatDTO);


                            }
                        }
                    }

                }

            }

            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                AppointmentStatusList = null;
            }
            return AppointmentStatusList;

        }

        public static int AddNewAppointmentStatus(AppointmentStatusDTO ASATO)
        {
            int ID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();
                    string query = @"INSERT INTO [dbo].[AppointmentStatus]
([StatusName])
  VALUES 
(@StatusName);  
SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"StatusName", ASATO.StatusName);

                        object result =  command.ExecuteScalar();


                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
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
        public static bool UpdateAppointmentStatus(AppointmentStatusDTO ASATO)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();



                    string query = @"UPDATE [dbo].[AppointmentStatus]  set                   
 [StatusName] =@StatusName
 Where StatusID=@StatusID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"StatusID", ASATO.StatusID);
                        command.Parameters.AddWithValue(@"StatusName", ASATO.StatusName);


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


        public static AppointmentStatusDTO GetAppointmentStatusInfoByID(int StatusID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from AppointmentStatus  where StatusID=@StatusID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"StatusID", StatusID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                AppointmentStatusDTO appointmentStatusDTO = new AppointmentStatusDTO(

                                    reader.GetInt32(reader.GetOrdinal("StatusID")),
                                    reader.GetString(reader.GetOrdinal("StatusName"))
                                );

                                return appointmentStatusDTO;

                            }
                            else
                            {
                                // The record was not found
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


        public static bool DeleteAppointmentStatus(int StatusID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();
                string query = @"Delete AppointmentStatus  where StatusID=@StatusID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"StatusID", StatusID);
                    try
                    {
                        rowsAffected =  (int)command.ExecuteNonQuery();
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




    }
}
