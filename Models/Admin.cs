// 文件用途：管理员实体类，对应数据库中的 Admin 表

using System;

namespace StudentManagementSystem.Models
{
    /// <summary>
    /// 管理员实体类
    /// </summary>
    public class Admin
    {
        public int AdminId { get; set; }          // 管理员编号
        public string UserName { get; set; }      // 登录用户名
        public string Password { get; set; }      // 登录密码
        public string RealName { get; set; }      // 真实姓名
        public DateTime CreateTime { get; set; }  // 创建时间
    }
}

