// 文件用途：学生实体类，对应数据库中的 Student 表

using System;

namespace StudentManagementSystem.Models
{
    /// <summary>
    /// 学生实体类
    /// </summary>
    public class Student
    {
        public int StudentId { get; set; }          // 学生主键编号
        public string StudentNo { get; set; }       // 学号
        public string StudentName { get; set; }     // 姓名
        public string Gender { get; set; }          // 性别
        public int Age { get; set; }                // 年龄
        public string ClassName { get; set; }       // 班级
        public string Major { get; set; }           // 专业
        public string Phone { get; set; }           // 电话
        public string Address { get; set; }         // 地址
        public DateTime CreateTime { get; set; }    // 创建时间
    }
}

