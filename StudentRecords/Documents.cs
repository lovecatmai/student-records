using System;
using System.Data;
using System.Text;

namespace StudentRecords
{
    // Справка и приложение к диплому в формате RTF (открывается в Word)
    static class Documents
    {
        public static string Certificate(object studentId)
        {
            var rtf = Start("СПРАВКА О ПРОСЛУШАННЫХ КУРСАХ", studentId, false);
            var widths = new[] { 4155, 900, 1200, 1600, 1500 };
            Row(rtf, widths, "Дисциплина", "Часы", "Семестр", "Контроль", "Оценка");
            foreach (DataRow r in Grades(studentId, 2).Rows)
                Row(rtf, widths, r["Name"], r["Hours"], r["Semester"], r["ControlForm"], r["Value"]);
            return rtf.Append("}").ToString();
        }

        public static string Diploma(object studentId)
        {
            var rtf = Start("ПРИЛОЖЕНИЕ К ДИПЛОМУ", studentId, true);
            var widths = new[] { 6355, 1500, 1500 };
            long semester = 0;
            foreach (DataRow r in Grades(studentId, 3).Rows) // только сданные
            {
                if (Convert.ToInt64(r["Semester"]) != semester)
                {
                    semester = Convert.ToInt64(r["Semester"]);
                    Line(rtf, "");
                    Line(rtf, "Семестр " + semester);
                    Row(rtf, widths, "Дисциплина", "Часы", "Оценка");
                }
                Row(rtf, widths, r["Name"], r["Hours"], r["Value"]);
            }
            return rtf.Append("}").ToString();
        }

        static DataTable Grades(object studentId, int minValue)
        {
            return Db.Query(@"SELECT d.Name, d.Hours, d.Semester, d.ControlForm, g.Value
                FROM Grades g JOIN Disciplines d ON d.Id = g.DisciplineId
                WHERE g.StudentId = @p0 AND g.Value >= @p1 ORDER BY d.Semester, d.Name",
                studentId, minValue);
        }

        // Начало документа: страница A4, заголовок и данные студента
        static StringBuilder Start(string title, object studentId, bool withYear)
        {
            var s = Db.Query(@"SELECT s.FullName, g.Name AS GroupName, s.RecordBook, s.EnrollYear
                FROM Students s JOIN StudyGroups g ON g.Id = s.GroupId WHERE s.Id = @p0",
                studentId).Rows[0];
            var rtf = new StringBuilder(@"{\rtf1\ansi\deff0{\fonttbl{\f0 Times New Roman;}}" +
                @"\paperw11906\paperh16838\margl1701\margr850\margt1134\margb1134\fs24 ");
            rtf.Append(@"\pard\qc\b " + Escape(title) + @"\b0\par\par ");
            Line(rtf, "ФИО: " + s["FullName"]);
            Line(rtf, "Группа: " + s["GroupName"]);
            Line(rtf, "Номер зачётной книжки: " + s["RecordBook"]);
            if (withYear) Line(rtf, "Год поступления: " + s["EnrollYear"]);
            Line(rtf, "");
            return rtf;
        }

        static void Line(StringBuilder rtf, string text)
        {
            rtf.Append(@"\pard " + Escape(text) + @"\par ");
        }

        static void Row(StringBuilder rtf, int[] widths, params object[] cells)
        {
            rtf.Append(@"\trowd ");
            int right = 0;
            foreach (int width in widths)
                rtf.Append(@"\clbrdrt\brdrs\clbrdrl\brdrs\clbrdrb\brdrs\clbrdrr\brdrs\cellx" + (right += width));
            foreach (object cell in cells)
                rtf.Append(@"\pard\intbl " + Escape(cell.ToString()) + @"\cell ");
            rtf.Append(@"\row ");
        }

        // Русские буквы в RTF записываются кодами
        static string Escape(string text)
        {
            var result = new StringBuilder();
            foreach (char c in text)
            {
                if (c == '\\' || c == '{' || c == '}') result.Append('\\').Append(c);
                else if (c > 127) result.Append("\\u" + (short)c + "?");
                else result.Append(c);
            }
            return result.ToString();
        }
    }
}
