using System;
using System.Windows.Forms;

namespace StudentRecords
{
    class GradesForm : Form
    {
        readonly DataGridView grid;
        readonly ComboBox group, semester, discipline, grade;

        public GradesForm(string role)
        {
            Ui.Setup(this, "Оценки", 720, 520);
            group = Ui.Combo(this, "Группа", 20, 15, 160);
            semester = Ui.Combo(this, "Семестр", 200, 15, 100);
            discipline = Ui.Combo(this, "Дисциплина", 320, 15, 380);
            grid = Ui.Grid(this, 20, 80, 680, 340);
            grade = Ui.Combo(this, "Оценка", 20, 440, 100);
            grade.Items.AddRange(new object[] { 5, 4, 3, 2 });
            grade.SelectedIndex = 0;

            Ui.Button(this, "Поставить оценку", 140, 460, 270).Click += (s, e) =>
            {
                var student = Selected();
                if (student == null) return;
                // если оценка уже есть, она заменяется
                Db.Run("INSERT OR REPLACE INTO Grades (StudentId, DisciplineId, Value) VALUES (@p0, @p1, @p2)",
                    student, discipline.SelectedValue, grade.SelectedItem);
                ShowData();
            };
            if (role != Roles.Staff)
                Ui.Button(this, "Удалить оценку", 430, 460, 270).Click += (s, e) =>
                {
                    var student = Selected();
                    if (student == null || !Ui.Confirm("Удалить оценку?")) return;
                    Db.Run("DELETE FROM Grades WHERE StudentId = @p0 AND DisciplineId = @p1",
                        student, discipline.SelectedValue);
                    ShowData();
                };

            Load += (s, e) =>
            {
                Ui.Bind(group, Db.Query("SELECT Id, Name FROM StudyGroups ORDER BY Name"));
                Ui.Bind(semester, Db.Query(
                    "SELECT DISTINCT Semester AS Id, Semester AS Name FROM Disciplines ORDER BY Semester"));
                FillDisciplines();

                group.SelectedIndexChanged += (a, b) => ShowData();
                semester.SelectedIndexChanged += (a, b) => { FillDisciplines(); ShowData(); };
                discipline.SelectedIndexChanged += (a, b) => ShowData();
                ShowData();
            };
        }

        void FillDisciplines()
        {
            Ui.Bind(discipline, Db.Query("SELECT Id, Name FROM Disciplines WHERE Semester = @p0 ORDER BY Name",
                semester.SelectedValue));
        }

        void ShowData()
        {
            grid.DataSource = Db.Query(@"SELECT s.Id, s.FullName AS Студент, s.RecordBook AS Зачётка,
                g.Value AS Оценка FROM Students s
                LEFT JOIN Grades g ON g.StudentId = s.Id AND g.DisciplineId = @p1
                WHERE s.GroupId = @p0 ORDER BY s.FullName",
                group.SelectedValue, discipline.SelectedValue);
            grid.Columns["Id"].Visible = false;
            grid.ClearSelection();
        }

        // Id выбранного студента или null
        object Selected()
        {
            if (discipline.SelectedValue == null) Ui.Warn("Нет дисциплин. Сначала добавьте их.");
            else if (grid.SelectedRows.Count == 0) Ui.Warn("Сначала нажмите на студента в таблице.");
            else return grid.SelectedRows[0].Cells["Id"].Value;
            return null;
        }
    }
}
