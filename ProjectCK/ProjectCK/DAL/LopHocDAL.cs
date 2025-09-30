using System;
using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class LopHocDAL
    {
        private readonly DBConnect db = new DBConnect();

        public DataTable GetAll()
        {
            return db.GetData("SELECT * FROM vw_LopHoc");
        }

        public int Insert(string tenLop, byte khoi, string namHoc, int? gvcNID)
        {
            return db.ExecuteNonQuery("sp_ThemLopHoc",
                new SqlParameter("@TenLop", tenLop),
                new SqlParameter("@Khoi", khoi),
                new SqlParameter("@NamHoc", namHoc),
                new SqlParameter("@GVCNID", gvcNID ?? (object)DBNull.Value));
        }

        public int Update(int id, string tenLop, byte khoi, string namHoc, int? gvcNID)
        {
            return db.ExecuteNonQuery("sp_SuaLopHoc",
                new SqlParameter("@LopHocID", id),
                new SqlParameter("@TenLop", tenLop),
                new SqlParameter("@Khoi", khoi),
                new SqlParameter("@NamHoc", namHoc),
                new SqlParameter("@GVCNID", gvcNID ?? (object)DBNull.Value));
        }

        public int Delete(int id)
        {
            return db.ExecuteNonQuery("sp_XoaLopHoc",
                new SqlParameter("@LopHocID", id));
        }
    }
}
