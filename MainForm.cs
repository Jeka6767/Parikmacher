using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class MainForm : Form
    {
        private readonly AppCore.User currentUser;

        public MainForm(AppCore.User user)
        {
            currentUser = user;
            InitializeComponent();
            this.Text = $"Парикмахерская — {user.FullName} ({user.Role})";
            ApplyRoleRestrictions();
        }

        private void ApplyRoleRestrictions()
        {
            if (currentUser.Role == "Reception")
            {
                btnServices.Visible = false;
                btnEmployees.Visible = false;
            }
            if (currentUser.Role != "Admin")
                btnAdmin.Visible = false;
        }

        private void btnServices_Click(object sender, EventArgs e) { using var f = new ServiceForm(currentUser); f.ShowDialog(); }
        private void btnClients_Click(object sender, EventArgs e) { using var f = new ClientForm(currentUser); f.ShowDialog(); }
        private void btnEmployees_Click(object sender, EventArgs e) { using var f = new EmployeeForm(currentUser); f.ShowDialog(); }
        private void btnCash_Click(object sender, EventArgs e) { using var f = new CashForm(currentUser); f.ShowDialog(); }
        private void btnAdmin_Click(object sender, EventArgs e) { using var f = new AdminForm(); f.ShowDialog(); }
    }
}