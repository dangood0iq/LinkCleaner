using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LinkCleaner
{
    sealed class App : Form
    {
        readonly TextBox input = new TextBox(), output = new TextBox();
        readonly Label status = new Label { Dock = DockStyle.Fill };
        readonly Button copy = new Button { Text = "Копировать", AutoSize = true, Enabled = false };

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new App());
        }

        internal App()
        {
            Text = "Link Cleaner";
            ClientSize = new Size(680, 355);
            MinimumSize = new Size(490, 355);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(242, 246, 251);
            ForeColor = Color.FromArgb(25, 38, 57);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7,
                Padding = new Padding(20) };
            foreach (int height in new[] { 39, 24, 58, 42, 24, 58 })
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);

            layout.Controls.Add(new Label { Text = Text, AutoSize = true,
                Font = new Font("Segoe UI", 19, FontStyle.Bold) }, 0, 0);
            AddField(layout, 1, "Исходная ссылка", input);
            AddField(layout, 4, "Готовая ссылка", output);
            output.ReadOnly = true;
            output.BackColor = Color.White;

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            var clean = new Button { Text = "Очистить ссылку", AutoSize = true,
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(36, 76, 158), ForeColor = Color.White };
            clean.Click += (sender, args) => Clean();
            copy.Click += (sender, args) =>
            {
                try { Clipboard.SetText(output.Text); status.Text = "Ссылка скопирована."; }
                catch (ExternalException) { status.Text = "Буфер обмена занят. Попробуйте ещё раз."; }
            };
            input.KeyDown += (sender, args) =>
            {
                if (args.KeyCode != Keys.Enter) return;
                args.SuppressKeyPress = true;
                Clean();
            };
            input.TextChanged += (sender, args) =>
            {
                output.Clear();
                copy.Enabled = false;
                status.Text = "";
            };
            buttons.Controls.Add(clean);
            buttons.Controls.Add(copy);
            layout.Controls.Add(buttons, 0, 3);
            layout.Controls.Add(status, 0, 6);
        }

        static void AddField(TableLayoutPanel layout, int row, string label, TextBox field)
        {
            layout.Controls.Add(new Label { Text = label, AutoSize = true }, 0, row);
            field.AccessibleName = label;
            field.Multiline = true;
            field.ScrollBars = ScrollBars.Vertical;
            field.Dock = DockStyle.Fill;
            layout.Controls.Add(field, 0, row + 1);
        }

        void Clean()
        {
            try
            {
                List<string> removed;
                output.Text = Cleaner.Clean(input.Text, out removed);
                copy.Enabled = true;
                status.Text = removed.Count == 0 ? "Ссылка осталась без изменений."
                    : "Удалено " + removed.Count + " · " + string.Join(", ", removed);
            }
            catch (FormatException error) { status.Text = error.Message; }
        }
    }
}
