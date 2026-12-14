using System.Drawing;
using System.Windows.Forms;

namespace StudentRecords
{
    // Общий внешний вид всех окон
    static class Ui
    {
        public static readonly Color Dark = Color.FromArgb(31, 45, 68);

        public static void Setup(Form form, string title, int width, int height)
        {
            form.Text = title;
            form.Font = new Font("Segoe UI", 11);
            form.BackColor = Color.White;
            form.AutoScaleDimensions = new SizeF(96, 96);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.ClientSize = new Size(width, height);
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Button Button(Control parent, string text, int x, int y, int width)
        {
            var button = new Button { Text = text, Bounds = new Rectangle(x, y, width, 40),
                BackColor = Dark, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            parent.Controls.Add(button);
            return button;
        }

        public static void Label(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        public static TextBox Input(Control parent, string caption, int x, int y, int width)
        {
            Label(parent, caption, x, y);
            var box = new TextBox { Location = new Point(x, y + 25), Width = width };
            parent.Controls.Add(box);
            return box;
        }

        public static DataGridView Grid(Control parent, int x, int y, int width, int height)
        {
            var grid = new DataGridView { Bounds = new Rectangle(x, y, width, height),
                ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            parent.Controls.Add(grid);
            return grid;
        }

        public static ComboBox Combo(Control parent, string caption, int x, int y, int width)
        {
            Label(parent, caption, x, y);
            var box = new ComboBox { Location = new Point(x, y + 25), Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList };
            parent.Controls.Add(box);
            return box;
        }

        public static NumericUpDown Number(Control parent, string caption, int x, int y,
            int min, int max, int value)
        {
            Label(parent, caption, x, y);
            var box = new NumericUpDown { Location = new Point(x, y + 25), Width = 110,
                Minimum = min, Maximum = max, Value = value };
            parent.Controls.Add(box);
            return box;
        }

        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Список из базы: показываем Name, выбираем Id
        public static void Bind(ComboBox box, System.Data.DataTable table)
        {
            box.DisplayMember = "Name";
            box.ValueMember = "Id";
            box.DataSource = table;
        }

        public static void Warn(string text)
        {
            MessageBox.Show(text, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
