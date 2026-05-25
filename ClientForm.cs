using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class ClientForm : Form
    {
        private readonly AppCore.User currentUser;

        public ClientForm(AppCore.User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadData();
            if (currentUser.Role == "Master")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            foreach (var c in AppCore.Clients.GetAll())
                dgv.Rows.Add(c.Id, c.FullName, c.Phone, c.Email, c.Gender, c.Birthday?.ToShortDateString() ?? "", c.Notes);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new Form()
            {
                Text = "Добавить клиента",
                Size = new Size(450, 360),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width };
            var txtPhone = new TextBox() { Location = new Point(left, y += step), Width = width };
            var txtEmail = new TextBox() { Location = new Point(left, y += step), Width = width };
            var cmbGender = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new[] { "Мужской", "Женский" });
            cmbGender.SelectedIndex = 0;
            var dtpBirthday = new DateTimePicker() { Location = new Point(left, y += step), Width = width, Value = DateTime.Today.AddYears(-25), ShowCheckBox = true, Checked = false };
            var txtNotes = new TextBox() { Location = new Point(left, y += step), Width = width, Multiline = true, Height = 50 };

            dlg.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Телефон:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(txtPhone);
            dlg.Controls.Add(new Label() { Text = "Email:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(txtEmail);
            dlg.Controls.Add(new Label() { Text = "Пол:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(cmbGender);
            dlg.Controls.Add(new Label() { Text = "Дата рожд.:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(dtpBirthday);
            dlg.Controls.Add(new Label() { Text = "Заметки:", Location = new Point(20, 25 + step * 5) });
            dlg.Controls.Add(txtNotes);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text)) throw new Exception("ФИО и телефон обязательны.");
                    DateTime? bd = dtpBirthday.Checked ? dtpBirthday.Value : null;
                    AppCore.Clients.Add(txtName.Text.Trim(), txtPhone.Text.Trim(), txtEmail.Text.Trim(), cmbGender.Text, bd, txtNotes.Text);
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
            var obj = AppCore.Clients.GetAll().Find(c => c.Id == id);
            if (obj == null) return;

            using var dlg = new Form()
            {
                Text = "Редактировать клиента",
                Size = new Size(450, 360),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width, Text = obj.FullName };
            var txtPhone = new TextBox() { Location = new Point(left, y += step), Width = width, Text = obj.Phone };
            var txtEmail = new TextBox() { Location = new Point(left, y += step), Width = width, Text = obj.Email };
            var cmbGender = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new[] { "Мужской", "Женский" });
            cmbGender.SelectedItem = obj.Gender;
            var dtpBirthday = new DateTimePicker() { Location = new Point(left, y += step), Width = width, Value = obj.Birthday ?? DateTime.Today, ShowCheckBox = true, Checked = obj.Birthday.HasValue };
            var txtNotes = new TextBox() { Location = new Point(left, y += step), Width = width, Multiline = true, Height = 50, Text = obj.Notes };

            dlg.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Телефон:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(txtPhone);
            dlg.Controls.Add(new Label() { Text = "Email:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(txtEmail);
            dlg.Controls.Add(new Label() { Text = "Пол:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(cmbGender);
            dlg.Controls.Add(new Label() { Text = "Дата рожд.:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(dtpBirthday);
            dlg.Controls.Add(new Label() { Text = "Заметки:", Location = new Point(20, 25 + step * 5) });
            dlg.Controls.Add(txtNotes);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    DateTime? bd = dtpBirthday.Checked ? dtpBirthday.Value : null;
                    AppCore.Clients.Update(id, txtName.Text.Trim(), txtPhone.Text.Trim(), txtEmail.Text.Trim(), cmbGender.Text, bd, txtNotes.Text);
                    dlg.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            dlg.Controls.Add(btnSave);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { AppCore.Clients.Delete(id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}