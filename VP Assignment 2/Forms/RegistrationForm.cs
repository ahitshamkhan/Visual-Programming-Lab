using System.Drawing;
using System.Text.RegularExpressions;
using NADRA_CitizenSystem.Models;
using NADRA_CitizenSystem.UI;

namespace NADRA_CitizenSystem.Forms;

public sealed class RegistrationForm : Form
{
    private readonly Action<Citizen> _onSave;
    private readonly TextBox _cnic = UiTheme.TextBox("XXXXX-XXXXXXX-X");
    private readonly TextBox _name = UiTheme.TextBox("Enter full name");
    private readonly TextBox _father = UiTheme.TextBox("Enter father / guardian name");
    private readonly TextBox _address = UiTheme.TextBox("House, street, area");
    private readonly ComboBox _province = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.Font(10), Dock = DockStyle.Top };
    private readonly ComboBox _marital = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.Font(10), Dock = DockStyle.Top };
    private readonly DateTimePicker _dob = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd MMM yyyy", MaxDate = DateTime.Today, Font = UiTheme.Font(10), Dock = DockStyle.Top };
    private readonly RadioButton _male = new() { Text = "Male", AutoSize = true, Checked = true };
    private readonly RadioButton _female = new() { Text = "Female", AutoSize = true };
    private readonly PictureBox _photo = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = UiTheme.Canvas, BorderStyle = BorderStyle.FixedSingle, Size = new Size(160, 170) };
    private string? _photoPath;

    public RegistrationForm(Action<Citizen> onSave)
    {
        _onSave = onSave;
        BackColor = UiTheme.Canvas;
        Padding = new Padding(0);
        AutoScroll = true;
        Build();
    }

    private void Build()
    {
        var outer = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent, Padding = new Padding(0, 0, 12, 0) };
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        Controls.Add(outer);

        var intro = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        intro.Controls.Add(new Label { Text = "Citizen information", AutoSize = true, Font = UiTheme.Font(13, FontStyle.Bold), ForeColor = UiTheme.Text, Location = new Point(0, 4), BackColor = Color.Transparent });
        intro.Controls.Add(new Label { Text = "Fields marked * are required. Use fictional data for this assignment.", AutoSize = true, Font = UiTheme.Font(9), ForeColor = UiTheme.Muted, Location = new Point(1, 31), BackColor = Color.Transparent });
        outer.Controls.Add(intro, 0, 0);

        var card = UiTheme.Card();
        card.Dock = DockStyle.Top;
        card.AutoSize = true;
        card.Padding = new Padding(22);
        outer.Controls.Add(card, 0, 1);

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, BackColor = Color.Transparent };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        card.Controls.Add(layout);

        var col1 = MakeColumn();
        var col2 = MakeColumn();
        var col3 = MakeColumn();
        layout.Controls.Add(col1, 0, 0);
        layout.Controls.Add(col2, 1, 0);
        layout.Controls.Add(col3, 2, 0);

        AddField(col1, "CNIC Number *", _cnic);
        AddField(col1, "Full Name *", _name);
        AddField(col1, "Father / Guardian Name *", _father);
        AddField(col1, "Date of Birth *", _dob);

        AddField(col2, "Residential Address *", _address);
        _province.Items.AddRange(["Punjab", "Sindh", "Khyber Pakhtunkhwa", "Balochistan", "Islamabad Capital Territory", "Gilgit-Baltistan", "Azad Jammu and Kashmir"]);
        _province.SelectedIndex = 0;
        AddField(col2, "Province / Region *", _province);
        _marital.Items.AddRange(["Prefer not to say", "Single", "Married", "Divorced", "Widowed"]);
        _marital.SelectedIndex = 0;
        AddField(col2, "Marital Status", _marital);

        col3.Controls.Add(UiTheme.Label("Citizen Photo", 9.5f, FontStyle.Bold));
        col3.Controls.Add(_photo);
        var upload = UiTheme.Button("Upload photo");
        upload.Width = 160;
        upload.Margin = new Padding(0, 10, 0, 14);
        upload.Click += (_, _) => UploadPhoto();
        col3.Controls.Add(upload);
        col3.Controls.Add(UiTheme.Label("Gender *", 9.5f, FontStyle.Bold));
        var gender = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent, Margin = new Padding(0, 5, 0, 12) };
        gender.Controls.Add(_male);
        gender.Controls.Add(_female);
        col3.Controls.Add(gender);
        var note = new Label { Text = "Photo is optional in this UI demo.", AutoSize = true, MaximumSize = new Size(170, 0), ForeColor = UiTheme.Muted, Font = UiTheme.Font(8.5f), Margin = new Padding(0, 8, 0, 0) };
        col3.Controls.Add(note);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 12, 0, 0), BackColor = Color.Transparent };
        var save = UiTheme.Button("Save to database", UiTheme.Green, Color.White);
        save.Width = 160;
        save.Click += (_, _) => SaveRecord();
        var clear = UiTheme.Button("Clear form");
        clear.Width = 115;
        clear.Click += (_, _) => ClearForm();
        buttons.Controls.Add(save);
        buttons.Controls.Add(clear);
        outer.Controls.Add(buttons, 0, 2);
    }

    private static FlowLayoutPanel MakeColumn() => new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        BackColor = Color.Transparent,
        Padding = new Padding(0, 0, 18, 0)
    };

    private static void AddField(Control parent, string label, Control input)
    {
        parent.Controls.Add(UiTheme.Label(label, 9.5f, FontStyle.Bold));
        input.Width = 250;
        input.Margin = new Padding(0, 3, 0, 18);
        if (input is TextBox text) text.Dock = DockStyle.None;
        if (input is ComboBox combo) combo.Dock = DockStyle.None;
        if (input is DateTimePicker date) date.Dock = DockStyle.None;
        parent.Controls.Add(input);
    }

    private void UploadPhoto()
    {
        using var dialog = new OpenFileDialog { Title = "Choose a sample citizen photo", Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            using var temp = Image.FromStream(stream);
            var copy = new Bitmap(temp);
            var old = _photo.Image;
            _photo.Image = copy;
            old?.Dispose();
            _photoPath = dialog.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load image: {ex.Message}", "Image error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SaveRecord()
    {
        var cnic = _cnic.Text.Trim();
        var name = _name.Text.Trim();
        var father = _father.Text.Trim();
        var address = _address.Text.Trim();
        if (!Regex.IsMatch(cnic, @"^\d{5}-\d{7}-\d$"))
        {
            MessageBox.Show("Enter CNIC in XXXXX-XXXXXXX-X format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cnic.Focus(); return;
        }
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(father) || string.IsNullOrWhiteSpace(address))
        {
            MessageBox.Show("Please complete all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _onSave(new Citizen
        {
            CNIC = cnic,
            FullName = name,
            FatherName = father,
            DateOfBirth = _dob.Value.Date,
            Gender = _male.Checked ? "Male" : "Female",
            Address = address,
            Province = _province.SelectedItem?.ToString() ?? "",
            MaritalStatus = _marital.SelectedItem?.ToString() ?? "",
            PhotoPath = _photoPath
        });
    }

    private void ClearForm()
    {
        _cnic.Clear(); _name.Clear(); _father.Clear(); _address.Clear();
        _dob.Value = DateTime.Today; _province.SelectedIndex = 0; _marital.SelectedIndex = 0; _male.Checked = true;
        _photoPath = null;
        var old = _photo.Image; _photo.Image = null; old?.Dispose();
    }
}
