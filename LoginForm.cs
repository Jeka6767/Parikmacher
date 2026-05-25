using System;
using System.Drawing;
using System.Windows.Forms;

namespace parik
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = AppCore.Auth.Login(txtLogin.Text.Trim(), txtPassword.Text);
                Hide();
                var main = new MainForm(user);
                main.FormClosed += (_, _) => Close();
                main.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}