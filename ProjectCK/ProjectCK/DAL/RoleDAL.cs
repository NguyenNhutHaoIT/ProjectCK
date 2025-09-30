using System;
using System.Data;
using System.Data.SqlClient;

namespace ProjectDBMS.DAL
{
    public class RoleDAL
    {
        private readonly DBConnect db = new DBConnect();

        public DataTable GetAll()
        {
            return db.GetData("SELECT * FROM vw_Role");
        }

        public int Insert(string roleName, string desc)
        {
            return db.ExecuteNonQuery("sp_ThemRole",
                new SqlParameter("@RoleName", roleName),
                new SqlParameter("@Description", desc ?? (object)DBNull.Value));
        }

        public int Update(int id, string roleName, string desc)
        {
            return db.ExecuteNonQuery("sp_SuaRole",
                new SqlParameter("@RoleID", id),
                new SqlParameter("@RoleName", roleName),
                new SqlParameter("@Description", desc ?? (object)DBNull.Value));
        }

        public int Delete(int id)
        {
            return db.ExecuteNonQuery("sp_XoaRole",
                new SqlParameter("@RoleID", id));
        }
    }
}
