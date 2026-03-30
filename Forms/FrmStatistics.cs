// 文件用途：数据统计窗体，用于显示学生总人数、男女人数和各班级人数

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.DAL;

namespace StudentManagementSystem.Forms
{
    /// <summary>
    /// 数据统计窗体
    /// </summary>
    public class FrmStatistics : Form
    {
        private Panel panelSummary;
        private Label lblTitle;
        private Label lblTotalTitle;
        private Label lblTotalCount;
        private Label lblMaleTitle;
        private Label lblMaleCount;
        private Label lblFemaleTitle;
        private Label lblFemaleCount;
        private Label lblClassTitle;
        private FlowLayoutPanel panelClassInfo;
        private Button btnRefresh;
        private Button btnClose;

        public FrmStatistics()
        {
            InitializeComponent();
            this.Load += new EventHandler(FrmStatistics_Load);
        }

        /// <summary>
        /// 初始化窗体和控件
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSummary = new Panel();
            this.lblTitle = new Label();
            this.lblTotalTitle = new Label();
            this.lblTotalCount = new Label();
            this.lblMaleTitle = new Label();
            this.lblMaleCount = new Label();
            this.lblFemaleTitle = new Label();
            this.lblFemaleCount = new Label();
            this.lblClassTitle = new Label();
            this.panelClassInfo = new FlowLayoutPanel();
            this.btnRefresh = new Button();
            this.btnClose = new Button();

            // 窗体基本设置
            this.Text = "学生信息统计";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(700, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            UIStyleHelper.ApplyFormStyle(this);

            // 标题
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(260, 20);
            this.lblTitle.Text = "学生信息统计";
            UIStyleHelper.ApplyTitleLabelStyle(this.lblTitle);

            // 汇总信息区域
            this.panelSummary.BackColor = UIStyleHelper.PanelBackColor;
            this.panelSummary.Location = new Point(60, 65);
            this.panelSummary.Size = new Size(580, 140);
            this.panelSummary.BorderStyle = BorderStyle.FixedSingle;

            // 总人数标题
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new Font("Microsoft YaHei", 11F);
            this.lblTotalTitle.ForeColor = UIStyleHelper.TextColor;
            this.lblTotalTitle.Location = new Point(35, 25);
            this.lblTotalTitle.Text = "学生总人数：";

            // 总人数结果
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            this.lblTotalCount.ForeColor = UIStyleHelper.PrimaryColor;
            this.lblTotalCount.Location = new Point(145, 25);
            this.lblTotalCount.Text = "0 人";

            // 男生人数标题
            this.lblMaleTitle.AutoSize = true;
            this.lblMaleTitle.Font = new Font("Microsoft YaHei", 11F);
            this.lblMaleTitle.ForeColor = UIStyleHelper.TextColor;
            this.lblMaleTitle.Location = new Point(35, 72);
            this.lblMaleTitle.Text = "男生人数：";

            // 男生人数结果
            this.lblMaleCount.AutoSize = true;
            this.lblMaleCount.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            this.lblMaleCount.ForeColor = UIStyleHelper.PrimaryColor;
            this.lblMaleCount.Location = new Point(145, 72);
            this.lblMaleCount.Text = "0 人";

            // 女生人数标题
            this.lblFemaleTitle.AutoSize = true;
            this.lblFemaleTitle.Font = new Font("Microsoft YaHei", 11F);
            this.lblFemaleTitle.ForeColor = UIStyleHelper.TextColor;
            this.lblFemaleTitle.Location = new Point(320, 72);
            this.lblFemaleTitle.Text = "女生人数：";

            // 女生人数结果
            this.lblFemaleCount.AutoSize = true;
            this.lblFemaleCount.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            this.lblFemaleCount.ForeColor = UIStyleHelper.PrimaryColor;
            this.lblFemaleCount.Location = new Point(430, 72);
            this.lblFemaleCount.Text = "0 人";

            // 班级统计标题
            this.lblClassTitle.AutoSize = true;
            this.lblClassTitle.Font = new Font("Microsoft YaHei", 11F);
            this.lblClassTitle.ForeColor = UIStyleHelper.TextColor;
            this.lblClassTitle.Location = new Point(60, 225);
            this.lblClassTitle.Text = "各班级人数统计：";

            // 班级统计面板
            this.panelClassInfo.Location = new Point(60, 260);
            this.panelClassInfo.Size = new Size(580, 150);
            this.panelClassInfo.BackColor = UIStyleHelper.PanelBackColor;
            this.panelClassInfo.BorderStyle = BorderStyle.FixedSingle;
            this.panelClassInfo.AutoScroll = true;
            this.panelClassInfo.FlowDirection = FlowDirection.TopDown;
            this.panelClassInfo.WrapContents = false;

            // 刷新按钮
            this.btnRefresh.Text = "刷新统计";
            this.btnRefresh.Font = new Font("Microsoft YaHei", 10F);
            this.btnRefresh.Size = new Size(110, 35);
            this.btnRefresh.Location = new Point(220, 430);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnRefresh);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            // 关闭按钮
            this.btnClose.Text = "关闭";
            this.btnClose.Font = new Font("Microsoft YaHei", 10F);
            this.btnClose.Size = new Size(110, 35);
            this.btnClose.Location = new Point(370, 430);
            UIStyleHelper.ApplySecondaryButtonStyle(this.btnClose);
            this.btnClose.Click += new EventHandler(btnClose_Click);

            // 将控件添加到窗体
            this.Controls.Add(this.lblTitle);
            this.panelSummary.Controls.Add(this.lblTotalTitle);
            this.panelSummary.Controls.Add(this.lblTotalCount);
            this.panelSummary.Controls.Add(this.lblMaleTitle);
            this.panelSummary.Controls.Add(this.lblMaleCount);
            this.panelSummary.Controls.Add(this.lblFemaleTitle);
            this.panelSummary.Controls.Add(this.lblFemaleCount);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.lblClassTitle);
            this.Controls.Add(this.panelClassInfo);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);
        }

        /// <summary>
        /// 窗体加载时执行统计
        /// </summary>
        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        /// <summary>
        /// 加载统计数据并显示到界面上
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                LoadTotalCount();
                LoadGenderCount();
                LoadClassCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载统计信息失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 统计学生总人数
        /// </summary>
        private void LoadTotalCount()
        {
            // 查询学生总人数
            string sql = "SELECT COUNT(*) FROM Student";
            object result = DbHelper.ExecuteScalar(sql);

            int totalCount = 0;
            if (result != null)
            {
                totalCount = Convert.ToInt32(result);
            }

            lblTotalCount.Text = totalCount + " 人";
        }

        /// <summary>
        /// 统计男女人数
        /// </summary>
        private void LoadGenderCount()
        {
            // 查询男生人数
            string maleSql = "SELECT COUNT(*) FROM Student WHERE Gender = N'男'";
            object maleResult = DbHelper.ExecuteScalar(maleSql);

            // 查询女生人数
            string femaleSql = "SELECT COUNT(*) FROM Student WHERE Gender = N'女'";
            object femaleResult = DbHelper.ExecuteScalar(femaleSql);

            int maleCount = 0;
            int femaleCount = 0;

            if (maleResult != null)
            {
                maleCount = Convert.ToInt32(maleResult);
            }

            if (femaleResult != null)
            {
                femaleCount = Convert.ToInt32(femaleResult);
            }

            lblMaleCount.Text = maleCount + " 人";
            lblFemaleCount.Text = femaleCount + " 人";
        }

        /// <summary>
        /// 统计每个班级的人数
        /// </summary>
        private void LoadClassCount()
        {
            // 查询每个班级的人数
            string sql = "SELECT ClassName, COUNT(*) AS StudentCount " +
                         "FROM Student " +
                         "GROUP BY ClassName " +
                         "ORDER BY ClassName ASC";

            DataTable dataTable = DbHelper.GetDataTable(sql);

            // 先清空面板中的旧标签，避免重复显示
            panelClassInfo.Controls.Clear();

            // 如果没有数据，则显示提示信息
            if (dataTable.Rows.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.AutoSize = true;
                lblEmpty.Font = new Font("Microsoft YaHei", 10F);
                lblEmpty.Margin = new Padding(10, 10, 10, 10);
                lblEmpty.Text = "当前没有学生数据。";
                panelClassInfo.Controls.Add(lblEmpty);
                return;
            }

            // 遍历每一行数据，为每个班级创建一个标签
            foreach (DataRow row in dataTable.Rows)
            {
                Label lblClassInfo = new Label();
                lblClassInfo.AutoSize = true;
                lblClassInfo.Font = new Font("Microsoft YaHei", 10F);
                lblClassInfo.Margin = new Padding(10, 10, 10, 5);
                lblClassInfo.Text = "班级：" + row["ClassName"].ToString() + "，人数：" + row["StudentCount"].ToString() + " 人";
                panelClassInfo.Controls.Add(lblClassInfo);
            }
        }

        /// <summary>
        /// 刷新按钮单击事件，重新加载统计数据
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        /// <summary>
        /// 关闭按钮单击事件
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
