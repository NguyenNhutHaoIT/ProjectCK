using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class MonHocDAL
    {
        private readonly DBConnect db = new DBConnect();

        public DataTable GetAll()
        {
            return db.GetData("SELECT * FROM vw_MonHoc");
        }

        public int Insert(string tenMon)
        {
            return db.ExecuteNonQuery("sp_ThemMonHoc",
                new SqlParameter("@TenMon", tenMon));
        }

        public int Update(int id, string tenMon)
        {
            return db.ExecuteNonQuery("sp_SuaMonHoc",
                new SqlParameter("@MonHocID", id),
                new SqlParameter("@TenMon", tenMon));
        }

        public int Delete(int id)
        {
            return db.ExecuteNonQuery("sp_XoaMonHoc",
                new SqlParameter("@MonHocID", id));
        }
    }
}
