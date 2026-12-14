using System;
using System.Windows.Forms;

namespace StudentRecords
{
    // Добавление и изменение пользователей (только для декана)
    class UsersForm : Form
    {
        readonly DataGridView grid;
        readonly TextBox login, password;
        readonly ComboBox role = new ComboBox();
        int selectedId; // 0 - никто не выбран

        public UsersForm()
        {
            Ui.Setup(this, "Пользователи", 600, 420);

            grid = Ui.Grid(this, 20, 20, 560, 220);

            login = Ui.Input(this, "Логин", 20, 260, 170);
            password = Ui.Input(this, "Пароль", 205, 260, 170);
            Ui.Label(this, "Роль", 390, 260);
            role.SetBounds(390, 285, 190, 30);
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.Items.AddRange(new object[] { Roles.Dean, Roles.Deputy, Roles.Staff });
            role.SelectedIndex = 2;
            Controls.Add(role);

            Ui.Button(this, "Добавить нового", 20, 350, 270).Click += (s, e) => Save(0);
            Ui.Button(this, "Сохранить изменения", 310, 350, 270).Click += (s, e) =>
            {
                if (selectedId == 0) Ui.Warn("Сначала нажмите на пользователя в таблице.");
                else Save(selectedId);
            };

            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var cells = grid.Rows[e.RowIndex].Cells;
                selectedId = Convert.ToInt32(cells["Id"].Value);
                login.Text = (string)cells["Логин"].Value;
                password.Text = (string)cells["Пароль"].Value;
                role.Text = (string)cells["Роль"].Value;
            };

            Load += (s, e) => Fill();
        }

        void Fill()
        {
            grid.DataSource = Db.Query(
                "SELECT Id, Login AS Логин, Password AS Пароль, Role AS Роль FROM Users");
            grid.Columns["Id"].Visible = false;
            grid.Columns["Пароль"].Visible = false;
            grid.ClearSelection();
            selectedId = 0;
        }

        // id = 0: новый пользователь, иначе изменение
        void Save(int id)
        {
            string name = login.Text.Trim();
            if (name == "" || password.Text == "") { Ui.Warn("Заполните логин и пароль."); return; }

            if (Db.Query("SELECT Id FROM Users WHERE Login = @p0 AND Id <> @p1", name, id).Rows.Count > 0)
            { Ui.Warn("Такой логин уже есть."); return; }

            // В программе всегда должен оставаться хотя бы один декан
            if (id != 0 && role.Text != Roles.Dean &&
                Db.Query("SELECT Id FROM Users WHERE Role = @p0 AND Id <> @p1", Roles.Dean, id).Rows.Count == 0)
            { Ui.Warn("Это единственный декан, его роль менять нельзя."); return; }

            if (id == 0)
                Db.Run("INSERT INTO Users (Login, Password, Role) VALUES (@p0, @p1, @p2)",
                    name, password.Text, role.Text);
            else
                Db.Run("UPDATE Users SET Login = @p0, Password = @p1, Role = @p2 WHERE Id = @p3",
                    name, password.Text, role.Text, id);

            login.Clear();
            password.Clear();
            Fill();
        }
    }
}
