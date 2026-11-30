using System;
using System.Windows.Forms;

namespace Voting
{
    public partial class LoginForm : Form
    {
        public User CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPass.Text;
            if (login.Length == 0 || pass.Length == 0)
            {
                Ui.Warn("Введите логин и пароль.");
                return;
            }

            try
            {
                User u = Db.Authenticate(login, pass);
                if (u == null)
                {
                    Ui.Error("Неверный логин или пароль.");
                    txtPass.SelectAll();
                    txtPass.Focus();
                    return;
                }
                CurrentUser = u;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Error("Ошибка доступа к базе данных:\n" + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm f = new RegisterForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    txtLogin.Text = f.RegisteredLogin;
                    txtPass.Clear();
                    txtPass.Focus();
                    Ui.Info("Регистрация выполнена. Теперь войдите, используя свои логин и пароль.");
                }
            }
        }
    }
}
