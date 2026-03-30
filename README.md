# 学生信息管理系统

一个基于 C# WinForms 和 SQL Server 开发的学生信息管理系统，适合大学课程设计使用。

## 一、项目功能

- 管理员登录
- 学生信息添加
- 学生信息修改
- 学生信息删除
- 学生信息查询
- 学生数据统计

## 二、开发环境

- Visual Studio
- .NET Framework 4.7.2
- SQL Server
- SQL Server Management Studio（SSMS）

## 三、如何运行项目

### 1. 导入数据库

1. 打开 SQL Server Management Studio
2. 连接你的 SQL Server
3. 打开项目中的脚本文件：

`Database/StudentManagementDB.sql`

4. 点击执行
5. 执行完成后，会自动创建：
   - `StudentManagementDB` 数据库
   - `Admin` 表
   - `Student` 表
   - 测试数据

### 2. 配置连接字符串

打开项目中的 `App.config` 文件，确认连接字符串是否正确：

```xml
<connectionStrings>
  <add
    name="StudentManagementDB"
    connectionString="Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True"
    providerName="System.Data.SqlClient" />
</connectionStrings>
```

说明：

- `Data Source=.` 表示连接本机默认 SQL Server
- 如果你的数据库实例名称不同，需要改成自己的服务器名称

### 3. 打开项目运行

1. 用 Visual Studio 打开项目
2. 生成项目
3. 启动运行

### 4. 默认登录账号

- 用户名：`admin`
- 密码：`123456`

## 四、如何导入数据库

数据库导入方法如下：

1. 打开 SSMS
2. 连接数据库服务器
3. 新建查询
4. 将 `Database/StudentManagementDB.sql` 中的内容复制进去
5. 点击“执行”
6. 如果提示执行成功，说明数据库已经导入完成

## 五、项目结构

- `Models`：实体类
- `DAL`：数据库访问层
- `Forms`：窗体界面
- `Database`：数据库脚本

## 六、说明

本项目使用基础的 ADO.NET 实现数据库操作，代码结构简单，适合学习、课程设计和答辩展示。
