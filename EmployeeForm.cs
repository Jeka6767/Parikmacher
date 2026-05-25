using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class EmployeeForm : Form
    {
        private readonly AppCore.User currentUser;

        public EmployeeForm(AppCore.User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadData();
            if (currentUser.Role != "Admin")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            foreach (var e in AppCore.Employees.GetAll())
                dgv.Rows.Add(e.Id, e.FullName, e.Phone, e.Position, e.HireDate.ToShortDateString(), e.CommissionPercent + "%", e.IsActive ? "Да" : "Нет");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new Form()
            {
                Text = "Добавить сотрудника",
                Size = new Size(450, 310),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width };
            var txtPhone = new TextBox() { Location = new Point(left, y += step), Width = width };
            var txtPos = new TextBox() { Location = new Point(left, y += step), Width = width, Text = "Парикмахер" };
            var dtpHire = new DateTimePicker() { Location = new Point(left, y += step), Width = width, Value = DateTime.Today };
            var numComm = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 100, DecimalPlaces = 1, Value = 30 };

            dlg.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Телефон:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(txtPhone);
            dlg.Controls.Add(new Label() { Text = "Должность:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(txtPos);
            dlg.Controls.Add(new Label() { Text = "Дата найма:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(dtpHire);
            dlg.Controls.Add(new Label() { Text = "Комиссия %:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(numComm);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text)) throw new Exception("Введите ФИО сотрудника.");
                    AppCore.Employees.Add(txtName.Text.Trim(), txtPhone.Text.Trim(), txtPos.Text.Trim(), dtpHire.Value, numComm.Value);
                    dlg.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            dlg.Controls.Add(btnSave);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            var obj = AppCore.Employees.GetAll().Find(x => x.Id == id);
            if (obj == null) return;

            using var dlg = new Form()
            {
                Text = "Редактировать сотрудника",
                Size = new Size(450, 350),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width, Text = obj.FullName };
            var txtPhone = new TextBox() { Location = new Point(left, y += step), Width = width, Text = obj.Phone };
            var txtPos = new TextBox() { Location = new Point(left, y += step), Width = width, Text = obj.Position };
            var dtpHire = new DateTimePicker() { Location = new Point(left, y += step), Width = width, Value = obj.HireDate };
            var numComm = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 100, DecimalPlaces = 1, Value = obj.CommissionPercent };
            var chkActive = new CheckBox() { Location = new Point(left, y += step + 10), Width = 200, Text = "Активен", Checked = obj.IsActive };

            dlg.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Телефон:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(txtPhone);
            dlg.Controls.Add(new Label() { Text = "Должность:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(txtPos);
            dlg.Controls.Add(new Label() { Text = "Дата найма:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(dtpHire);
            dlg.Controls.Add(new Label() { Text = "Комиссия %:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(numComm);
            dlg.Controls.Add(chkActive);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 20), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try { AppCore.Employees.Update(id, txtName.Text.Trim(), txtPhone.Text.Trim(), txtPos.Text.Trim(), dtpHire.Value, numComm.Value, chkActive.Checked); dlg.DialogResult = DialogResult.OK; }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            dlg.Controls.Add(btnSave);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { AppCore.Employees.Delete(id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}