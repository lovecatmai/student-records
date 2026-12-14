using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace StudentRecords
{
    // Вся работа с базой данных
    static class Db
    {
        static readonly string FilePath = Path.Combine(Application.StartupPath, "students.db");

        static SQLiteConnection Open()
        {
            var connection = new SQLiteConnection("Data Source=" + FilePath + ";Foreign Keys=True");
            connection.Open();
            return connection;
        }

        static SQLiteCommand Command(SQLiteConnection connection, string sql, object[] values)
        {
            var command = new SQLiteCommand(sql, connection);
            for (int i = 0; i < values.Length; i++)
                command.Parameters.AddWithValue("@p" + i, values[i]);
            return command;
        }

        // Изменение данных (INSERT, UPDATE, DELETE)
        public static void Run(string sql, params object[] values)
        {
            using (var connection = Open())
            using (var command = Command(connection, sql, values))
                command.ExecuteNonQuery();
        }

        // Чтение данных (SELECT)
        public static DataTable Query(string sql, params object[] values)
        {
            using (var connection = Open())
            using (var command = Command(connection, sql, values))
            using (var adapter = new SQLiteDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Копия базы в папку backup рядом с программой
        public static string Backup()
        {
            string folder = Path.Combine(Application.StartupPath, "backup");
            Directory.CreateDirectory(folder);
            string copy = Path.Combine(folder, "students_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".db");
            File.Copy(FilePath, copy, true);
            return copy;
        }

        // Создаёт таблицы при первом запуске
        public static void Create()
        {
            Run(@"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY, Login TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL, Role TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS StudyGroups (
    Id INTEGER PRIMARY KEY, Name TEXT NOT NULL UNIQUE);
CREATE TABLE IF NOT EXISTS Students (
    Id INTEGER PRIMARY KEY, FullName TEXT NOT NULL,
    GroupId INTEGER NOT NULL REFERENCES StudyGroups(Id),
    RecordBook TEXT NOT NULL UNIQUE, EnrollYear INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS Disciplines (
    Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Hours INTEGER NOT NULL,
    Semester INTEGER NOT NULL, ControlForm TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS Grades (
    Id INTEGER PRIMARY KEY,
    StudentId INTEGER NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    DisciplineId INTEGER NOT NULL REFERENCES Disciplines(Id),
    Value INTEGER NOT NULL CHECK (Value BETWEEN 2 AND 5),
    UNIQUE (StudentId, DisciplineId));");

            if (Query("SELECT Id FROM Users").Rows.Count > 0) return;

            const string add = "INSERT INTO Users (Login, Password, Role) VALUES (@p0, @p1, @p2)";
            Run(add, "dekan", "123", Roles.Dean);
            Run(add, "zam", "123", Roles.Deputy);
            Run(add, "sotrudnik", "123", Roles.Staff);
            Run(SampleData.Sql);
        }
    }

    static class Roles
    {
        public const string Dean = "Декан";
        public const string Deputy = "Зам. декана";
        public const string Staff = "Сотрудник деканата";
    }
}
