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

    public class PaymentDto
    {
        public PaymentDto(int PaymentID, DateTime PaymentDate, string paymentMethod, decimal AmountPaid, string Notes)
        {
            this.PaymentID = PaymentID;
            this.PaymentDate = PaymentDate;
            this.paymentMethod = paymentMethod;
            this.AmountPaid = AmountPaid;
            this.Notes = Notes;
        }

        public int PaymentID { set; get; }
        public DateTime PaymentDate { get; set; }
        public string paymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public string Notes { get; set; }

    }

    public class clsPaymentData
    {
        public static List<PaymentDto> GetAllPayment()
        {

            List<PaymentDto> paymentDtos= new List<PaymentDto>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = "select * from Payment";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                string Notes = "";
                                if (reader["Notes"] != DBNull.Value)
                                    Notes = reader.GetString(reader.GetOrdinal("Notes"));
                                else
                                    Notes = " ";

                                PaymentDto paymentDto = new PaymentDto(
reader.GetInt32(reader.GetOrdinal("PaymentID")),
reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
reader.GetString(reader.GetOrdinal("paymentMethod")),
reader.GetDecimal(reader.GetOrdinal("AmountPaid")),
Notes
);
                                paymentDtos.Add(paymentDto);
                            }
                        }
                    }

                }

            }

            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                paymentDtos = null;
            }
            return paymentDtos;

        }

        public static int AddNewPayment(PaymentDto paymentDto)
        {
            int ID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                     connection.Open();
                    string query = @"INSERT INTO [dbo].[Payment]  (              
 [PaymentDate],              
 [paymentMethod],              
 [AmountPaid],              
 [Notes])
  VALUES 
(@PaymentDate 
,@paymentMethod 
,@AmountPaid 
,@Notes 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"PaymentDate", paymentDto.PaymentDate);

                        command.Parameters.AddWithValue(@"paymentMethod", paymentDto.paymentMethod);

                        command.Parameters.AddWithValue(@"AmountPaid", paymentDto.AmountPaid);
                        ;
                        if (paymentDto.Notes != "" && paymentDto.Notes != null)
                            command.Parameters.AddWithValue(@"Notes", paymentDto.Notes);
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

        public static bool UpdatePayment(PaymentDto paymentDto)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                     connection.Open();

                    string query = @"UPDATE [dbo].[Payment]  set                   
 [PaymentDate] =@PaymentDate,                  
 [paymentMethod] =@paymentMethod,                  
 [AmountPaid] =@AmountPaid,                  
 [Notes] =@Notes
 Where PaymentID=@PaymentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PaymentID", paymentDto.PaymentID);

                        command.Parameters.AddWithValue(@"PaymentDate", paymentDto.PaymentDate);
                        command.Parameters.AddWithValue(@"paymentMethod", paymentDto.paymentMethod);
                        command.Parameters.AddWithValue(@"AmountPaid", paymentDto.AmountPaid);
                        if (paymentDto.Notes != "" && paymentDto. Notes != null)
                            command.Parameters.AddWithValue(@"Notes", paymentDto.Notes);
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


        public static PaymentDto GetPaymentInfoByID(int PaymentID)
        {

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Payment  where PaymentID=@PaymentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PaymentID", PaymentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                string Notes = "";
                                if (reader["Notes"] != DBNull.Value)
                                    Notes = reader.GetString(reader.GetOrdinal("Notes"));
                                else
                                    Notes = "";

                                PaymentDto paymentDto = new PaymentDto(
                                    reader.GetInt32(reader.GetOrdinal("PaymentID")),
                                          reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
reader.GetString(reader.GetOrdinal("paymentMethod")),
 reader.GetDecimal(reader.GetOrdinal("AmountPaid")),
Notes
);

                                return paymentDto;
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

        public static bool DeletePayment(int PaymentID)
        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                 connection.Open();

                string query = @"Delete Payment  where PaymentID=@PaymentID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PaymentID", PaymentID);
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
