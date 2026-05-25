using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class ServiceForm : Form
    {
        private readonly AppCore.User currentUser;

        public ServiceForm(AppCore.User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadData();
            if (currentUser.Role == "Reception")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            foreach (var s in AppCore.Services.GetAll())
                dgv.Rows.Add(s.Id, s.Name, s.Category, s.Price.ToString("N2"), s.DurationMin + " мин", s.IsActive ? "Да" : "Нет");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new Form()
            {
                Text = "Добавить услугу",
                Size = new Size(450, 350),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width };
            var cmbCat = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCat.Items.AddRange(new[] { "Стрижка", "Окрашивание", "Укладка", "Уход", "Бритьё", "Прочее" });
            cmbCat.SelectedIndex = 0;
            var numPrice = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 99999, DecimalPlaces = 2 };
            var numDur = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 480, Value = 30 };
            var txtDesc = new TextBox() { Location = new Point(left, y += step), Width = width, Multiline = true, Height = 50 };

            dlg.Controls.Add(new Label() { Text = "Название:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Категория:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(cmbCat);
            dlg.Controls.Add(new Label() { Text = "Цена:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(numPrice);
            dlg.Controls.Add(new Label() { Text = "Длит-ть (мин):", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(numDur);
            dlg.Controls.Add(new Label() { Text = "Описание:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(txtDesc);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text)) throw new Exception("Введите название услуги.");
                    AppCore.Services.Add(txtName.Text.Trim(), cmbCat.Text, numPrice.Value, (int)numDur.Value, txtDesc.Text);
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
            var obj = AppCore.Services.GetAll().Find(s => s.Id == id);
            if (obj == null) return;

            using var dlg = new Form()
            {
                Text = "Редактировать услугу",
                Size = new Size(450, 400),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 130, width = 280, y = 20, step = 38;

            var txtName = new TextBox() { Location = new Point(left, y), Width = width, Text = obj.Name };
            var cmbCat = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCat.Items.AddRange(new[] { "Стрижка", "Окрашивание", "Укладка", "Уход", "Бритьё", "Прочее" });
            cmbCat.SelectedItem = obj.Category;
            var numPrice = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 99999, DecimalPlaces = 2, Value = obj.Price };
            var numDur = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 480, Value = obj.DurationMin };
            var txtDesc = new TextBox() { Location = new Point(left, y += step), Width = width, Multiline = true, Height = 50, Text = obj.Description };
            var chkActive = new CheckBox() { Location = new Point(left, y += step + 10), Width = 200, Text = "Активна", Checked = obj.IsActive };

            dlg.Controls.Add(new Label() { Text = "Название:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(txtName);
            dlg.Controls.Add(new Label() { Text = "Категория:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(cmbCat);
            dlg.Controls.Add(new Label() { Text = "Цена:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(numPrice);
            dlg.Controls.Add(new Label() { Text = "Длит-ть (мин):", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(numDur);
            dlg.Controls.Add(new Label() { Text = "Описание:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(txtDesc);
            dlg.Controls.Add(chkActive);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 20), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try { AppCore.Services.Update(id, txtName.Text.Trim(), cmbCat.Text, numPrice.Value, (int)numDur.Value, txtDesc.Text, chkActive.Checked); dlg.DialogResult = DialogResult.OK; }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            dlg.Controls.Add(btnSave);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("Удалить услугу?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { AppCore.Services.Delete(id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}