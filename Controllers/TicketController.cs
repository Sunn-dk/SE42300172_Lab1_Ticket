using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;
using TVM_System.Models;

namespace TVM_System.Controllers
{
    public class TicketController
    {
        // Lấy chuỗi kết nối từ App.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["TVM_DB"].ConnectionString;

        // Lấy danh sách Ga đang hoạt động (FR02)
        public List<Station> GetStations()
        {
            List<Station> stations = new List<Station>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT StationID, StationName FROM Station WHERE IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    stations.Add(new Station
                    {
                        StationID = Convert.ToInt32(reader["StationID"]),
                        StationName = reader["StationName"].ToString()
                    });
                }
            }
            return stations;
        }

        // Tính tiền vé dựa vào Ga đi và Ga đến (FR03)
        public decimal CalculateFare(int departureID, int destinationID)
        {
            decimal price = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Price FROM FareRule WHERE DepartureStationID = @dep AND DestinationStationID = @dest";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@dep", departureID);
                cmd.Parameters.AddWithValue("@dest", destinationID);
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null) price = Convert.ToDecimal(result);
            }
            return price;
        }

        // Tạo giao dịch thanh toán Pending và sinh mã QR động (FR06)
        public Guid CreateTransaction(decimal amount, string method)
        {
            Guid transId = Guid.NewGuid();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO PaymentTransaction (TransactionID, PaymentMethod, Amount, PaymentStatus, ExternalQR_Code) 
                                 VALUES (@id, @method, @amount, 'Pending', @qrCode)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", transId);
                cmd.Parameters.AddWithValue("@method", method);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@qrCode", $"https://momo.vn/pay?id={transId}"); // QR ảo động

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return transId;
        }

        // Cập nhật trạng thái giao dịch (Timeout NFR02 hoặc Success)
        public void UpdateTransactionStatus(Guid transId, string status, string errorMsg = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE PaymentTransaction SET PaymentStatus = @status, ErrorMessage = @error WHERE TransactionID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@error", errorMsg);
                cmd.Parameters.AddWithValue("@id", transId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}