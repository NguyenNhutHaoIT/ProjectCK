using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class PhanCongDAL
    {
        private readonly DBConnect db = new DBConnect();

        public DataTable GetAll()
        {
            return db.GetData("SELECT * FROM vw_PhanCong");
        }

        public int Insert(int giaoVienID, int monHocID, int lopHocID, string namHoc)
        {
            return db.ExecuteNonQuery("sp_ThemPhanCong",
                new SqlParameter("@GiaoVienID", giaoVienID),
                new SqlParameter("@MonHocID", monHocID),
                new SqlParameter("@LopHocID", lopHocID),
                new SqlParameter("@NamHoc", namHoc));
        }

        public int Update(int id, int giaoVienID, int monHocID, int lopHocID, string namHoc)
        {
            return db.ExecuteNonQuery("sp_SuaPhanCong",
                new SqlParameter("@PhanCongID", id),
                new SqlParameter("@GiaoVienID", giaoVienID),
                new SqlParameter("@MonHocID", monHocID),
                new SqlParameter("@LopHocID", lopHocID),
                new SqlParameter("@NamHoc", namHoc));
        }

        public int Delete(int id)
        {
            return db.ExecuteNonQuery("sp_XoaPhanCong",
                new SqlParameter("@PhanCongID", id));
        }
    }
}
