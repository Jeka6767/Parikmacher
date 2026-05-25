using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            foreach (var u in AppCore.Users.GetAll())
                dgv.Rows.Add(u.Id, u.Login, u.FullName, u.Phone, u.Role, u.IsActive ? "Да" : "Нет");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new Form()
            {
                Text = "Добавить пользователя",
                Size = new Size(450, 330),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtLogin = new TextBox() { Location = new Point(left, y), Width = width };
            var txtPassword = new TextBox() { Location = new Point(left, y += step), Width = width, PasswordChar = '*' };
            var txtName = new TextBox() { Location = new Point(left, y += step), Width = width };
            var txtPhone = new TextBox() { Location = new Point(left, y += step), Width = width };
            var cmbRole = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "Master", "Reception" });
            cmbRole.SelectedIndex = 1;

            dlg.Controls.Add(new Label() { Text = "Логин:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtLogin);
            dlg.Controls.Add(new Label() { Text = "Пароль:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(txtPassword);
            dlg.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Телефон:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(txtPhone);
            dlg.Controls.Add(new Label() { Text = "Роль:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(cmbRole);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtName.Text))
                        throw new Exception("Логин, пароль и ФИО обязательны.");
                    AppCore.Users.Add(txtLogin.Text.Trim(), txtPassword.Text, txtName.Text.Trim(), txtPhone.Text.Trim(), cmbRole.Text);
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
            string login = dgv.CurrentRow.Cells[1].Value?.ToString() ?? "";
            if (MessageBox.Show($"Удалить пользователя {login}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { AppCore.Users.Delete(id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}