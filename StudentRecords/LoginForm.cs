using System.Windows.Forms;

namespace StudentRecords
{
    class LoginForm : Form
    {
        public string Role;

        public LoginForm()
        {
            Ui.Setup(this, "Вход", 340, 240);
            var login = Ui.Input(this, "Логин", 40, 20, 260);
            var password = Ui.Input(this, "Пароль", 40, 90, 260);
            password.UseSystemPasswordChar = true;
            var enter = Ui.Button(this, "Войти", 40, 170, 260);
            AcceptButton = enter; // вход по клавише Enter

            enter.Click += (s, e) =>
            {
                var user = Db.Query("SELECT Role FROM Users WHERE Login = @p0 AND Password = @p1",
                    login.Text.Trim(), password.Text);
                if (user.Rows.Count == 0) { Ui.Warn("Неверный логин или пароль."); return; }

                Role = (string)user.Rows[0]["Role"];
                DialogResult = DialogResult.OK;
            };
        }
    }
}
