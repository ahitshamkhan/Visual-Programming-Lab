
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NADRA_CitizenSystem.Forms;
using NADRA_CitizenSystem.Models;
using NADRA_CitizenSystem.Services;
using NADRA_CitizenSystem.UI;

namespace NADRA_CitizenSystem;

public sealed class MainForm : Form
{
    private readonly Panel _sidebar = new();
    private readonly Panel _content = new();
    private readonly Label _pageTitle = new();
    private readonly Label _pageSubtitle = new();
    private readonly ToolStripStatusLabel _status = new();
    private readonly Dictionary<string, Button> _navButtons = new();

    private readonly List<(string CNIC, string Name, string Province, string Status)> _demoCitizens =
    [
        ("35202-1234567-1", "Ayesha Ahmed", "Punjab", "Active"),
        ("61101-7654321-2", "Hamza Khan", "Islamabad Capital Territory", "Active"),
        ("42101-2345678-3", "Sara Malik", "Sindh", "Pending")
    ];

    public MainForm()
    {
        Text = "Citizen Registry | NADRA-style Demo";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 720);
        Size = new Size(1440, 900);
        BackColor = UiTheme.Canvas;
        Font = UiTheme.Font();
        AutoScaleMode = AutoScaleMode.Dpi;

        BuildShell();
        ShowDashboard();

        Shown += (_, _) => CheckDatabaseConnection();
    }

    private void CheckDatabaseConnection()
    {
        try
        {
            var connected = DatabaseService.TestConnection();
            _status.Text = connected
                ? "Ready • MySQL database connected"
                : "Ready • MySQL database is not connected";
            _status.ForeColor = connected
                ? UiTheme.GreenDark
                : UiTheme.Muted;
        }
        catch (Exception exception)
        {
            _status.Text = $"MySQL connection failed • {exception.Message}";
            _status.ForeColor = Color.Firebrick;
        }
    }

    private void BuildShell()
    {
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 238;
        _sidebar.BackColor = UiTheme.Navy;
        _sidebar.Padding = new Padding(14, 18, 14, 12);
        Controls.Add(_sidebar);

        var brand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 86,
            BackColor = Color.Transparent
        };

        var emblem = new Label
        {
            Text = "CR",
            AutoSize = false,
            Size = new Size(42, 42),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = UiTheme.Green,
            ForeColor = Color.White,
            Font = UiTheme.Font(12, FontStyle.Bold),
            Location = new Point(3, 5)
        };

        brand.Controls.Add(emblem);

        brand.Controls.Add(new Label
        {
            Text = "CITIZEN REGISTRY",
            AutoSize = true,
            ForeColor = Color.White,
            Font = UiTheme.Font(10, FontStyle.Bold),
            Location = new Point(55, 8),
            BackColor = Color.Transparent
        });

        brand.Controls.Add(new Label
        {
            Text = "REGISTRATION PORTAL",
            AutoSize = true,
            ForeColor = Color.FromArgb(179, 195, 215),
            Font = UiTheme.Font(7.5f),
            Location = new Point(55, 30),
            BackColor = Color.Transparent
        });

        _sidebar.Controls.Add(brand);

        var navHeading = new Label
        {
            Text = "WORKSPACE",
            AutoSize = true,
            ForeColor = Color.FromArgb(145, 165, 190),
            Font = UiTheme.Font(8, FontStyle.Bold),
            Location = new Point(12, 112),
            BackColor = Color.Transparent
        };

        _sidebar.Controls.Add(navHeading);

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Top = 140,
            Height = 280,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };

        _sidebar.Controls.Add(nav);
        _sidebar.Controls.SetChildIndex(nav, 0);
        _sidebar.Controls.SetChildIndex(navHeading, 0);
        _sidebar.Controls.SetChildIndex(brand, 0);

        AddNav(nav, "Dashboard", "▦", ShowDashboard);

        AddNav(nav, "Register Citizen", "+",
            () => ShowFormPage(
                "Register Citizen",
                "Enter citizen details and validate the form.",
                new RegistrationForm(OnCitizenRegistered)));

        AddNav(nav, "Citizen Records", "▤", ShowCitizens);

        AddNav(nav, "OpenCV Visual Lab", "◉",
            () => ShowFormPage(
                "OpenCV Visual Lab",
                "Apply grayscale, blur, and edge detection with OpenCV.",
                new VisualLabForm()));

        AddNav(nav, "Reports", "▥",
            () => ShowFormPage(
                "Reports & Statistics",
                "Summary of the demonstration records.",
                new ReportsForm(_demoCitizens.Count)));

        var bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 76,
            BackColor = Color.Transparent
        };

        bottom.Controls.Add(new Label
        {
            Text = "ACADEMIC DEMO PROJECT",
            AutoSize = true,
            ForeColor = Color.FromArgb(179, 195, 215),
            Font = UiTheme.Font(8, FontStyle.Bold),
            Location = new Point(3, 6),
            BackColor = Color.Transparent
        });

        bottom.Controls.Add(new Label
        {
            Text = "Not an official NADRA system",
            AutoSize = true,
            ForeColor = Color.FromArgb(145, 165, 190),
            Font = UiTheme.Font(8),
            Location = new Point(3, 28),
            BackColor = Color.Transparent
        });

        _sidebar.Controls.Add(bottom);

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.White,
            Padding = new Padding(28, 14, 26, 10)
        };

        topBar.Controls.Add(_pageTitle);

        _pageTitle.AutoSize = true;
        _pageTitle.Font = UiTheme.Font(18, FontStyle.Bold);
        _pageTitle.ForeColor = UiTheme.Text;
        _pageTitle.Location = new Point(26, 12);

        topBar.Controls.Add(_pageSubtitle);

        _pageSubtitle.AutoSize = true;
        _pageSubtitle.Font = UiTheme.Font(9);
        _pageSubtitle.ForeColor = UiTheme.Muted;
        _pageSubtitle.Location = new Point(28, 43);

        var user = new Label
        {
            Text = "●  Admin Demo",
            AutoSize = true,
            Font = UiTheme.Font(9, FontStyle.Bold),
            ForeColor = UiTheme.GreenDark,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(Width - 210, 26),
            BackColor = Color.Transparent
        };

        topBar.Controls.Add(user);
        topBar.Resize += (_, _) =>
            user.Left = topBar.ClientSize.Width - user.Width - 28;

        Controls.Add(topBar);

        _content.Dock = DockStyle.Fill;
        _content.BackColor = UiTheme.Canvas;
        _content.Padding = new Padding(28, 24, 14, 12);
        Controls.Add(_content);
        Controls.SetChildIndex(_content, 0);

        var statusBar = new StatusStrip
        {
            BackColor = Color.White,
            SizingGrip = false
        };

        _status.Text = "Ready • MySQL database will be checked on startup";
        _status.ForeColor = UiTheme.Muted;

        statusBar.Items.Add(_status);
        Controls.Add(statusBar);
    }

    private void AddNav(
        FlowLayoutPanel nav,
        string label,
        string symbol,
        Action action)
    {
        var button = new Button
        {
            Text = $"   {symbol}     {label}",
            Width = 206,
            Height = 43,
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiTheme.Navy,
            ForeColor = Color.FromArgb(222, 231, 242),
            Font = UiTheme.Font(9.5f),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 5),
            Padding = new Padding(7, 0, 0, 0)
        };

        button.FlatAppearance.BorderSize = 0;

        button.Click += (_, _) =>
        {
            SetActiveNav(label);
            action();
        };

        nav.Controls.Add(button);
        _navButtons[label] = button;
    }

    private void SetActiveNav(string active)
    {
        foreach (var pair in _navButtons)
        {
            pair.Value.BackColor =
                pair.Key == active ? UiTheme.Green : UiTheme.Navy;

            pair.Value.ForeColor = Color.White;
        }
    }

    private void SetPage(
        string title,
        string subtitle,
        string activeNav)
    {
        _pageTitle.Text = title;
        _pageSubtitle.Text = subtitle;

        SetActiveNav(activeNav);
        _content.Controls.Clear();
    }

    private void ShowDashboard()
    {
        SetPage(
            "Dashboard",
            "Overview of the citizen registry demonstration.",
            "Dashboard");

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

        _content.Controls.Add(layout);

        var welcome = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        welcome.Controls.Add(new Label
        {
            Text = "Welcome back, Admin",
            AutoSize = true,
            Font = UiTheme.Font(15, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(0, 5),
            BackColor = Color.Transparent
        });

        welcome.Controls.Add(new Label
        {
            Text = "Manage citizen records from one simple workspace.",
            AutoSize = true,
            Font = UiTheme.Font(9.5f),
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 35),
            BackColor = Color.Transparent
        });

        var add = UiTheme.Button(
            "+  Register Citizen",
            UiTheme.Green,
            Color.White);

        add.Width = 175;
        add.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        add.Location = new Point(
            Math.Max(0, _content.ClientSize.Width - 235), 12);

        add.Click += (_, _) =>
            ShowFormPage(
                "Register Citizen",
                "Enter citizen details and validate the form.",
                new RegistrationForm(OnCitizenRegistered));

        welcome.Controls.Add(add);

        welcome.Resize += (_, _) =>
            add.Left = welcome.ClientSize.Width - add.Width - 12;

        layout.Controls.Add(welcome, 0, 0);

        var stats = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };

        for (int i = 0; i < 4; i++)
        {
            stats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
        }

        stats.Controls.Add(
            StatCard(
                "Total citizens",
                _demoCitizens.Count.ToString(),
                "Includes sample records",
                "▤"),
            0, 0);

        stats.Controls.Add(
            StatCard(
                "Active records",
                _demoCitizens.Count(x => x.Status == "Active").ToString(),
                "Ready for review",
                "✓"),
            1, 0);

        stats.Controls.Add(
            StatCard(
                "Pending review",
                _demoCitizens.Count(x => x.Status == "Pending").ToString(),
                "Needs attention",
                "◷"),
            2, 0);

        stats.Controls.Add(
            StatCard(
                "Visual tools",
                "3",
                "Image effects planned",
                "◉"),
            3, 0);

        layout.Controls.Add(stats, 0, 1);

        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 0)
        };

        bottom.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 66));

        bottom.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 34));

        bottom.Controls.Add(BuildRecentPanel(), 0, 0);
        bottom.Controls.Add(BuildQuickActions(), 1, 0);

        layout.Controls.Add(bottom, 0, 2);

        var note = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(232, 243, 239),
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 8, 0, 0)
        };

        note.Controls.Add(new Label
        {
            Text = "DEMO MODE   This project is an academic simulation. New citizen registrations are saved to the connected MySQL database.",
            AutoSize = true,
            Font = UiTheme.Font(8.5f),
            ForeColor = UiTheme.GreenDark,
            Location = new Point(12, 10),
            BackColor = Color.Transparent
        });

        layout.Controls.Add(note, 0, 3);
    }

    private Control StatCard(
        string title,
        string value,
        string detail,
        string icon)
    {
        var card = UiTheme.Card();
        card.Dock = DockStyle.Fill;

        var symbol = new Label
        {
            Text = icon,
            AutoSize = false,
            Size = new Size(40, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(228, 243, 238),
            ForeColor = UiTheme.GreenDark,
            Font = UiTheme.Font(15, FontStyle.Bold),
            Location = new Point(14, 17)
        };

        card.Controls.Add(symbol);

        card.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            ForeColor = UiTheme.Muted,
            Font = UiTheme.Font(8.5f),
            Location = new Point(64, 17),
            BackColor = Color.Transparent
        });

        card.Controls.Add(new Label
        {
            Text = value,
            AutoSize = true,
            ForeColor = UiTheme.Text,
            Font = UiTheme.Font(20, FontStyle.Bold),
            Location = new Point(64, 37),
            BackColor = Color.Transparent
        });

        card.Controls.Add(new Label
        {
            Text = detail,
            AutoSize = true,
            ForeColor = UiTheme.Muted,
            Font = UiTheme.Font(8),
            Location = new Point(64, 75),
            BackColor = Color.Transparent
        });

        return card;
    }

    private Control BuildRecentPanel()
    {
        var panel = UiTheme.Card();
        panel.Dock = DockStyle.Fill;
        panel.Padding = new Padding(16);

        panel.Controls.Add(new Label
        {
            Text = "Recent registrations",
            AutoSize = true,
            Font = UiTheme.Font(12, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(16, 15),
            BackColor = Color.Transparent
        });

        var grid = new DataGridView
        {
            Location = new Point(16, 50),
            Anchor = AnchorStyles.Top
                | AnchorStyles.Bottom
                | AnchorStyles.Left
                | AnchorStyles.Right,
            Size = new Size(570, 300)
        };

        UiTheme.StyleGrid(grid);

        grid.Columns.Add("cnic", "CNIC");
        grid.Columns.Add("name", "Full name");
        grid.Columns.Add("province", "Province");

        foreach (var c in _demoCitizens.Take(5))
        {
            grid.Rows.Add(c.CNIC, c.Name, c.Province);
        }

        panel.Controls.Add(grid);

        panel.Resize += (_, _) =>
            grid.Size = new Size(
                Math.Max(100, panel.ClientSize.Width - 32),
                Math.Max(100, panel.ClientSize.Height - 66));

        return panel;
    }

    private Control BuildQuickActions()
    {
        var panel = UiTheme.Card();
        panel.Dock = DockStyle.Fill;

        panel.Controls.Add(new Label
        {
            Text = "Quick actions",
            AutoSize = true,
            Font = UiTheme.Font(12, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(16, 15),
            BackColor = Color.Transparent
        });

        var actions = new (string Title, string Desc, Action Run)[]
        {
            (
                "Register a citizen",
                "Save a new record to MySQL",
                () => ShowFormPage(
                    "Register Citizen",
                    "Enter citizen details and validate the form.",
                    new RegistrationForm(OnCitizenRegistered))
            ),
            (
                "Browse records",
                "Search the citizen list",
                ShowCitizens
            ),
            (
                "Open visual lab",
                "Preview image-processing tools",
                () => ShowFormPage(
                    "OpenCV Visual Lab",
                    "Apply grayscale, blur, and edge detection with OpenCV.",
                    new VisualLabForm())
            )
        };

        int y = 55;

        foreach (var item in actions)
        {
            var button = new Button
            {
                Text = "›",
                Size = new Size(30, 36),
                Location = new Point(15, y),
                BackColor = Color.FromArgb(228, 243, 238),
                ForeColor = UiTheme.GreenDark,
                FlatStyle = FlatStyle.Flat,
                Font = UiTheme.Font(16, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => item.Run();

            panel.Controls.Add(button);

            panel.Controls.Add(new Label
            {
                Text = item.Title,
                AutoSize = true,
                Font = UiTheme.Font(9.5f, FontStyle.Bold),
                ForeColor = UiTheme.Text,
                Location = new Point(55, y + 1),
                BackColor = Color.Transparent
            });

            panel.Controls.Add(new Label
            {
                Text = item.Desc,
                AutoSize = true,
                Font = UiTheme.Font(8),
                ForeColor = UiTheme.Muted,
                Location = new Point(55, y + 20),
                BackColor = Color.Transparent
            });

            y += 68;
        }

        return panel;
    }

    private void ShowCitizens()
    {
        SetPage(
            "Citizen Records",
            "Search and manage fictional citizen records.",
            "Citizen Records");

        var page = new CitizensForm(_demoCitizens, OnCitizenSaved);
        page.Dock = DockStyle.Fill;

        _content.Controls.Add(page);
    }

    private void OnCitizenSaved(
        (string CNIC, string Name, string Province, string Status) citizen)
    {
        try
        {
            DatabaseService.SaveCitizen(
                citizen.CNIC,
                citizen.Name,
                citizen.Province,
                citizen.Status);
        }
        catch (Exception exception)
        {
            _status.Text = "Database save failed";
            MessageBox.Show(
                exception.Message,
                "Database save failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var existing = _demoCitizens.FindIndex(x => x.CNIC == citizen.CNIC);

        if (existing >= 0)
        {
            _demoCitizens[existing] = citizen;
        }
        else
        {
            _demoCitizens.Insert(0, citizen);
        }

        _status.Text =
            $"Record saved to MySQL • {DateTime.Now:HH:mm}";

        MessageBox.Show(
            "The citizen record was saved to the MySQL database.",
            "Record saved",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        ShowDashboard();
    }

    private void OnCitizenRegistered(Citizen citizen)
    {
        try
        {
            DatabaseService.SaveCitizen(citizen);
        }
        catch (Exception exception)
        {
            _status.Text = "Database save failed";
            MessageBox.Show(exception.Message, "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var summary = (citizen.CNIC, citizen.FullName, citizen.Province, "Active");
        var existing = _demoCitizens.FindIndex(x => x.CNIC == summary.CNIC);
        if (existing >= 0) _demoCitizens[existing] = summary;
        else _demoCitizens.Insert(0, summary);

        _status.Text = $"Record saved to MySQL • {DateTime.Now:HH:mm}";
        MessageBox.Show("The citizen record was saved to the MySQL database.", "Record saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ShowDashboard();
    }

    private void ShowFormPage(
        string title,
        string subtitle,
        Form child)
    {
        SetPage(
            title,
            subtitle,
            title switch
            {
                "Register Citizen" => "Register Citizen",
                "OpenCV Visual Lab" => "OpenCV Visual Lab",
                "Reports & Statistics" => "Reports",
                _ => "Dashboard"
            });

        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;

        _content.Controls.Add(child);
        child.Show();
    }
}
