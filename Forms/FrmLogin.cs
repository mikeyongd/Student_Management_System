// 文件用途：管理员登录窗体，负责输入账号密码并完成登录验证

using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Forms
{
    /// <summary>
    /// 登录窗体
    /// </summary>
    public class FrmLogin : Form
    {
        private Panel panelHeader;
        private Panel panelContent;
        private Label lblTitle;
        private Label lblUserName;
        private Label lblPassword;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;

        public FrmLogin()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 初始化窗体和控件
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.panelContent = new Panel();
            this.lblTitle = new Label();
            this.lblUserName = new Label();
            this.lblPassword = new Label();
            this.txtUserName = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();

            // 窗体基本属性设置
            this.Text = "学生信息管理系统 - 登录";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(440, 300);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            UIStyleHelper.ApplyFormStyle(this);

            // 顶部标题区域
            this.panelHeader.BackColor = UIStyleHelper.PrimaryColor;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Size = new Size(440, 70);

            // 中间内容区域
            this.panelContent.BackColor = UIStyleHelper.PanelBackColor;
            this.panelContent.Location = new Point(35, 90);
            this.panelContent.Size = new Size(370, 175);
            this.panelContent.BorderStyle = BorderStyle.FixedSingle;

            // 标题标签
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(105, 20);
            this.lblTitle.Text = "学生信息管理系统";

            // 用户名标签
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new Font("Microsoft YaHei", 10.5F);
            this.lblUserName.ForeColor = UIStyleHelper.TextColor;
            this.lblUserName.Location = new Point(45, 35);
            this.lblUserName.Text = "用户名：";

            // 用户名输入框
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Font = new Font("Microsoft YaHei", 10F);
            this.txtUserName.Location = new Point(120, 31);
            this.txtUserName.Size = new Size(190, 25);
            UIStyleHelper.ApplyTextBoxStyle(this.txtUserName);

            // 密码标签
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Microsoft YaHei", 10.5F);
            this.lblPassword.ForeColor = UIStyleHelper.TextColor;
            this.lblPassword.Location = new Point(45, 82);
            this.lblPassword.Text = "密  码：";

            // 密码输入框
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Font = new Font("Microsoft YaHei", 10F);
            this.txtPassword.Location = new Point(120, 78);
            this.txtPassword.Size = new Size(190, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            UIStyleHelper.ApplyTextBoxStyle(this.txtPassword);

            // 登录按钮
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Text = "登录";
            this.btnLogin.Font = new Font("Microsoft YaHei", 10F);
            this.btnLogin.Size = new Size(100, 36);
            this.btnLogin.Location = new Point(72, 122);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnLogin);
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // 退出按钮
            this.btnExit.Name = "btnExit";
            this.btnExit.Text = "退出";
            this.btnExit.Font = new Font("Microsoft YaHei", 10F);
            this.btnExit.Size = new Size(100, 36);
            this.btnExit.Location = new Point(195, 122);
            UIStyleHelper.ApplySecondaryButtonStyle(this.btnExit);
            this.btnExit.Click += new EventHandler(this.btnExit_Click);

            // 设置回车键默认触发登录，Esc 键默认触发退出
            this.AcceptButton = this.btnLogin;
            this.CancelButton = this.btnExit;

            // 将控件添加到窗体
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelContent.Controls.Add(this.lblUserName);
            this.panelContent.Controls.Add(this.lblPassword);
            this.panelContent.Controls.Add(this.txtUserName);
            this.panelContent.Controls.Add(this.txtPassword);
            this.panelContent.Controls.Add(this.btnLogin);
            this.panelContent.Controls.Add(this.btnExit);

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelContent);
        }

        /// <summary>
        /// 登录按钮单击事件
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 第一步：获取用户输入的用户名和密码，并去掉前后空格
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 第二步：判断输入内容是否为空
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("请输入用户名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入密码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                // 第三步：调用数据访问层，去数据库中查询管理员信息
                AdminDAL adminDAL = new AdminDAL();
                Admin admin = adminDAL.GetAdminByLogin(userName, password);

                // 第四步：根据查询结果判断是否登录成功
                if (admin != null)
                {
                    MessageBox.Show("登录成功，欢迎您：" + admin.RealName, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 第五步：打开主界面，并隐藏当前登录窗体
                    FrmMain frmMain = new FrmMain(admin.RealName);
                    this.Hide();

                    // 使用 ShowDialog 打开主界面，主界面关闭后再关闭登录窗体
                    frmMain.ShowDialog();
                    this.Close();
                }
                else
                {
                    // 用户名或密码错误时给出提示
                    MessageBox.Show("用户名或密码错误，请重新输入！", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                // 如果程序连接数据库或查询时出错，在这里提示异常信息
                MessageBox.Show("登录过程中发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 退出按钮单击事件
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // 关闭当前程序
            Application.Exit();
        }
    }
}
