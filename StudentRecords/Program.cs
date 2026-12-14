using System;
using System.Windows.Forms;

namespace StudentRecords
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // любая ошибка показывается понятным окном, программа не закрывается
            Application.ThreadException += (s, e) => Ui.Warn("Ошибка: " + e.Exception.Message);
            Db.Create();

            // После кнопки «Выйти» снова показываем окно входа
            while (true)
            {
                var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK) return;

                var main = new MainForm(login.Role);
                Application.Run(main);
                if (!main.LoggedOut) return;
            }
        }
    }
}
