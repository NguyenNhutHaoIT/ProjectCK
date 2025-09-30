using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class DBConnect
    {
        private static string _server = "TUNG";       // 👈 chỉnh theo tên SQL Server instance của bạn
        private static string _database = "GiaoVienNhanVien";  // 👈 tên DB bạn đang dùng
        private static string _connectionString;

        // ✅ Gọi khi login thành công
        public static void Initialize(string username, string password)
        {
            _connectionString = $@"
                Server={_server};
                Database={_database};
                User Id={username};
                Password={password};
                Encrypt=False;
                TrustServerCertificate=True;
                MultipleActiveResultSets=True;
                Connection Timeout=30;";
        }

        // ✅ Trả về DataTable từ query (SELECT, VIEW, FUNCTION)
        public DataTable GetData(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // ✅ Gọi Stored Procedure trả về DataTable
        public DataTable ExecuteProc(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // ✅ Thực thi INSERT / UPDATE / DELETE (proc hoặc query)
        public int ExecuteNonQuery(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // ✅ Thực thi trả về 1 giá trị (ví dụ COUNT, ID mới)
        public object ExecuteScalar(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
