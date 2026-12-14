using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentRecords
{
    class MainForm : Form
    {
        public bool LoggedOut;
        int top = 90;

        public MainForm(string role)
        {
            Ui.Setup(this, "Учет успеваемости студентов", 440, 490);

            Controls.Add(new Label { Text = "Учет успеваемости\n" + role, Dock = DockStyle.Top,
                Height = 70, BackColor = Ui.Dark, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter });

            AddButton("Студенты", () => new StudentsForm(role).ShowDialog());
            AddButton("Оценки", () => new GradesForm(role).ShowDialog());
            AddButton("Отчёты", () => new ReportsForm().ShowDialog());
            if (role != Roles.Staff) AddButton("Группы и дисциплины", () => new CatalogForm().ShowDialog());
            if (role == Roles.Dean) AddButton("Пользователи", () => new UsersForm().ShowDialog());
            if (role != Roles.Staff)
                AddButton("Резервная копия", () => MessageBox.Show("Копия сохранена:\n" + Db.Backup()));
            AddButton("Выйти из учётной записи", () => { LoggedOut = true; Close(); });
        }

        void AddButton(string text, Action action)
        {
            Ui.Button(this, text, 70, top, 300).Click += (s, e) => action();
            top += 55;
        }
    }
}
