// 文件用途：界面样式帮助类，统一窗体、按钮、输入框和表格的显示风格

using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem.Forms
{
    /// <summary>
    /// 界面样式帮助类
    /// </summary>
    public static class UIStyleHelper
    {
        public static readonly Color FormBackColor = Color.FromArgb(245, 248, 252);     // 窗体浅蓝白背景色
        public static readonly Color PanelBackColor = Color.White;                       // 白色面板背景
        public static readonly Color PrimaryColor = Color.FromArgb(52, 122, 226);        // 主按钮蓝色
        public static readonly Color SecondaryColor = Color.FromArgb(108, 117, 125);     // 次按钮灰蓝色
        public static readonly Color BorderColor = Color.FromArgb(220, 226, 235);        // 边框颜色
        public static readonly Color TextColor = Color.FromArgb(51, 51, 51);             // 主文字颜色

        /// <summary>
        /// 统一设置窗体背景色
        /// </summary>
        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = FormBackColor;
        }

        /// <summary>
        /// 统一设置主按钮样式
        /// </summary>
        public static void ApplyPrimaryButtonStyle(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = PrimaryColor;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// 统一设置次按钮样式
        /// </summary>
        public static void ApplySecondaryButtonStyle(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = SecondaryColor;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// 统一设置输入框样式
        /// </summary>
        public static void ApplyTextBoxStyle(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = TextColor;
        }

        /// <summary>
        /// 统一设置下拉框样式
        /// </summary>
        public static void ApplyComboBoxStyle(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = TextColor;
        }

        /// <summary>
        /// 统一设置标题标签样式
        /// </summary>
        public static void ApplyTitleLabelStyle(Label label)
        {
            label.ForeColor = PrimaryColor;
        }

        /// <summary>
        /// 统一设置表格样式
        /// </summary>
        public static void ApplyDataGridViewStyle(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 252);
            dgv.DefaultCellStyle.SelectionForeColor = TextColor;
            dgv.DefaultCellStyle.Font = new Font("Microsoft YaHei", 9F);
            dgv.GridColor = BorderColor;
            dgv.RowTemplate.Height = 28;
        }
    }
}

