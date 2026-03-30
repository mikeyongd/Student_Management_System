// 文件用途：管理员数据访问类，负责登录验证

using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// 管理员数据访问类
    /// </summary>
    public class AdminDAL
    {
        /// <summary>
        /// 根据用户名和密码查询管理员信息
        /// 如果查询成功，返回管理员对象；如果失败，返回 null
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>管理员对象或 null</returns>
        public Admin GetAdminByLogin(string userName, string password)
        {
            try
            {
                // 使用参数化查询，避免 SQL 注入问题
                string sql = "SELECT AdminId, UserName, [Password], RealName, CreateTime " +
                             "FROM Admin WHERE UserName = @UserName AND [Password] = @Password";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserName", userName),
                    new SqlParameter("@Password", password)
                };

                DataTable dataTable = DbHelper.GetDataTable(sql, parameters);

                // 如果查询不到数据，说明用户名或密码错误
                if (dataTable.Rows.Count == 0)
                {
                    return null;
                }

                // 将查询结果转换为 Admin 对象，便于窗体层使用
                DataRow row = dataTable.Rows[0];
                Admin admin = new Admin();
                admin.AdminId = Convert.ToInt32(row["AdminId"]);
                admin.UserName = row["UserName"].ToString();
                admin.Password = row["Password"].ToString();
                admin.RealName = row["RealName"].ToString();
                admin.CreateTime = Convert.ToDateTime(row["CreateTime"]);

                return admin;
            }
            catch (Exception ex)
            {
                throw new Exception("验证管理员登录时发生错误：" + ex.Message);
            }
        }
    }
}

