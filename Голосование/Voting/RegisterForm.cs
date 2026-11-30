using System;
using System.Windows.Forms;

namespace Voting
{
    public partial class RegisterForm : Form
    {
        public string RegisteredLogin { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPass.Text;

            if (login.Length < 3) { Ui.Warn("Логин должен быть не короче 3 символов."); txtLogin.Focus(); return; }
            if (name.Length == 0) { Ui.Warn("Введите имя."); txtName.Focus(); return; }
            if (pass.Length < 3) { Ui.Warn("Пароль должен быть не короче 3 символов."); txtPass.Focus(); return; }
            if (pass != txtPass2.Text) { Ui.Warn("Пароли не совпадают."); txtPass2.Focus(); return; }

            try
            {
                string err = Db.Register(login, pass, name, email);
                if (err != null)
                {
                    Ui.Warn(err);
                    txtLogin.Focus();
                    return;
                }
                RegisteredLogin = login;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Error("Не удалось зарегистрировать пользователя:\n" + ex.Message);
            }
        }
    }
}
