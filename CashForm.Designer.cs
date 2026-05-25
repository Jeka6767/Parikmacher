using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    partial class CashForm
    {
        private DataGridView dgv = null!;
        private Button btnAdd = null!, btnDelete = null!;

        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnAdd = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.Text = "Кассовый журнал";
            this.Size = new Size(1100, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.dgv.Location = new Point(10, 10);
            this.dgv.Size = new Size(1060, 360);
            this.dgv.Columns.Add("Id", "ID");
            this.dgv.Columns.Add("Date", "Дата");
            this.dgv.Columns.Add("Client", "Клиент");
            this.dgv.Columns.Add("Employee", "Сотрудник");
            this.dgv.Columns.Add("Service", "Услуга");
            this.dgv.Columns.Add("Price", "Цена");
            this.dgv.Columns.Add("Discount", "Скидка");
            this.dgv.Columns.Add("Total", "Итого");
            this.dgv.Columns.Add("Payment", "Оплата");
            this.dgv.Columns.Add("Status", "Статус");
            this.dgv.Columns.Add("Notes", "Заметки");
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = Color.White;
            this.dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgv.EnableHeadersVisualStyles = false;

            this.btnAdd.Text = "Добавить запись"; this.btnAdd.Location = new Point(10, 380); this.btnAdd.Size = new Size(140, 30); this.btnAdd.BackColor = Color.FromArgb(40, 167, 69); this.btnAdd.ForeColor = Color.White; this.btnAdd.FlatStyle = FlatStyle.Flat; this.btnAdd.FlatAppearance.BorderSize = 0; this.btnAdd.Cursor = Cursors.Hand; this.btnAdd.Click += btnAdd_Click;
            this.btnDelete.Text = "Удалить"; this.btnDelete.Location = new Point(160, 380); this.btnDelete.Size = new Size(100, 30); this.btnDelete.BackColor = Color.FromArgb(220, 53, 69); this.btnDelete.ForeColor = Color.White; this.btnDelete.FlatStyle = FlatStyle.Flat; this.btnDelete.FlatAppearance.BorderSize = 0; this.btnDelete.Cursor = Cursors.Hand; this.btnDelete.Click += btnDelete_Click;

            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }
    }
}