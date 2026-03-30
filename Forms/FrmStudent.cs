// 文件用途：学生管理窗体，实现学生信息的增删改查功能

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Forms
{
    /// <summary>
    /// 学生管理窗体
    /// </summary>
    public class FrmStudent : Form
    {
        private Label lblTitle;
        private GroupBox groupBoxInput;
        private Label lblStudentNo;
        private Label lblStudentName;
        private Label lblGender;
        private Label lblAge;
        private Label lblClassName;
        private Label lblMajor;
        private Label lblPhone;
        private Label lblAddress;
        private TextBox txtStudentNo;
        private TextBox txtStudentName;
        private ComboBox cboGender;
        private TextBox txtAge;
        private TextBox txtClassName;
        private TextBox txtMajor;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;
        private DataGridView dgvStudent;
        private Label lblHint;

        private readonly StudentDAL studentDAL = new StudentDAL();
        private int selectedStudentId = 0;

        public FrmStudent()
        {
            InitializeComponent();
            this.Load += new EventHandler(FrmStudent_Load);
        }

        /// <summary>
        /// 初始化窗体和控件
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.groupBoxInput = new GroupBox();
            this.lblStudentNo = new Label();
            this.lblStudentName = new Label();
            this.lblGender = new Label();
            this.lblAge = new Label();
            this.lblClassName = new Label();
            this.lblMajor = new Label();
            this.lblPhone = new Label();
            this.lblAddress = new Label();
            this.txtStudentNo = new TextBox();
            this.txtStudentName = new TextBox();
            this.cboGender = new ComboBox();
            this.txtAge = new TextBox();
            this.txtClassName = new TextBox();
            this.txtMajor = new TextBox();
            this.txtPhone = new TextBox();
            this.txtAddress = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.dgvStudent = new DataGridView();
            this.lblHint = new Label();

            // 窗体基本设置
            this.Text = "学生信息管理";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(980, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            UIStyleHelper.ApplyFormStyle(this);

            // 页面标题
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei", 15F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 18);
            this.lblTitle.Text = "学生信息管理";
            UIStyleHelper.ApplyTitleLabelStyle(this.lblTitle);

            // 输入区域分组框
            this.groupBoxInput.Text = "学生信息录入与查询";
            this.groupBoxInput.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            this.groupBoxInput.ForeColor = UIStyleHelper.TextColor;
            this.groupBoxInput.BackColor = UIStyleHelper.PanelBackColor;
            this.groupBoxInput.Location = new Point(20, 55);
            this.groupBoxInput.Size = new Size(940, 205);

            // 学号标签和输入框
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblStudentNo.ForeColor = UIStyleHelper.TextColor;
            this.lblStudentNo.Location = new Point(28, 38);
            this.lblStudentNo.Text = "学号：";

            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtStudentNo.Location = new Point(95, 34);
            this.txtStudentNo.Size = new Size(180, 24);
            this.txtStudentNo.KeyDown += new KeyEventHandler(txtStudentNo_KeyDown);
            UIStyleHelper.ApplyTextBoxStyle(this.txtStudentNo);

            // 姓名标签和输入框
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblStudentName.ForeColor = UIStyleHelper.TextColor;
            this.lblStudentName.Location = new Point(315, 38);
            this.lblStudentName.Text = "姓名：";

            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtStudentName.Location = new Point(382, 34);
            this.txtStudentName.Size = new Size(180, 24);
            this.txtStudentName.KeyDown += new KeyEventHandler(txtStudentName_KeyDown);
            UIStyleHelper.ApplyTextBoxStyle(this.txtStudentName);

            // 性别标签和下拉框
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblGender.ForeColor = UIStyleHelper.TextColor;
            this.lblGender.Location = new Point(602, 38);
            this.lblGender.Text = "性别：";

            this.cboGender.Name = "cboGender";
            this.cboGender.Font = new Font("Microsoft YaHei", 9.5F);
            this.cboGender.Location = new Point(668, 34);
            this.cboGender.Size = new Size(120, 27);
            this.cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboGender.Items.Add("男");
            this.cboGender.Items.Add("女");
            UIStyleHelper.ApplyComboBoxStyle(this.cboGender);

            // 年龄标签和输入框
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblAge.ForeColor = UIStyleHelper.TextColor;
            this.lblAge.Location = new Point(818, 38);
            this.lblAge.Text = "年龄：";

            this.txtAge.Name = "txtAge";
            this.txtAge.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtAge.Location = new Point(872, 34);
            this.txtAge.Size = new Size(45, 24);
            UIStyleHelper.ApplyTextBoxStyle(this.txtAge);

            // 班级标签和输入框
            this.lblClassName.AutoSize = true;
            this.lblClassName.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblClassName.ForeColor = UIStyleHelper.TextColor;
            this.lblClassName.Location = new Point(28, 84);
            this.lblClassName.Text = "班级：";

            this.txtClassName.Name = "txtClassName";
            this.txtClassName.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtClassName.Location = new Point(95, 80);
            this.txtClassName.Size = new Size(180, 24);
            UIStyleHelper.ApplyTextBoxStyle(this.txtClassName);

            // 专业标签和输入框
            this.lblMajor.AutoSize = true;
            this.lblMajor.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblMajor.ForeColor = UIStyleHelper.TextColor;
            this.lblMajor.Location = new Point(315, 84);
            this.lblMajor.Text = "专业：";

            this.txtMajor.Name = "txtMajor";
            this.txtMajor.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtMajor.Location = new Point(382, 80);
            this.txtMajor.Size = new Size(180, 24);
            UIStyleHelper.ApplyTextBoxStyle(this.txtMajor);

            // 电话标签和输入框
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblPhone.ForeColor = UIStyleHelper.TextColor;
            this.lblPhone.Location = new Point(602, 84);
            this.lblPhone.Text = "电话：";

            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtPhone.Location = new Point(668, 80);
            this.txtPhone.Size = new Size(250, 24);
            UIStyleHelper.ApplyTextBoxStyle(this.txtPhone);

            // 地址标签和输入框
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new Font("Microsoft YaHei", 9.5F);
            this.lblAddress.ForeColor = UIStyleHelper.TextColor;
            this.lblAddress.Location = new Point(28, 130);
            this.lblAddress.Text = "地址：";

            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Font = new Font("Microsoft YaHei", 9.5F);
            this.txtAddress.Location = new Point(95, 126);
            this.txtAddress.Size = new Size(467, 24);
            UIStyleHelper.ApplyTextBoxStyle(this.txtAddress);

            // 功能提示文字
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new Font("Microsoft YaHei", 9F);
            this.lblHint.ForeColor = Color.FromArgb(110, 118, 129);
            this.lblHint.Location = new Point(602, 130);
            this.lblHint.Text = "提示：输入学号或姓名后按回车查询，点击“刷新”恢复全部数据";

            // 添加按钮
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "添加";
            this.btnAdd.Font = new Font("Microsoft YaHei", 9.5F);
            this.btnAdd.Size = new Size(95, 36);
            this.btnAdd.Location = new Point(190, 160);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnAdd);
            this.btnAdd.Click += new EventHandler(btnAdd_Click);

            // 修改按钮
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "修改";
            this.btnUpdate.Font = new Font("Microsoft YaHei", 9.5F);
            this.btnUpdate.Size = new Size(95, 36);
            this.btnUpdate.Location = new Point(305, 160);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnUpdate);
            this.btnUpdate.Click += new EventHandler(btnUpdate_Click);

            // 删除按钮
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "删除";
            this.btnDelete.Font = new Font("Microsoft YaHei", 9.5F);
            this.btnDelete.Size = new Size(95, 36);
            this.btnDelete.Location = new Point(420, 160);
            UIStyleHelper.ApplySecondaryButtonStyle(this.btnDelete);
            this.btnDelete.Click += new EventHandler(btnDelete_Click);

            // 清空按钮
            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "清空";
            this.btnClear.Font = new Font("Microsoft YaHei", 9.5F);
            this.btnClear.Size = new Size(95, 36);
            this.btnClear.Location = new Point(535, 160);
            UIStyleHelper.ApplySecondaryButtonStyle(this.btnClear);
            this.btnClear.Click += new EventHandler(btnClear_Click);

            // 刷新按钮
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.Font = new Font("Microsoft YaHei", 9.5F);
            this.btnRefresh.Size = new Size(95, 36);
            this.btnRefresh.Location = new Point(650, 160);
            UIStyleHelper.ApplyPrimaryButtonStyle(this.btnRefresh);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            // 数据表格
            this.dgvStudent.Name = "dgvStudent";
            this.dgvStudent.Location = new Point(20, 280);
            this.dgvStudent.Size = new Size(940, 315);
            this.dgvStudent.ReadOnly = true;
            this.dgvStudent.AllowUserToAddRows = false;
            this.dgvStudent.AllowUserToDeleteRows = false;
            this.dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudent.MultiSelect = false;
            this.dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudent.RowHeadersVisible = false;
            this.dgvStudent.CellClick += new DataGridViewCellEventHandler(dgvStudent_CellClick);
            UIStyleHelper.ApplyDataGridViewStyle(this.dgvStudent);

            // 将控件添加到输入区域
            this.groupBoxInput.Controls.Add(this.lblStudentNo);
            this.groupBoxInput.Controls.Add(this.txtStudentNo);
            this.groupBoxInput.Controls.Add(this.lblStudentName);
            this.groupBoxInput.Controls.Add(this.txtStudentName);
            this.groupBoxInput.Controls.Add(this.lblGender);
            this.groupBoxInput.Controls.Add(this.cboGender);
            this.groupBoxInput.Controls.Add(this.lblAge);
            this.groupBoxInput.Controls.Add(this.txtAge);
            this.groupBoxInput.Controls.Add(this.lblClassName);
            this.groupBoxInput.Controls.Add(this.txtClassName);
            this.groupBoxInput.Controls.Add(this.lblMajor);
            this.groupBoxInput.Controls.Add(this.txtMajor);
            this.groupBoxInput.Controls.Add(this.lblPhone);
            this.groupBoxInput.Controls.Add(this.txtPhone);
            this.groupBoxInput.Controls.Add(this.lblAddress);
            this.groupBoxInput.Controls.Add(this.txtAddress);
            this.groupBoxInput.Controls.Add(this.lblHint);
            this.groupBoxInput.Controls.Add(this.btnAdd);
            this.groupBoxInput.Controls.Add(this.btnUpdate);
            this.groupBoxInput.Controls.Add(this.btnDelete);
            this.groupBoxInput.Controls.Add(this.btnClear);
            this.groupBoxInput.Controls.Add(this.btnRefresh);

            // 将控件添加到窗体
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.dgvStudent);
        }

        /// <summary>
        /// 窗体加载事件，页面打开时显示所有学生信息
        /// </summary>
        private void FrmStudent_Load(object sender, EventArgs e)
        {
            LoadAllStudents();
        }

        /// <summary>
        /// 加载全部学生数据到表格中
        /// </summary>
        private void LoadAllStudents()
        {
            try
            {
                dgvStudent.DataSource = studentDAL.GetAllStudents();
                SetDataGridViewHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载学生信息失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 根据学号和姓名执行条件查询
        /// </summary>
        private void SearchStudents()
        {
            try
            {
                string studentNo = txtStudentNo.Text.Trim();
                string studentName = txtStudentName.Text.Trim();
                DataTable dataTable;

                if (string.IsNullOrEmpty(studentNo) && string.IsNullOrEmpty(studentName))
                {
                    MessageBox.Show("请输入学号或姓名后再查询！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentNo.Focus();
                    return;
                }

                dataTable = studentDAL.SearchStudents(studentNo, studentName);
                dgvStudent.DataSource = dataTable;
                SetDataGridViewHeader();

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("未查询到符合条件的学生信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("查询学生信息失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 设置表格列标题，便于界面显示更清晰
        /// </summary>
        private void SetDataGridViewHeader()
        {
            if (dgvStudent.Columns.Count > 0)
            {
                dgvStudent.Columns["StudentId"].HeaderText = "编号";
                dgvStudent.Columns["StudentNo"].HeaderText = "学号";
                dgvStudent.Columns["StudentName"].HeaderText = "姓名";
                dgvStudent.Columns["Gender"].HeaderText = "性别";
                dgvStudent.Columns["Age"].HeaderText = "年龄";
                dgvStudent.Columns["ClassName"].HeaderText = "班级";
                dgvStudent.Columns["Major"].HeaderText = "专业";
                dgvStudent.Columns["Phone"].HeaderText = "电话";
                dgvStudent.Columns["Address"].HeaderText = "地址";
                dgvStudent.Columns["CreateTime"].HeaderText = "创建时间";
            }
        }

        /// <summary>
        /// 获取并验证输入框中的学生信息
        /// 验证成功返回学生对象，失败返回 null
        /// </summary>
        /// <returns>学生对象或 null</returns>
        private Student GetStudentFromInput()
        {
            int age;

            // 判断学号是否为空
            if (string.IsNullOrEmpty(txtStudentNo.Text.Trim()))
            {
                MessageBox.Show("请输入学号！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentNo.Focus();
                return null;
            }

            // 判断姓名是否为空
            if (string.IsNullOrEmpty(txtStudentName.Text.Trim()))
            {
                MessageBox.Show("请输入姓名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
                return null;
            }

            // 判断性别是否选择
            if (cboGender.SelectedIndex == -1)
            {
                MessageBox.Show("请选择性别！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGender.Focus();
                return null;
            }

            // 判断年龄是否为空并且是否是数字
            if (string.IsNullOrEmpty(txtAge.Text.Trim()))
            {
                MessageBox.Show("请输入年龄！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return null;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("年龄必须输入数字！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return null;
            }

            // 判断班级是否为空
            if (string.IsNullOrEmpty(txtClassName.Text.Trim()))
            {
                MessageBox.Show("请输入班级！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClassName.Focus();
                return null;
            }

            // 判断专业是否为空
            if (string.IsNullOrEmpty(txtMajor.Text.Trim()))
            {
                MessageBox.Show("请输入专业！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMajor.Focus();
                return null;
            }

            // 将输入内容封装为学生对象，方便后续调用
            Student student = new Student();
            student.StudentId = selectedStudentId;
            student.StudentNo = txtStudentNo.Text.Trim();
            student.StudentName = txtStudentName.Text.Trim();
            student.Gender = cboGender.Text;
            student.Age = age;
            student.ClassName = txtClassName.Text.Trim();
            student.Major = txtMajor.Text.Trim();
            student.Phone = txtPhone.Text.Trim();
            student.Address = txtAddress.Text.Trim();

            return student;
        }

        /// <summary>
        /// 添加按钮单击事件，向数据库插入一条学生信息
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Student student = GetStudentFromInput();
                if (student == null)
                {
                    return;
                }

                int result = studentDAL.AddStudent(student);

                if (result > 0)
                {
                    MessageBox.Show("学生信息添加成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInput();
                    LoadAllStudents();
                }
                else
                {
                    MessageBox.Show("学生信息添加失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("添加学生信息时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 修改按钮单击事件，更新当前选中的学生信息
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // 修改前必须先选择表格中的一行数据
                if (selectedStudentId == 0)
                {
                    MessageBox.Show("请先在表格中选择要修改的学生信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Student student = GetStudentFromInput();
                if (student == null)
                {
                    return;
                }

                int result = studentDAL.UpdateStudent(student);

                if (result > 0)
                {
                    MessageBox.Show("学生信息修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInput();
                    LoadAllStudents();
                }
                else
                {
                    MessageBox.Show("学生信息修改失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改学生信息时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除按钮单击事件，删除当前选中的学生信息
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // 删除前必须先选择表格中的一行数据
                if (selectedStudentId == 0)
                {
                    MessageBox.Show("请先在表格中选择要删除的学生信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialogResult = MessageBox.Show("确定要删除当前选中的学生信息吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    int result = studentDAL.DeleteStudent(selectedStudentId);

                    if (result > 0)
                    {
                        MessageBox.Show("学生信息删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInput();
                        LoadAllStudents();
                    }
                    else
                    {
                        MessageBox.Show("学生信息删除失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除学生信息时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 清空按钮单击事件，清空输入框并取消当前选中状态
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        /// <summary>
        /// 刷新按钮单击事件
        /// 清空当前查询条件并重新显示全部数据
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearInput();
            LoadAllStudents();
        }

        /// <summary>
        /// 表格单元格单击事件
        /// 点击某一行后，将该行数据回填到输入框中，便于修改或删除
        /// </summary>
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 点击表头时行号为 -1，这种情况不处理
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

            // 记录当前选中的学生编号，修改和删除时需要使用
            selectedStudentId = Convert.ToInt32(row.Cells["StudentId"].Value);

            // 将表格中的数据回填到输入框中
            txtStudentNo.Text = row.Cells["StudentNo"].Value.ToString();
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();
            cboGender.Text = row.Cells["Gender"].Value.ToString();
            txtAge.Text = row.Cells["Age"].Value.ToString();
            txtClassName.Text = row.Cells["ClassName"].Value.ToString();
            txtMajor.Text = row.Cells["Major"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }

        /// <summary>
        /// 清空输入框内容，并重置当前选中的学生编号
        /// </summary>
        private void ClearInput()
        {
            selectedStudentId = 0;
            txtStudentNo.Clear();
            txtStudentName.Clear();
            cboGender.SelectedIndex = -1;
            txtAge.Clear();
            txtClassName.Clear();
            txtMajor.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtStudentNo.Focus();
        }

        /// <summary>
        /// 在学号输入框中按下回车键时执行查询
        /// </summary>
        private void txtStudentNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchStudents();
            }
        }

        /// <summary>
        /// 在姓名输入框中按下回车键时执行查询
        /// </summary>
        private void txtStudentName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchStudents();
            }
        }
    }
}
