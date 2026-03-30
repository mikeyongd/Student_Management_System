// 文件用途：学生数据访问类，负责学生信息的增删改查

using System;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// 学生数据访问类
    /// </summary>
    public class StudentDAL
    {
        /// <summary>
        /// 查询所有学生信息
        /// </summary>
        /// <returns>学生数据表</returns>
        public DataTable GetAllStudents()
        {
            try
            {
                string sql = "SELECT StudentId, StudentNo, StudentName, Gender, Age, ClassName, Major, Phone, Address, CreateTime " +
                             "FROM Student ORDER BY StudentId ASC";

                return DbHelper.GetDataTable(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("查询全部学生信息时发生错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 按学号和姓名查询学生信息
        /// 如果条件为空，则查询全部数据
        /// </summary>
        /// <param name="studentNo">学号</param>
        /// <param name="studentName">姓名</param>
        /// <returns>学生数据表</returns>
        public DataTable SearchStudents(string studentNo, string studentName)
        {
            try
            {
                string sql = "SELECT StudentId, StudentNo, StudentName, Gender, Age, ClassName, Major, Phone, Address, CreateTime " +
                             "FROM Student WHERE 1 = 1";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@StudentNo", studentNo),
                    new SqlParameter("@StudentName", studentName)
                };

                if (!string.IsNullOrEmpty(studentNo))
                {
                    sql += " AND StudentNo LIKE '%' + @StudentNo + '%'";
                }

                if (!string.IsNullOrEmpty(studentName))
                {
                    sql += " AND StudentName LIKE '%' + @StudentName + '%'";
                }

                sql += " ORDER BY StudentId ASC";

                return DbHelper.GetDataTable(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("查询学生信息时发生错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 添加学生信息
        /// </summary>
        /// <param name="student">学生对象</param>
        /// <returns>受影响的行数</returns>
        public int AddStudent(Student student)
        {
            try
            {
                string sql = "INSERT INTO Student(StudentNo, StudentName, Gender, Age, ClassName, Major, Phone, Address) " +
                             "VALUES(@StudentNo, @StudentName, @Gender, @Age, @ClassName, @Major, @Phone, @Address)";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@StudentNo", student.StudentNo),
                    new SqlParameter("@StudentName", student.StudentName),
                    new SqlParameter("@Gender", student.Gender),
                    new SqlParameter("@Age", student.Age),
                    new SqlParameter("@ClassName", student.ClassName),
                    new SqlParameter("@Major", student.Major),
                    new SqlParameter("@Phone", student.Phone),
                    new SqlParameter("@Address", student.Address)
                };

                return DbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("添加学生信息时发生错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 修改学生信息
        /// </summary>
        /// <param name="student">学生对象</param>
        /// <returns>受影响的行数</returns>
        public int UpdateStudent(Student student)
        {
            try
            {
                string sql = "UPDATE Student SET StudentNo = @StudentNo, StudentName = @StudentName, Gender = @Gender, " +
                             "Age = @Age, ClassName = @ClassName, Major = @Major, Phone = @Phone, Address = @Address " +
                             "WHERE StudentId = @StudentId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@StudentNo", student.StudentNo),
                    new SqlParameter("@StudentName", student.StudentName),
                    new SqlParameter("@Gender", student.Gender),
                    new SqlParameter("@Age", student.Age),
                    new SqlParameter("@ClassName", student.ClassName),
                    new SqlParameter("@Major", student.Major),
                    new SqlParameter("@Phone", student.Phone),
                    new SqlParameter("@Address", student.Address),
                    new SqlParameter("@StudentId", student.StudentId)
                };

                return DbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("修改学生信息时发生错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 根据学生编号删除学生信息
        /// </summary>
        /// <param name="studentId">学生编号</param>
        /// <returns>受影响的行数</returns>
        public int DeleteStudent(int studentId)
        {
            try
            {
                string sql = "DELETE FROM Student WHERE StudentId = @StudentId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@StudentId", studentId)
                };

                return DbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("删除学生信息时发生错误：" + ex.Message);
            }
        }
    }
}

