using Library_Manegment_System;
using Microsoft.Data.SqlClient;
    using System;
using System.Data;
namespace Clinic_DataAccessLayer
{
    public class AppointmentDTO
    {
        public AppointmentDTO(int AppointmentID, int PatientID, int StatusID, int MedicalRecordID,
            int PaymentID, int DoctorID, DateTime AppointmentDateAndTime)
        {
            this.AppointmentID = AppointmentID;
            this.PatientID = PatientID;
            this.StatusID = StatusID;
            this.MedicalRecordID = MedicalRecordID;
            this.PaymentID = PaymentID;
            this.DoctorID = DoctorID;
            this.AppointmentDateAndTime = AppointmentDateAndTime;
        }

        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int StatusID { get; set; }
        public int MedicalRecordID { get; set; }
        public int PaymentID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDateAndTime { get; set; }
    }

    public class clsAppointmentData
    {

        public static List<AppointmentDTO> GetAllAppointment()
        {
          
            var AppointmentList = new List<AppointmentDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                { 
                    string query = "select * from Appointment ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {  
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                int MedicalRecordID;
                                int PaymentID;

                                if (reader["MedicalRecordID"] != DBNull.Value)
                                {
                                    MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID"));
                                }
                                else
                                {
                                    MedicalRecordID = 0;
                                }
                                if (reader["PaymentID"] != DBNull.Value)
                                {
                                    PaymentID = reader.GetInt32(reader.GetOrdinal("PaymentID"));
                                }
                                else
                                {
                                    PaymentID =0;
                                }

                                AppointmentDTO appointmentDTO = new AppointmentDTO(

  reader.GetInt32(reader.GetOrdinal("AppointmentID")),
  reader.GetInt32(reader.GetOrdinal("PatientID")),
  reader.GetInt32(reader.GetOrdinal("StatusID")),
MedicalRecordID,
   PaymentID,
 
                                 reader.GetInt32(reader.GetOrdinal("DoctorID")),
                                 reader.GetDateTime(reader.GetOrdinal("AppointmentDateAndTime"))

                               );

                                AppointmentList.Add(appointmentDTO);
                            }

                        }
                    }

                }

            }

            catch (SqlException ex)
            {

               clsErrorEventLog.LogError(ex.Message);
        
            }
            return AppointmentList;

        }

        public static int AddNewAppointment(AppointmentDTO appointmentDTO)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();
                    string query = @"INSERT INTO [dbo].[Appointment]  (              
 [PatientID],              
 [StatusID],              
 [MedicalRecordID],              
 [PaymentID],              
 [DoctorID],              
 [AppointmentDateAndTime])
  VALUES 
(@PatientID 
,@StatusID 
,@MedicalRecordID 
,@PaymentID 
,@DoctorID
,@AppointmentDateAndTime 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {


                        command.Parameters.AddWithValue(@"PatientID", appointmentDTO.PatientID);
                        command.Parameters.AddWithValue(@"StatusID", appointmentDTO.StatusID);
                        ;
                        if (appointmentDTO.MedicalRecordID != -1)
                            command.Parameters.AddWithValue(@"MedicalRecordID", appointmentDTO.MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value); ;
                        if (appointmentDTO.PaymentID != -1)
                            command.Parameters.AddWithValue(@"PaymentID", appointmentDTO.PaymentID);
                        else
                            command.Parameters.AddWithValue(@"PaymentID", System.DBNull.Value);
                        command.Parameters.AddWithValue(@"DoctorID", appointmentDTO.DoctorID);

                        command.Parameters.AddWithValue(@"AppointmentDateAndTime", appointmentDTO.AppointmentDateAndTime);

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

        public static  bool DeleteAppointment(int AppointmentID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();


                string query = @"Delete Appointment  where AppointmentID=@AppointmentID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"AppointmentID", AppointmentID);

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

        public static AppointmentDTO GetAppointmentInfoByID(int AppointmentID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();


                    string query = @"select * from Appointment  where AppointmentID=@AppointmentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"AppointmentID", AppointmentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                int MedicalRecordID=0;
                                int PaymentID=0;

                                if (reader["MedicalRecordID"] != DBNull.Value)
                                {
                                    MedicalRecordID = reader.GetInt32(reader.GetOrdinal("MedicalRecordID"));
                                }
                                else
                                {
                                    MedicalRecordID = 0;
                                }
                                if (reader["PaymentID"] != DBNull.Value)
                                {
                                    PaymentID = reader.GetInt32(reader.GetOrdinal("PaymentID"));
                                }
                                else
                                {
                                    PaymentID = 0;
                                }

                                AppointmentDTO appointmentDTO = new AppointmentDTO(

  reader.GetInt32(reader.GetOrdinal("AppointmentID")),
  reader.GetInt32(reader.GetOrdinal("PatientID")),
  reader.GetInt32(reader.GetOrdinal("StatusID")),
MedicalRecordID,
   PaymentID,

                                 reader.GetInt32(reader.GetOrdinal("DoctorID")),
                                 reader.GetDateTime(reader.GetOrdinal("AppointmentDateAndTime")));


                                return appointmentDTO;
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
                return  null;
            }

        }

        public static bool UpdateAppointment(AppointmentDTO  appointmentDTO )
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {    
                     connection.Open();

                    using (SqlCommand command = new SqlCommand("SP_UpdateAppointment", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue(@"AppointmentID", appointmentDTO. AppointmentID);
                        command.Parameters.AddWithValue(@"PatientID", appointmentDTO.PatientID);
                        command.Parameters.AddWithValue(@"StatusID", appointmentDTO.StatusID);

                        if (appointmentDTO.MedicalRecordID > 0)
                            command.Parameters.AddWithValue(@"MedicalRecordID", appointmentDTO.MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value);
                        if (appointmentDTO.PaymentID > 0 )
                            command.Parameters.AddWithValue(@"PaymentID", appointmentDTO.PaymentID);
                        else
                            command.Parameters.AddWithValue(@"PaymentID", System.DBNull.Value);

                        command.Parameters.AddWithValue(@"DoctorID", appointmentDTO.DoctorID);
                        command.Parameters.AddWithValue(@"AppointmentDateAndTime", appointmentDTO.AppointmentDateAndTime);


                        rowsAffected = command.ExecuteNonQuery();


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

        public static bool IsActiveAppointmentExisteByPatientIDAndDoctorID(int PatientID, int DoctorID)
        {
            bool IsFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = @" select Found=1 from Appointment where PatientID=@PatientID and DoctorID=@DoctorID
                                     and StatusID=1 and AppointmentDateAndTime >= GETDATE();";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", PatientID);
                        command.Parameters.AddWithValue("@DoctorID", DoctorID);

                        using (SqlDataReader reader =  command.ExecuteReader())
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




    }
}
