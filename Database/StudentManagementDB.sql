-- 文件用途：学生信息管理系统数据库完整建库脚本

USE master;
GO

-- 如果数据库已存在，则先删除，便于课程设计演示时重复执行
IF DB_ID('StudentManagementDB') IS NOT NULL
BEGIN
    ALTER DATABASE StudentManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StudentManagementDB;
END
GO

-- 创建数据库
CREATE DATABASE StudentManagementDB;
GO

USE StudentManagementDB;
GO

-- 创建管理员表
CREATE TABLE dbo.Admin
(
    AdminId INT IDENTITY(1,1) PRIMARY KEY,                   -- 管理员编号
    UserName NVARCHAR(20) NOT NULL UNIQUE,                  -- 登录用户名
    [Password] NVARCHAR(50) NOT NULL,                       -- 登录密码
    RealName NVARCHAR(20) NOT NULL,                         -- 真实姓名
    CreateTime DATETIME NOT NULL DEFAULT GETDATE()          -- 创建时间
);
GO

-- 创建学生表
CREATE TABLE dbo.Student
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,                              -- 学生主键
    StudentNo NVARCHAR(20) NOT NULL UNIQUE,                               -- 学号
    StudentName NVARCHAR(30) NOT NULL,                                    -- 姓名
    Gender NVARCHAR(2) NOT NULL CHECK (Gender IN (N'男', N'女')),         -- 性别
    Age INT NOT NULL CHECK (Age BETWEEN 15 AND 60),                       -- 年龄
    ClassName NVARCHAR(50) NOT NULL,                                      -- 班级
    Major NVARCHAR(50) NOT NULL,                                          -- 专业
    Phone NVARCHAR(20) NULL,                                              -- 电话
    Address NVARCHAR(100) NULL,                                           -- 地址
    CreateTime DATETIME NOT NULL DEFAULT GETDATE()                        -- 创建时间
);
GO

-- 创建索引，提高查询效率
CREATE INDEX IX_Student_StudentNo ON dbo.Student(StudentNo);
CREATE INDEX IX_Student_StudentName ON dbo.Student(StudentName);
CREATE INDEX IX_Student_ClassName ON dbo.Student(ClassName);
GO

-- 插入管理员测试数据
INSERT INTO dbo.Admin (UserName, [Password], RealName)
VALUES
(N'admin', N'123456', N'系统管理员');
GO

-- 插入学生测试数据（至少3条）
INSERT INTO dbo.Student (StudentNo, StudentName, Gender, Age, ClassName, Major, Phone, Address)
VALUES
(N'2023001', N'张三', N'男', 20, N'计算机1班', N'软件工程', N'13800000001', N'北京市朝阳区'),
(N'2023002', N'李四', N'女', 19, N'计算机1班', N'软件工程', N'13800000002', N'上海市浦东新区'),
(N'2023003', N'王五', N'男', 21, N'计算机2班', N'计算机科学与技术', N'13800000003', N'广州市天河区'),
(N'2023004', N'赵六', N'女', 20, N'信息管理1班', N'信息管理', N'13800000004', N'深圳市南山区');
GO

