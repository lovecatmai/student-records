using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace StudentRecords
{
    class StudentsForm : Form
    {
        readonly DataGridView grid;
        readonly TextBox search, fullName, recordBook;
        readonly ComboBox filter, group;
        readonly NumericUpDown year;
        int selectedId; // 0 - никто не выбран

        public StudentsForm(string role)
        {
            Ui.Setup(this, "Студенты", 800, 590);
            search = Ui.Input(this, "Поиск по фамилии", 20, 15, 360);
            filter = Ui.Combo(this, "Группа", 400, 15, 200);
            grid = Ui.Grid(this, 20, 80, 760, 280);

            fullName = Ui.Input(this, "ФИО", 20, 375, 300);
            group = Ui.Combo(this, "Группа", 335, 375, 150);
            recordBook = Ui.Input(this, "№ зачётки", 500, 375, 150);
            year = Ui.Number(this, "Год приёма", 670, 375, 1990, DateTime.Now.Year, DateTime.Now.Year);

            Ui.Button(this, "Добавить нового", 20, 470, 240).Click += (s, e) => Save(0);
            Ui.Button(this, "Сохранить изменения", 280, 470, 240).Click += (s, e) =>
            {
                if (selectedId == 0) Ui.Warn("Сначала нажмите на студента в таблице.");
                else Save(selectedId);
            };
            if (role != Roles.Staff)
                Ui.Button(this, "Удалить", 540, 470, 240).Click += (s, e) => Delete();

            Ui.Button(this, "Справка о курсах", 20, 525, 370).Click +=
                (s, e) => SaveDocument("Справка", Documents.Certificate);
            Ui.Button(this, "Приложение к диплому", 410, 525, 370).Click +=
                (s, e) => SaveDocument("Приложение к диплому", Documents.Diploma);

            search.TextChanged += (s, e) => ApplyFilter();
            filter.SelectedIndexChanged += (s, e) => ApplyFilter();
            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var cells = grid.Rows[e.RowIndex].Cells;
                selectedId = Convert.ToInt32(cells["Id"].Value);
                fullName.Text = (string)cells["ФИО"].Value;
                group.Text = (string)cells["Группа"].Value;
                recordBook.Text = (string)cells["Зачётка"].Value;
                year.Value = Convert.ToInt32(cells["Год"].Value);
            };

            Load += (s, e) =>
            {
                var groups = Db.Query("SELECT Id, Name FROM StudyGroups ORDER BY Name");
                filter.Items.Add("Все группы");
                foreach (DataRow row in groups.Rows) filter.Items.Add(row["Name"]);
                group.DisplayMember = "Name";
                group.ValueMember = "Id";
                group.DataSource = groups;
                Fill();
                filter.SelectedIndex = 0;
            };
        }

        void Fill()
        {
            grid.DataSource = Db.Query(@"SELECT s.Id, s.FullName AS ФИО, g.Name AS Группа,
                s.RecordBook AS Зачётка, s.EnrollYear AS Год
                FROM Students s JOIN StudyGroups g ON g.Id = s.GroupId ORDER BY s.FullName");
            grid.Columns["Id"].Visible = false;
            ApplyFilter();

            selectedId = 0;
            fullName.Clear();
            recordBook.Clear();
        }

        void ApplyFilter()
        {
            var table = grid.DataSource as DataTable;
            if (table == null) return;

            // убираем символы, которые ломают фильтр
            string text = search.Text.Replace("'", "''").Replace("[", "")
                .Replace("]", "").Replace("*", "").Replace("%", "");
            string condition = "ФИО LIKE '%" + text + "%'";
            if (filter.SelectedIndex > 0)
                condition += " AND Группа = '" + filter.Text.Replace("'", "''") + "'";

            table.DefaultView.RowFilter = condition;
            grid.ClearSelection();
            selectedId = 0;
        }

        void Save(int id)
        {
            string name = fullName.Text.Trim(), number = recordBook.Text.Trim();
            if (group.SelectedValue == null)
            { Ui.Warn("Сначала декан или заместитель должен добавить группу."); return; }
            if (name == "" || number == "") { Ui.Warn("Заполните ФИО и номер зачётки."); return; }
            if (Db.Query("SELECT Id FROM Students WHERE RecordBook = @p0 AND Id <> @p1",
                    number, id).Rows.Count > 0)
            { Ui.Warn("Такой номер зачётки уже есть."); return; }

            if (id == 0)
                Db.Run(@"INSERT INTO Students (FullName, GroupId, RecordBook, EnrollYear)
                    VALUES (@p0, @p1, @p2, @p3)", name, group.SelectedValue, number, (int)year.Value);
            else
                Db.Run(@"UPDATE Students SET FullName = @p0, GroupId = @p1, RecordBook = @p2,
                    EnrollYear = @p3 WHERE Id = @p4",
                    name, group.SelectedValue, number, (int)year.Value, id);
            Fill();
        }

        void SaveDocument(string title, Func<object, string> create)
        {
            if (selectedId == 0) { Ui.Warn("Сначала нажмите на студента в таблице."); return; }

            // убираем символы, запрещённые в имени файла
            string name = string.Join("", (title + " " + fullName.Text).Split(Path.GetInvalidFileNameChars()));
            using (var dialog = new SaveFileDialog { FileName = name + ".rtf",
                Filter = "Документ Word (*.rtf)|*.rtf" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                File.WriteAllText(dialog.FileName, create(selectedId), Encoding.ASCII);
                if (Ui.Confirm("Файл сохранён. Открыть его?")) Process.Start(dialog.FileName);
            }
        }

        void Delete()
        {
            if (selectedId == 0) { Ui.Warn("Сначала нажмите на студента в таблице."); return; }
            if (!Ui.Confirm("Удалить студента «" + fullName.Text + "» вместе с его оценками?")) return;
            Db.Run("DELETE FROM Students WHERE Id = @p0", selectedId);
            Fill();
        }
    }
}
