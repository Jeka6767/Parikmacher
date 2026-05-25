using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    partial class EmployeeForm
    {
        private DataGridView dgv = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!;

        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.Text = "Сотрудники";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.dgv.Location = new Point(10, 10);
            this.dgv.Size = new Size(810, 360);
            this.dgv.Columns.Add("Id", "ID");
            this.dgv.Columns.Add("FullName", "ФИО");
            this.dgv.Columns.Add("Phone", "Телефон");
            this.dgv.Columns.Add("Position", "Должность");
            this.dgv.Columns.Add("HireDate", "Дата найма");
            this.dgv.Columns.Add("Commission", "Комиссия");
            this.dgv.Columns.Add("Active", "Активен");
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = Color.White;
            this.dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgv.EnableHeadersVisualStyles = false;

            this.btnAdd.Text = "Добавить"; this.btnAdd.Location = new Point(10, 380); this.btnAdd.Size = new Size(100, 30); this.btnAdd.BackColor = Color.FromArgb(40, 167, 69); this.btnAdd.ForeColor = Color.White; this.btnAdd.FlatStyle = FlatStyle.Flat; this.btnAdd.FlatAppearance.BorderSize = 0; this.btnAdd.Cursor = Cursors.Hand; this.btnAdd.Click += btnAdd_Click;
            this.btnEdit.Text = "Изменить"; this.btnEdit.Location = new Point(120, 380); this.btnEdit.Size = new Size(100, 30); this.btnEdit.BackColor = Color.FromArgb(255, 193, 7); this.btnEdit.ForeColor = Color.Black; this.btnEdit.FlatStyle = FlatStyle.Flat; this.btnEdit.FlatAppearance.BorderSize = 0; this.btnEdit.Cursor = Cursors.Hand; this.btnEdit.Click += btnEdit_Click;
            this.btnDelete.Text = "Удалить"; this.btnDelete.Location = new Point(230, 380); this.btnDelete.Size = new Size(100, 30); this.btnDelete.BackColor = Color.FromArgb(220, 53, 69); this.btnDelete.ForeColor = Color.White; this.btnDelete.FlatStyle = FlatStyle.Flat; this.btnDelete.FlatAppearance.BorderSize = 0; this.btnDelete.Cursor = Cursors.Hand; this.btnDelete.Click += btnDelete_Click;

            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }
    }
}