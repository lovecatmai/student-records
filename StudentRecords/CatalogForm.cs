using System;
using System.Windows.Forms;

namespace StudentRecords
{
    // Группы и дисциплины (декан и заместитель)
    class CatalogForm : Form
    {
        int groupId, disciplineId; // 0 - ничего не выбрано

        public CatalogForm()
        {
            Ui.Setup(this, "Группы и дисциплины", 720, 520);
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var groups = new TabPage("Группы") { BackColor = BackColor };
            var disciplines = new TabPage("Дисциплины") { BackColor = BackColor };
            tabs.TabPages.Add(groups);
            tabs.TabPages.Add(disciplines);
            Controls.Add(tabs);

            BuildGroups(groups);
            BuildDisciplines(disciplines);
        }

        void BuildGroups(Control page)
        {
            var grid = Ui.Grid(page, 20, 15, 670, 300);
            var name = Ui.Input(page, "Название группы", 20, 325, 300);

            Action fill = () =>
            {
                grid.DataSource = Db.Query("SELECT Id, Name AS Группа FROM StudyGroups ORDER BY Name");
                grid.Columns["Id"].Visible = false;
                grid.ClearSelection();
                groupId = 0;
                name.Clear();
            };
            Action<int> save = id =>
            {
                string text = name.Text.Trim();
                if (text == "") { Ui.Warn("Введите название."); return; }
                if (Db.Query("SELECT Id FROM StudyGroups WHERE Name = @p0 AND Id <> @p1",
                        text, id).Rows.Count > 0) { Ui.Warn("Такая группа уже есть."); return; }
                if (id == 0) Db.Run("INSERT INTO StudyGroups (Name) VALUES (@p0)", text);
                else Db.Run("UPDATE StudyGroups SET Name = @p0 WHERE Id = @p1", text, id);
                fill();
            };

            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                groupId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value);
                name.Text = (string)grid.Rows[e.RowIndex].Cells["Группа"].Value;
            };
            Ui.Button(page, "Добавить", 20, 415, 210).Click += (s, e) => save(0);
            Ui.Button(page, "Сохранить", 250, 415, 210).Click += (s, e) =>
            {
                if (groupId == 0) Ui.Warn("Выберите группу в таблице."); else save(groupId);
            };
            Ui.Button(page, "Удалить", 480, 415, 210).Click += (s, e) =>
            {
                if (groupId == 0) Ui.Warn("Выберите группу в таблице.");
                else if (Db.Query("SELECT Id FROM Students WHERE GroupId = @p0", groupId).Rows.Count > 0)
                    Ui.Warn("В группе есть студенты, удалить её нельзя.");
                else if (Ui.Confirm("Удалить группу?"))
                { Db.Run("DELETE FROM StudyGroups WHERE Id = @p0", groupId); fill(); }
            };
            Load += (s, e) => fill();
        }

        void BuildDisciplines(Control page)
        {
            var grid = Ui.Grid(page, 20, 15, 670, 300);
            var name = Ui.Input(page, "Название", 20, 325, 270);
            var hours = Ui.Number(page, "Часы", 305, 325, 1, 1000, 72);
            var semester = Ui.Number(page, "Семестр", 430, 325, 1, 12, 1);
            var form = Ui.Combo(page, "Контроль", 560, 325, 130);
            form.Items.AddRange(new object[] { "Экзамен", "Зачёт" });
            form.SelectedIndex = 0;

            Action fill = () =>
            {
                grid.DataSource = Db.Query(@"SELECT Id, Name AS Дисциплина, Hours AS Часы,
                    Semester AS Семестр, ControlForm AS Контроль
                    FROM Disciplines ORDER BY Semester, Name");
                grid.Columns["Id"].Visible = false;
                grid.ClearSelection();
                disciplineId = 0;
                name.Clear();
            };
            Action<int> save = id =>
            {
                string text = name.Text.Trim();
                if (text == "") { Ui.Warn("Введите название."); return; }
                if (id == 0)
                    Db.Run(@"INSERT INTO Disciplines (Name, Hours, Semester, ControlForm)
                        VALUES (@p0, @p1, @p2, @p3)",
                        text, (int)hours.Value, (int)semester.Value, form.Text);
                else
                    Db.Run(@"UPDATE Disciplines SET Name = @p0, Hours = @p1, Semester = @p2,
                        ControlForm = @p3 WHERE Id = @p4",
                        text, (int)hours.Value, (int)semester.Value, form.Text, id);
                fill();
            };

            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var cells = grid.Rows[e.RowIndex].Cells;
                disciplineId = Convert.ToInt32(cells["Id"].Value);
                name.Text = (string)cells["Дисциплина"].Value;
                hours.Value = Convert.ToInt32(cells["Часы"].Value);
                semester.Value = Convert.ToInt32(cells["Семестр"].Value);
                form.Text = (string)cells["Контроль"].Value;
            };
            Ui.Button(page, "Добавить", 20, 415, 210).Click += (s, e) => save(0);
            Ui.Button(page, "Сохранить", 250, 415, 210).Click += (s, e) =>
            {
                if (disciplineId == 0) Ui.Warn("Выберите дисциплину в таблице.");
                else save(disciplineId);
            };
            Ui.Button(page, "Удалить", 480, 415, 210).Click += (s, e) =>
            {
                if (disciplineId == 0) Ui.Warn("Выберите дисциплину в таблице.");
                else if (Db.Query("SELECT Id FROM Grades WHERE DisciplineId = @p0",
                        disciplineId).Rows.Count > 0)
                    Ui.Warn("По дисциплине есть оценки, удалить её нельзя.");
                else if (Ui.Confirm("Удалить дисциплину?"))
                { Db.Run("DELETE FROM Disciplines WHERE Id = @p0", disciplineId); fill(); }
            };
            Load += (s, e) => fill();
            // таблица на второй вкладке настраивается, когда вкладку открыли
            ((TabControl)page.Parent).SelectedIndexChanged += (s, e) => fill();
        }
    }
}
