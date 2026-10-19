using System.Drawing;
using NADRA_CitizenSystem.UI;

namespace NADRA_CitizenSystem.Forms;

public sealed class ReportsForm : Form
{
    public ReportsForm(int citizenCount)
    {
        BackColor = UiTheme.Canvas;
        Padding = new Padding(0);
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, AutoScroll = true, BackColor = Color.Transparent, Padding = new Padding(0) };
        Controls.Add(layout);
        layout.Controls.Add(ReportCard("Citizen records", citizenCount.ToString(), "In-memory demonstration records"));
        layout.Controls.Add(ReportCard("Database status", "MySQL enabled", "New records are saved to MySQL"));
        layout.Controls.Add(ReportCard("OpenCV status", "Enabled", "Grayscale, blur, and edge detection"));
        var note = new Label { Text = "The dashboard list starts with sample records. New registrations are persisted in MySQL.", AutoSize = true, MaximumSize = new Size(600, 0), ForeColor = UiTheme.Muted, Font = UiTheme.Font(9), Margin = new Padding(10, 10, 10, 10) };
        layout.Controls.Add(note);
    }

    private static Control ReportCard(string title, string value, string detail)
    {
        var card = UiTheme.Card();
        card.Size = new Size(260, 150);
        card.Controls.Add(new Label { Text = title, AutoSize = true, Font = UiTheme.Font(9, FontStyle.Bold), ForeColor = UiTheme.Muted, Location = new Point(18, 18), BackColor = Color.Transparent });
        card.Controls.Add(new Label { Text = value, AutoSize = true, Font = UiTheme.Font(17, FontStyle.Bold), ForeColor = UiTheme.Text, Location = new Point(18, 50), BackColor = Color.Transparent });
        card.Controls.Add(new Label { Text = detail, AutoSize = true, MaximumSize = new Size(220, 0), Font = UiTheme.Font(8.5f), ForeColor = UiTheme.Muted, Location = new Point(18, 88), BackColor = Color.Transparent });
        return card;
    }
}
