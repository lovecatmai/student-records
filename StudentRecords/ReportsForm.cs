using System.Windows.Forms;

namespace StudentRecords
{
    class ReportsForm : Form
    {
        readonly DataGridView grid;
        readonly ComboBox report, group, semester, student;

        // все дисциплины семестра для каждого студента, даже если оценки нет
        const string From = @" FROM Students s
            JOIN Disciplines d ON d.Semester = @p1
            LEFT JOIN Grades g ON g.StudentId = s.Id AND g.DisciplineId = d.Id ";

        const string Columns = @"SELECT s.FullName AS Студент, d.Name AS Дисциплина,
            d.ControlForm AS Контроль, IFNULL(CAST(g.Value AS TEXT), 'нет') AS Оценка";

        public ReportsForm()
        {
            Ui.Setup(this, "Отчёты", 800, 520);
            report = Ui.Combo(this, "Отчёт", 20, 15, 260);
            group = Ui.Combo(this, "Группа", 295, 15, 120);
            semester = Ui.Combo(this, "Семестр", 430, 15, 80);
            student = Ui.Combo(this, "Студент", 525, 15, 255);
            grid = Ui.Grid(this, 20, 80, 760, 420);
            report.Items.AddRange(new object[] { "Успеваемость группы", "Успеваемость студента",
                "Список должников", "Средний балл", "Итоги сессии по группе" });
            report.SelectedIndex = 0;

            Load += (s, e) =>
            {
                Ui.Bind(group, Db.Query("SELECT Id, Name FROM StudyGroups ORDER BY Name"));
                Ui.Bind(semester, Db.Query(
                    "SELECT DISTINCT Semester AS Id, Semester AS Name FROM Disciplines ORDER BY Semester"));
                FillStudents();

                report.SelectedIndexChanged += (a, b) => ShowData();
                group.SelectedIndexChanged += (a, b) => { FillStudents(); ShowData(); };
                semester.SelectedIndexChanged += (a, b) => ShowData();
                student.SelectedIndexChanged += (a, b) => ShowData();
                ShowData();
            };
        }

        void FillStudents()
        {
            Ui.Bind(student, Db.Query(
                "SELECT Id, FullName AS Name FROM Students WHERE GroupId = @p0 ORDER BY FullName",
                group.SelectedValue));
        }

        void ShowData()
        {
            student.Enabled = report.SelectedIndex == 1;
            string sql;
            switch (report.SelectedIndex)
            {
                case 0:
                    sql = Columns + From + "WHERE s.GroupId = @p0 ORDER BY s.FullName, d.Name";
                    break;
                case 1:
                    sql = Columns + From + "WHERE s.Id = @p0 ORDER BY d.Name";
                    break;
                case 2: // долг: двойка или нет оценки
                    sql = Columns + From + @"WHERE s.GroupId = @p0 AND (g.Value IS NULL OR g.Value = 2)
                        ORDER BY s.FullName, d.Name";
                    break;
                case 3:
                    sql = @"SELECT s.FullName AS Студент,
                        CAST(ROUND(AVG(g.Value), 2) AS TEXT) AS [Средний балл]" + From +
                        "WHERE s.GroupId = @p0 GROUP BY s.Id ORDER BY s.FullName";
                    break;
                default:
                    sql = "WITH t AS (SELECT s.Id AS sid, g.Value AS v" + From + @"WHERE s.GroupId = @p0)
SELECT 'Студентов в группе' AS Показатель, CAST(COUNT(DISTINCT sid) AS TEXT) AS Значение FROM t
UNION ALL SELECT 'Должников', CAST(COUNT(DISTINCT sid) AS TEXT) FROM t WHERE v IS NULL OR v = 2
UNION ALL SELECT 'Оценок «5»', CAST(COUNT(*) AS TEXT) FROM t WHERE v = 5
UNION ALL SELECT 'Оценок «4»', CAST(COUNT(*) AS TEXT) FROM t WHERE v = 4
UNION ALL SELECT 'Оценок «3»', CAST(COUNT(*) AS TEXT) FROM t WHERE v = 3
UNION ALL SELECT 'Оценок «2»', CAST(COUNT(*) AS TEXT) FROM t WHERE v = 2
UNION ALL SELECT 'Средний балл группы', CAST(ROUND(AVG(v), 2) AS TEXT) FROM t";
                    break;
            }
            object id = report.SelectedIndex == 1 ? student.SelectedValue : group.SelectedValue;
            grid.DataSource = Db.Query(sql, id, semester.SelectedValue);
        }
    }
}
