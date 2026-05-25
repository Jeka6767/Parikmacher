using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    partial class MainForm
    {
        private Button btnServices, btnClients, btnEmployees, btnCash, btnAdmin;
        private Label lblUser;

        private void InitializeComponent()
        {
            this.btnServices = new Button();
            this.btnClients = new Button();
            this.btnEmployees = new Button();
            this.btnCash = new Button();
            this.btnAdmin = new Button();
            this.lblUser = new Label();
            this.SuspendLayout();

            this.Text = "Парикмахерская";
            this.Size = new Size(520, 370);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel topPanel = new Panel() { Dock = DockStyle.Top, Height = 40, BackColor = Color.FromArgb(40, 167, 69) };
            this.lblUser.ForeColor = Color.White;
            this.lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblUser.Location = new Point(10, 10);
            this.lblUser.AutoSize = true;
            topPanel.Controls.Add(this.lblUser);

            Button[] btns = { btnServices, btnClients, btnEmployees, btnCash, btnAdmin };
            string[] texts = { "Прайс-лист услуг", "Клиенты", "Сотрудники", "Кассовый журнал", "Админ-панель" };
            Color[] colors = { Color.FromArgb(40, 167, 69), Color.FromArgb(33, 136, 56), Color.FromArgb(72, 199, 142), Color.FromArgb(255, 193, 7), Color.FromArgb(108, 117, 125) };
            EventHandler[] handlers = { btnServices_Click, btnClients_Click, btnEmployees_Click, btnCash_Click, btnAdmin_Click };

            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].Text = texts[i];
                btns[i].Location = new Point(50, 60 + i * 50);
                btns[i].Size = new Size(400, 40);
                btns[i].BackColor = colors[i];
                btns[i].ForeColor = i == 3 ? Color.Black : Color.White;
                btns[i].FlatStyle = FlatStyle.Flat;
                btns[i].FlatAppearance.BorderSize = 0;
                btns[i].Cursor = Cursors.Hand;
                btns[i].Click += handlers[i];
                this.Controls.Add(btns[i]);
            }

            this.Controls.Add(topPanel);
            this.ResumeLayout(false);
        }
    }
}