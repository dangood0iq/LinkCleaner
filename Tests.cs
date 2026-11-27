using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LinkCleaner
{
    static class Tests
    {
        static int passed;

        static void Assert(bool condition, string name)
        {
            if (!condition) throw new Exception(name);
            passed++;
        }

        static void Check(string input, string expected, params string[] trackers)
        {
            List<string> removed;
            Assert(Cleaner.Clean(input, out removed) == expected && removed.SequenceEqual(trackers), input);
        }

        [STAThread]
        static void Main()
        {
            Check(" https://example.com/p?utm_source=feed&id=42&fbclid=abc#details ",
                "https://example.com/p?id=42#details", "utm_source", "fbclid");
            Check("http://example.com/?UTM_campaign=x&%67clid=y#tab",
                "http://example.com/#tab", "UTM_campaign", "gclid");
            Check("https://example.com/?x=%2f&x=%2F&flag&utm_medium=feed",
                "https://example.com/?x=%2f&x=%2F&flag", "utm_medium");
            Check("https://example.com/?signature=xyz&utm_source=feed",
                "https://example.com/?signature=xyz&utm_source=feed");
            Check("https://example.com/#?utm_source=feed",
                "https://example.com/#?utm_source=feed");
            Check("https://example.com/?source=feed", "https://example.com/?source=feed");
            foreach (string invalid in new[] { "example.com", "file:///C:/test", "https://example.com/a b" })
            {
                List<string> removed;
                bool rejected = false;
                try { Cleaner.Clean(invalid, out removed); }
                catch (FormatException) { rejected = true; }
                Assert(rejected, "Reject " + invalid);
            }

            using (var app = new App())
            {
                app.Show();
                Application.DoEvents();
                var controls = Descendants(app).ToList();
                var input = controls.OfType<TextBox>().Single(box => !box.ReadOnly);
                var output = controls.OfType<TextBox>().Single(box => box.ReadOnly);
                var copy = controls.OfType<Button>().Single(button => button.Text == "Копировать");
                input.Text = "https://example.com/?utm_source=demo&id=2";
                controls.OfType<Button>().Single(button => button.Text == "Очистить ссылку").PerformClick();
                Assert(output.Text == "https://example.com/?id=2" && copy.Enabled, "Clean from the window");
                input.Text = "https://example.com/";
                Assert(output.Text.Length == 0 && !copy.Enabled, "Clear stale output");
                app.Close();
            }
            Console.WriteLine("{0} tests passed.", passed);
        }

        static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control descendant in Descendants(child)) yield return descendant;
            }
        }
    }
}
