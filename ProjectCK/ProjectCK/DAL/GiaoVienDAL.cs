using System;
using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class GiaoVienDAL
    {
        private readonly DBConnect db = new DBConnect();

        public DataTable GetAll()
        {
            return db.GetData("SELECT * FROM vw_GiaoVien");
        }

        public int Insert(string hoTen, string ngaySinh, byte gioiTinh, byte trangThai, string loaiNV,
                          string email, string dienThoai, string danToc, string tonGiao,
                          string noiThuongTru, string queQuan)
        {
            return db.ExecuteNonQuery("sp_ThemGiaoVien",
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@LoaiNV", loaiNV ?? (object)DBNull.Value),
                new SqlParameter("@Email", email ?? (object)DBNull.Value),
                new SqlParameter("@DienThoai", dienThoai ?? (object)DBNull.Value),
                new SqlParameter("@DanToc", danToc ?? (object)DBNull.Value),
                new SqlParameter("@TonGiao", tonGiao ?? (object)DBNull.Value),
                new SqlParameter("@NoiThuongTru", noiThuongTru ?? (object)DBNull.Value),
                new SqlParameter("@QueQuan", queQuan ?? (object)DBNull.Value));
        }

        public int Update(int id, string hoTen, string email, string dienThoai)
        {
            return db.ExecuteNonQuery("sp_SuaGiaoVien",
                new SqlParameter("@GiaoVienID", id),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@Email", email),
                new SqlParameter("@DienThoai", dienThoai));
        }

        public int Delete(int id)
        {
            return db.ExecuteNonQuery("sp_XoaGiaoVien",
                new SqlParameter("@GiaoVienID", id));
        }
    }
}
