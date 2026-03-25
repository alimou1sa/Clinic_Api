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
    public class PrescriptionsDTO
    {
        public PrescriptionsDTO(int PrescriptionID, int MedicalRecordID, string MedicationName, string Dosage, string Frequency, DateTime StartDate
            , DateTime EndDate, string SpecialInstructions)
        {
            this.PrescriptionID = PrescriptionID;
            this.MedicalRecordID = MedicalRecordID;
            this.MedicationName = MedicationName;
            this.Dosage = Dosage;
            this.Frequency = Frequency;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.SpecialInstructions = SpecialInstructions;

        }


        public int PrescriptionID { set; get; }

        public int MedicalRecordID { set; get; }

        public string MedicationName { set; get; }

        public string Dosage { set; get; }

        public string Frequency { set; get; }

        public DateTime StartDate { set; get; }

        public DateTime EndDate { set; get; }

        public string SpecialInstructions { set; get; }

    }
    public  class clsPrescriptionsData
    {
        public static List<PrescriptionsDTO> GetAllPrescriptions()
        {

            List<PrescriptionsDTO> Plist = new List<PrescriptionsDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = "select * from Prescriptions ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {

                                string Dosage = " ";
                                string Frequency = "";
                                string SpecialInstructions = "";
                                if (reader["Dosage"] != DBNull.Value)
                                    Dosage = reader.GetString(reader.GetOrdinal("Dosage"));
                                else
                                    Dosage = " ";

                                if (reader["Frequency"] != DBNull.Value)
                                    Frequency = reader.GetString(reader.GetOrdinal("Frequency"));
                                else
                                    Frequency = " ";

                                if (reader["SpecialInstructions"] != DBNull.Value)
                                    SpecialInstructions = reader.GetString(reader.GetOrdinal("SpecialInstructions"));
                                else
                                    SpecialInstructions = " ";



                                PrescriptionsDTO PrescriptionsDTO = new PrescriptionsDTO(
    reader.GetInt32(reader.GetOrdinal("PrescriptionID"))
    , reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
       reader.GetString(reader.GetOrdinal("MedicationName")),
                                Dosage, Frequency,
                                       reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                       reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                SpecialInstructions

                             );

                                Plist.Add(PrescriptionsDTO);
                            }


                        }
             
                        
                    }

                }

            }

            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                Plist = null;
            }
            return Plist;

        }


        public static int AddNewPrescriptions(PrescriptionsDTO prescriptionsDTO)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                     connection.Open();
                    string query = @"INSERT INTO [dbo].[Prescriptions]  (              
 [MedicalRecordID],              
 [MedicationName],              
 [Dosage],              
 [Frequency],              
 [StartDate],              
 [EndDate],              
 [SpecialInstructions])
  VALUES 
(@MedicalRecordID 
,@MedicationName
,@Dosage 
,@Frequency 
,@StartDate 
,@EndDate ,@SpecialInstructions )  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"MedicalRecordID", prescriptionsDTO.MedicalRecordID);

                        if (prescriptionsDTO.MedicationName != "" && prescriptionsDTO.MedicationName != null)
                            command.Parameters.AddWithValue(@"MedicationName", prescriptionsDTO.MedicationName);
                        else
                            command.Parameters.AddWithValue(@"MedicationName", System.DBNull.Value); ;
                        if (prescriptionsDTO.Dosage != "" && prescriptionsDTO.Dosage != null)
                            command.Parameters.AddWithValue(@"Dosage", prescriptionsDTO.Dosage);
                        else
                            command.Parameters.AddWithValue(@"Dosage", System.DBNull.Value); ;
                        if (prescriptionsDTO.Frequency != "" && prescriptionsDTO.Frequency != null)
                            command.Parameters.AddWithValue(@"Frequency", prescriptionsDTO.Frequency);
                        else
                            command.Parameters.AddWithValue(@"Frequency", System.DBNull.Value); ;
                        if (prescriptionsDTO.StartDate != DateTime.MinValue && prescriptionsDTO.StartDate != null)
                            command.Parameters.AddWithValue(@"StartDate", prescriptionsDTO.StartDate);
                        else
                            command.Parameters.AddWithValue(@"StartDate", System.DBNull.Value); ;
                        if (prescriptionsDTO.EndDate != DateTime.MinValue && prescriptionsDTO.EndDate != null)
                            command.Parameters.AddWithValue(@"EndDate", prescriptionsDTO.EndDate);
                        else
                            command.Parameters.AddWithValue(@"EndDate", System.DBNull.Value); ;
                        if (prescriptionsDTO.SpecialInstructions != "" && prescriptionsDTO.SpecialInstructions != null)
                            command.Parameters.AddWithValue(@"SpecialInstructions", prescriptionsDTO.SpecialInstructions);
                        else
                            command.Parameters.AddWithValue(@"SpecialInstructions", System.DBNull.Value);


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


        public static bool UpdatePrescriptions(PrescriptionsDTO prescriptionsDTO)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();



                    string query = @"UPDATE [dbo].[Prescriptions]  set                   
 [MedicalRecordID] =@MedicalRecordID,                  
 [MedicationName] =@MedicationName,                  
 [Dosage] =@Dosage,                  
 [Frequency] =@Frequency,                  
 [StartDate] =@StartDate,                  
 [EndDate] =@EndDate,                  
 [SpecialInstructions] =@SpecialInstructions
 Where PrescriptionID=@PrescriptionID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PrescriptionID",  prescriptionsDTO.PrescriptionID);

                        if (prescriptionsDTO.MedicalRecordID != -1 && prescriptionsDTO.MedicalRecordID != null)
                            command.Parameters.AddWithValue(@"MedicalRecordID", prescriptionsDTO.MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value);
                        if (prescriptionsDTO.MedicationName != "" && prescriptionsDTO.MedicationName != null)
                            command.Parameters.AddWithValue(@"MedicationName", prescriptionsDTO.MedicationName);
                        else
                            command.Parameters.AddWithValue(@"MedicationName", System.DBNull.Value);
                        if (prescriptionsDTO.Dosage != "" && prescriptionsDTO.Dosage != null)
                            command.Parameters.AddWithValue(@"Dosage", prescriptionsDTO.Dosage);
                        else
                            command.Parameters.AddWithValue(@"Dosage", System.DBNull.Value);
                        if (prescriptionsDTO.Frequency != "" && prescriptionsDTO.Frequency != null)
                            command.Parameters.AddWithValue(@"Frequency", prescriptionsDTO.Frequency);
                        else
                            command.Parameters.AddWithValue(@"Frequency", System.DBNull.Value);
                        if (prescriptionsDTO.StartDate != DateTime.MinValue && prescriptionsDTO.StartDate != null)
                            command.Parameters.AddWithValue(@"StartDate", prescriptionsDTO.StartDate);
                        else
                            command.Parameters.AddWithValue(@"StartDate", System.DBNull.Value);
                        if (prescriptionsDTO.EndDate != DateTime.MinValue && prescriptionsDTO.EndDate != null)
                            command.Parameters.AddWithValue(@"EndDate", prescriptionsDTO.EndDate);
                        else
                            command.Parameters.AddWithValue(@"EndDate", System.DBNull.Value);
                        if (prescriptionsDTO.SpecialInstructions != "" && prescriptionsDTO.SpecialInstructions != null)
                            command.Parameters.AddWithValue(@"SpecialInstructions", prescriptionsDTO.SpecialInstructions);
                        else
                            command.Parameters.AddWithValue(@"SpecialInstructions", System.DBNull.Value);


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
        public static PrescriptionsDTO GetPrescriptionsInfoByID(int PrescriptionID)
        {

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Prescriptions  where PrescriptionID=@PrescriptionID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PrescriptionID", PrescriptionID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found

                                string Dosage = " ";
                                string Frequency = "";
                                string SpecialInstructions = "";
                                if (reader["Dosage"] != DBNull.Value)
                                    Dosage = reader.GetString(reader.GetOrdinal("Dosage"));
                                else
                                    Dosage = " ";

                                if (reader["Frequency"] != DBNull.Value)
                                    Frequency = reader.GetString(reader.GetOrdinal("Frequency"));
                                else
                                    Frequency = " ";

                                if (reader["SpecialInstructions"] != DBNull.Value)
                                    SpecialInstructions = reader.GetString(reader.GetOrdinal("SpecialInstructions"));
                                else
                                    SpecialInstructions = " ";



                                PrescriptionsDTO PrescriptionsDTO = new PrescriptionsDTO(
    reader.GetInt32(reader.GetOrdinal("PrescriptionID"))
    , reader.GetInt32(reader.GetOrdinal("MedicalRecordID")),
       reader.GetString(reader.GetOrdinal("MedicationName")),
                                Dosage, Frequency,
                                       reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                       reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                SpecialInstructions

                             );

                                return PrescriptionsDTO;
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


        public static bool DeletePrescriptions(int PrescriptionID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();


                string query = @"Delete Prescriptions  where PrescriptionID=@PrescriptionID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PrescriptionID", PrescriptionID);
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




    }
}
