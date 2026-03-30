// 文件用途：系统主界面窗体，登录成功后用于导航到各个功能模块

using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem.Forms
{
    /// <summary>
    /// 主界面窗体
    /// </summary>
    public class FrmMain : Form
    {
        private Panel panelHeader;
        private Panel panelContent;
        private Label lblWelcome;
        private Button btnStudentManage;
        private Button btnQueryStatistics;
        private Button btnExit;

        public FrmMain(string realName)
        {
            InitializeComponent(realName);
        }

        /// <summary>
        /// 初始化主界面控件
        /// </summary>
        /// <param name="realName">管理员真实姓名</param>
        private void InitializeComponent(string realName)
        {
            this.panelHeader = new Panel();
            this.panelContent = new Panel();
            this.lblWelcome = new Label();
            this.btnStudentManage = new Button();
            this.btnQueryStatistics = new Button();
            this.btnExit = new Button();

            // 窗体基本设置
            this.Text = "学生信息管理系统 - 主界面";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(600, 360);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            UIStyleHelper.ApplyFormStyle(this);

            // 顶部区域
            this.panelHeader.BackColor = UIStyleHelper.PrimaryColor;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Size = new Size(600, 85);

            // 内容区域
            this.panelContent.BackColor = UIStyleHelper.PanelBackColor;
            this.panelContent.Location = new Point(35, 115);
            this.panelContent.Size = new Size(530, 180);
            this.panelContent.BorderStyle = BorderStyle.FixedSingle;

            // 欢迎标签
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Microsoft YaHei", 14F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.White;
            this.lblWelcome.Location = new Point(110, 28);
            this.lblWelcome.Text = "欢迎进入学生信息管理系统，当前用户：" + realName;

            // 学生管理按钮
            this.btnStudentManage.Text = "学生管理";
            this.btnStudentManage.Font = new Font("Microsoft YaHei", 10F);
            this.btnStudentManage.Size = new Size(120, 45);
            this.btnStudentManage.Location = new Point(55, 67);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnStudentManage);
            this.btnStudentManage.Click += new EventHandler(this.btnStudentManage_Click);

            // 查询/统计按钮
            this.btnQueryStatistics.Text = "查询/统计";
            this.btnQueryStatistics.Font = new Font("Microsoft YaHei", 10F);
            this.btnQueryStatistics.Size = new Size(120, 45);
            this.btnQueryStatistics.Location = new Point(205, 67);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnQueryStatistics);
            this.btnQueryStatistics.Click += new EventHandler(this.btnQueryStatistics_Click);

            // 退出按钮
            this.btnExit.Text = "退出系统";
            this.btnExit.Font = new Font("Microsoft YaHei", 10F);
            this.btnExit.Size = new Size(120, 45);
            this.btnExit.Location = new Point(355, 67);
            UIStyleHelper.ApplySecondaryButtonStyle(this.btnExit);
            this.btnExit.Click += new EventHandler(this.btnExit_Click);

            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelContent.Controls.Add(this.btnStudentManage);
            this.panelContent.Controls.Add(this.btnQueryStatistics);
            this.panelContent.Controls.Add(this.btnExit);

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelContent);
        }

        /// <summary>
        /// 打开学生管理窗体
        /// </summary>
        private void btnStudentManage_Click(object sender, EventArgs e)
        {
            FrmStudent frmStudent = new FrmStudent();
            frmStudent.ShowDialog();
        }

        /// <summary>
        /// 打开查询/统计窗体
        /// 当前项目中查询功能已经集成在学生管理窗体中
        /// 这里主要打开统计窗体，便于课程设计演示
        /// </summary>
        private void btnQueryStatistics_Click(object sender, EventArgs e)
        {
            FrmStatistics frmStatistics = new FrmStatistics();
            frmStatistics.ShowDialog();
        }

        /// <summary>
        /// 退出系统
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
