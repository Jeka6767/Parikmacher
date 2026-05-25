using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace parik
{
    public partial class CashForm : Form
    {
        private readonly AppCore.User currentUser;

        public CashForm(AppCore.User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadData();
            if (currentUser.Role == "Master")
            {
                btnDelete.Visible = false;
            }
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            var entries = AppCore.Cash.GetAll();
            var clients = AppCore.Clients.GetAll();
            var employees = AppCore.Employees.GetAll();
            var services = AppCore.Services.GetAll();

            foreach (var e in entries)
            {
                string client = clients.FirstOrDefault(c => c.Id == e.ClientId)?.FullName ?? "";
                string employee = employees.FirstOrDefault(x => x.Id == e.EmployeeId)?.FullName ?? "";
                string service = services.FirstOrDefault(s => s.Id == e.ServiceId)?.Name ?? "";
                dgv.Rows.Add(e.Id, e.VisitDate.ToString("dd.MM.yyyy HH:mm"), client, employee, service, e.Price.ToString("N2"), e.Discount.ToString("N2"), e.Total.ToString("N2"), e.PaymentMethod, e.Status, e.Notes);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new Form()
            {
                Text = "Добавить запись в кассовый журнал",
                Size = new Size(500, 450),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.WhiteSmoke,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            int left = 150, width = 310, y = 20, step = 38;

            var cmbClient = new ComboBox() { Location = new Point(left, y), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbClient.DataSource = AppCore.Clients.GetAll();
            cmbClient.DisplayMember = "FullName";

            var cmbEmployee = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEmployee.DataSource = AppCore.Employees.GetAll();
            cmbEmployee.DisplayMember = "FullName";

            var cmbService = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            var services = AppCore.Services.GetAll();
            cmbService.DataSource = services;
            cmbService.DisplayMember = "Name";

            var numPrice = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 99999, DecimalPlaces = 2 };
            var numDiscount = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 99999, DecimalPlaces = 2 };
            var numTotal = new NumericUpDown() { Location = new Point(left, y += step), Width = width, Maximum = 99999, DecimalPlaces = 2 };
            var cmbPay = new ComboBox() { Location = new Point(left, y += step), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPay.Items.AddRange(new[] { "Наличные", "Карта", "Перевод" });
            cmbPay.SelectedIndex = 0;
            var dtpDate = new DateTimePicker() { Location = new Point(left, y += step), Width = width, Value = DateTime.Now, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };
            var txtNotes = new TextBox() { Location = new Point(left, y += step), Width = width };

            cmbService.SelectedIndexChanged += (s, ev) =>
            {
                if (cmbService.SelectedItem is AppCore.Service svc) numPrice.Value = svc.Price;
            };
            numPrice.ValueChanged += (s, ev) => numTotal.Value = numPrice.Value - numDiscount.Value;
            numDiscount.ValueChanged += (s, ev) => numTotal.Value = numPrice.Value - numDiscount.Value;
            if (cmbService.SelectedItem is AppCore.Service svc2) numPrice.Value = svc2.Price;

            dlg.Controls.Add(new Label() { Text = "Клиент:", Location = new Point(20, 25), AutoSize = true });
            dlg.Controls.Add(cmbClient);
            dlg.Controls.Add(new Label() { Text = "Сотрудник:", Location = new Point(20, 25 + step) });
            dlg.Controls.Add(cmbEmployee);
            dlg.Controls.Add(new Label() { Text = "Услуга:", Location = new Point(20, 25 + step * 2) });
            dlg.Controls.Add(cmbService);
            dlg.Controls.Add(new Label() { Text = "Цена:", Location = new Point(20, 25 + step * 3) });
            dlg.Controls.Add(numPrice);
            dlg.Controls.Add(new Label() { Text = "Скидка:", Location = new Point(20, 25 + step * 4) });
            dlg.Controls.Add(numDiscount);
            dlg.Controls.Add(new Label() { Text = "Итого:", Location = new Point(20, 25 + step * 5) });
            dlg.Controls.Add(numTotal);
            dlg.Controls.Add(new Label() { Text = "Оплата:", Location = new Point(20, 25 + step * 6) });
            dlg.Controls.Add(cmbPay);
            dlg.Controls.Add(new Label() { Text = "Дата:", Location = new Point(20, 25 + step * 7) });
            dlg.Controls.Add(dtpDate);
            dlg.Controls.Add(new Label() { Text = "Заметки:", Location = new Point(20, 25 + step * 8) });
            dlg.Controls.Add(txtNotes);

            var btnSave = new Button() { Text = "Сохранить", Location = new Point(left, y + step + 10), Width = 120, Height = 32, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (cmbClient.SelectedItem is AppCore.Client cl && cmbEmployee.SelectedItem is AppCore.Employee emp && cmbService.SelectedItem is AppCore.Service svc)
                        AppCore.Cash.Add(cl.Id, emp.Id, svc.Id, dtpDate.Value, numPrice.Value, numDiscount.Value, numTotal.Value, cmbPay.Text, "Выполнен", txtNotes.Text);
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
            if (MessageBox.Show("Удалить запись из кассового журнала?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { AppCore.Cash.Delete(id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}