using System.Drawing;
using System.Windows.Forms;

namespace NADRA_CitizenSystem.UI;

internal static class UiTheme
{
    public static readonly Color Navy = Color.FromArgb(20, 38, 66);
    public static readonly Color NavyLight = Color.FromArgb(31, 54, 88);
    public static readonly Color Green = Color.FromArgb(0, 143, 105);
    public static readonly Color GreenDark = Color.FromArgb(0, 112, 82);
    public static readonly Color Canvas = Color.FromArgb(245, 247, 250);
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = Color.FromArgb(38, 50, 66);
    public static readonly Color Muted = Color.FromArgb(111, 124, 143);
    public static readonly Color Border = Color.FromArgb(225, 230, 237);
    public static readonly Color Danger = Color.FromArgb(190, 54, 64);

    public static Font Font(float size = 10, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", size, style);

    public static Label Label(string text, float size = 10, FontStyle style = FontStyle.Regular)
        => new()
        {
            Text = text,
            AutoSize = true,
            Font = Font(size, style),
            ForeColor = Text,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 5)
        };

    public static Button Button(string text, Color? background = null, Color? foreground = null)
        => new()
        {
            Text = text,
            Height = 38,
            AutoSize = false,
            FlatStyle = FlatStyle.Flat,
            BackColor = background ?? Surface,
            ForeColor = foreground ?? Text,
            Font = Font(9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(0, 0, 8, 0),
            FlatAppearance = { BorderColor = Border, BorderSize = 1 }
        };

    public static TextBox TextBox(string placeholder = "")
        => new()
        {
            PlaceholderText = placeholder,
            BorderStyle = BorderStyle.FixedSingle,
            Font = Font(10),
            ForeColor = Text,
            BackColor = Surface,
            Height = 34,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 3, 0, 12)
        };

    public static Panel Card()
        => new()
        {
            BackColor = Surface,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 14, 14),
            BorderStyle = BorderStyle.FixedSingle
        };

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 243, 248);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        grid.ColumnHeadersDefaultCellStyle.Font = Font(9, FontStyle.Bold);
        grid.ColumnHeadersHeight = 42;
        grid.DefaultCellStyle.Font = Font(9.5f);
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 241, 235);
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.RowTemplate.Height = 36;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253);
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AllowUserToAddRows = false;
        grid.ReadOnly = true;
    }
}
