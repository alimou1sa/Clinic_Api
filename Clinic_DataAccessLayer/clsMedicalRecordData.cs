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
    public class MedicalRecordDTO
    {
        public MedicalRecordDTO(int MedicalRecordID, string visitDescription,string Diagnosis,string Notes)
        {
            this.MedicalRecordID = MedicalRecordID;
            this.visitDescription = visitDescription;
            this.Diagnosis = Diagnosis;
            this.Notes = Notes;
        }

        public int MedicalRecordID { get; set; }
        public string visitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string Notes { get; set; }
    }


    public class clsMedicalRecordData
    {


        public static List<MedicalRecordDTO> GetAllMedicalRecord()
        {
            List<MedicalRecordDTO> ListDto = new List<MedicalRecordDTO>();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();

                    string query = "select * from MedicalRecord ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        { 
                            while (reader.Read())
                            {
                                string visitDescription = " ";
                                string Diagnosis = "";
                                string Notes = "";
                                if (reader["visitDescription"] != DBNull.Value)
                                    visitDescription = reader.GetString(reader.GetOrdinal("visitDescription"));
                                else
                                    visitDescription = " ";

                                if (reader["Diagnosis"] != DBNull.Value)
                                    Diagnosis = reader.GetString(reader.GetOrdinal("Diagnosis"));
                                else
                                    Diagnosis = " ";

                                if (reader["Notes"] != DBNull.Value)
                                    Notes = reader.GetString(reader.GetOrdinal("Notes"));
                                else
                                    Notes = " ";

                                MedicalRecordDTO MedicalRecordDTO = new MedicalRecordDTO(

    reader.GetInt32(reader.GetOrdinal("MedicalRecordID")), visitDescription, Diagnosis, Notes
    );
                                ListDto.Add(MedicalRecordDTO);
                            }
                    }
                    }

                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                ListDto = null;
            }

            return ListDto;

        }

        public static int AddNewMedicalRecord(MedicalRecordDTO medicalRecordDTO)
        {
            int ID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = @"INSERT INTO [dbo].[MedicalRecord]  (              
 [visitDescription],              
 [Diagnosis],              
 [Notes])
  VALUES 
(@visitDescription
,@Diagnosis 
,@Notes 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        
                        if (medicalRecordDTO.visitDescription != "" && medicalRecordDTO. visitDescription != null)
                            command.Parameters.AddWithValue(@"visitDescription", medicalRecordDTO.visitDescription);
                        else
                            command.Parameters.AddWithValue(@"visitDescription", System.DBNull.Value); ;
                        if (medicalRecordDTO.Diagnosis != "" && medicalRecordDTO.Diagnosis != null)
                            command.Parameters.AddWithValue(@"Diagnosis", medicalRecordDTO.Diagnosis);
                        else
                            command.Parameters.AddWithValue(@"Diagnosis", System.DBNull.Value); ;
                        if (medicalRecordDTO.Notes != "" && medicalRecordDTO.Notes != null)
                            command.Parameters.AddWithValue(@"Notes", medicalRecordDTO.Notes);
                        else
                            command.Parameters.AddWithValue(@"Notes", System.DBNull.Value);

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

        public static bool UpdateMedicalRecord( MedicalRecordDTO medicalRecordDTO)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();



                    string query = @"UPDATE [dbo].[MedicalRecord]  set                   
 [visitDescription] =@visitDescription,                  
 [Diagnosis] =@Diagnosis,                  
 [Notes] =@Notes
 Where MedicalRecordID=@MedicalRecordID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"MedicalRecordID", medicalRecordDTO.MedicalRecordID);



                        if (medicalRecordDTO.visitDescription != "" && medicalRecordDTO.visitDescription != null)
                            command.Parameters.AddWithValue(@"visitDescription", medicalRecordDTO.visitDescription);
                        else
                            command.Parameters.AddWithValue(@"visitDescription", System.DBNull.Value); ;
                        if (medicalRecordDTO.Diagnosis != "" && medicalRecordDTO.Diagnosis != null)
                            command.Parameters.AddWithValue(@"Diagnosis", medicalRecordDTO.Diagnosis);
                        else
                            command.Parameters.AddWithValue(@"Diagnosis", System.DBNull.Value); ;
                        if (medicalRecordDTO.Notes != "" && medicalRecordDTO.Notes != null)
                            command.Parameters.AddWithValue(@"Notes", medicalRecordDTO.Notes);
                        else
                            command.Parameters.AddWithValue(@"Notes", System.DBNull.Value);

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

        public static MedicalRecordDTO GetMedicalRecordInfoByID(int MedicalRecordID)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"select * from MedicalRecord  where MedicalRecordID=@MedicalRecordID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string visitDescription = " ";
                                string Diagnosis = "";
                                string Notes = "";
                                if (reader["visitDescription"] != DBNull.Value)
                                    visitDescription = reader.GetString(reader.GetOrdinal("visitDescription"));
                                else
                                    visitDescription = " ";

                                if (reader["Diagnosis"] != DBNull.Value)
                                    Diagnosis = reader.GetString(reader.GetOrdinal("Diagnosis"));
                                else
                                    Diagnosis = " ";

                                if (reader["Notes"] != DBNull.Value)
                                    Notes = reader.GetString(reader.GetOrdinal("Notes"));
                                else
                                    Notes = " ";

                                MedicalRecordDTO MedicalRecordDTO = new MedicalRecordDTO(

    reader.GetInt32(reader.GetOrdinal("MedicalRecordID")), visitDescription, Diagnosis, Notes
    );
                                return MedicalRecordDTO;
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

        public static  bool DeleteMedicalRecord(int MedicalRecordID)
        {

            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();

                string query = @"Delete MedicalRecord  where MedicalRecordID=@MedicalRecordID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);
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
