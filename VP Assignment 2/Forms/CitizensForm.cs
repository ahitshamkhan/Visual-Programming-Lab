using System.Drawing;
using NADRA_CitizenSystem.UI;

namespace NADRA_CitizenSystem.Forms;

public sealed class CitizensForm : UserControl
{
    private readonly List<(string CNIC, string Name, string Province, string Status)> _citizens;
    private readonly Action<(string CNIC, string Name, string Province, string Status)> _onSave;
    private readonly TextBox _search = UiTheme.TextBox("Search by CNIC, name, or province...");
    private readonly DataGridView _grid = new();
    private readonly Label _count = UiTheme.Label("0 records", 9);

    public CitizensForm(List<(string CNIC, string Name, string Province, string Status)> citizens,
        Action<(string CNIC, string Name, string Province, string Status)> onSave)
    {
        _citizens = citizens; _onSave = onSave;
        BackColor = UiTheme.Canvas;
        Build();
        RefreshGrid();
    }

    private void Build()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent, Padding = new Padding(0) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var toolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var add = UiTheme.Button("+ Register", UiTheme.Green, Color.White); add.Width = 130;
        add.Click += (_, _) => MessageBox.Show("Use Register Citizen from the sidebar to add a record.", "Registration");
        var edit = UiTheme.Button("Edit selected"); edit.Width = 125;
        edit.Click += (_, _) => EditSelected();
        var delete = UiTheme.Button("Delete selected"); delete.Width = 135;
        delete.Click += (_, _) => DeleteSelected();
        toolbar.Controls.Add(add); toolbar.Controls.Add(edit); toolbar.Controls.Add(delete);
        toolbar.Resize += (_, _) => { delete.Location = new Point(toolbar.ClientSize.Width - delete.Width, 4); edit.Location = new Point(delete.Left - edit.Width - 8, 4); add.Location = new Point(edit.Left - add.Width - 8, 4); };
        layout.Controls.Add(toolbar, 0, 0);

        var searchRow = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8), Margin = new Padding(0, 0, 0, 10) };
        _search.Width = 360; _search.Location = new Point(12, 10);
        _search.TextChanged += (_, _) => RefreshGrid();
        searchRow.Controls.Add(_search);
        _count.Location = new Point(390, 17);
        searchRow.Controls.Add(_count);
        layout.Controls.Add(searchRow, 0, 1);

        UiTheme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.Add("cnic", "CNIC");
        _grid.Columns.Add("name", "Full name");
        _grid.Columns.Add("province", "Province / Region");
        _grid.Columns.Add("status", "Status");
        layout.Controls.Add(_grid, 0, 2);
    }

    private void RefreshGrid()
    {
        if (_grid.Columns.Count == 0) return;
        _grid.Rows.Clear();
        var query = _search.Text.Trim();
        foreach (var citizen in _citizens.Where(x =>
            string.IsNullOrWhiteSpace(query) ||
            x.CNIC.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            x.Province.Contains(query, StringComparison.OrdinalIgnoreCase)))
            _grid.Rows.Add(citizen.CNIC, citizen.Name, citizen.Province, citizen.Status);
        _count.Text = $"{_grid.Rows.Count} records";
    }

    private string? SelectedCnic() => _grid.CurrentRow?.Cells[0].Value?.ToString();

    private void EditSelected()
    {
        var cnic = SelectedCnic();
        if (string.IsNullOrWhiteSpace(cnic)) { MessageBox.Show("Select a record first."); return; }
        var row = _citizens.FirstOrDefault(x => x.CNIC == cnic);
        using var form = new Form { Text = "Edit citizen record", Size = new Size(430, 260), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var name = UiTheme.TextBox("Full name"); name.Text = row.Name; name.Location = new Point(20, 45); name.Width = 360;
        var province = new ComboBox { Location = new Point(20, 110), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.Font(10) };
        province.Items.AddRange(["Punjab", "Sindh", "Khyber Pakhtunkhwa", "Balochistan", "Islamabad Capital Territory", "Gilgit-Baltistan", "Azad Jammu and Kashmir"]);
        province.SelectedItem = province.Items.Contains(row.Province) ? row.Province : "Punjab";
        form.Controls.Add(UiTheme.Label("Full name", 9, FontStyle.Bold)); form.Controls[0].Location = new Point(20, 22);
        form.Controls.Add(name);
        var pl = UiTheme.Label("Province", 9, FontStyle.Bold); pl.Location = new Point(20, 86); form.Controls.Add(pl); form.Controls.Add(province);
        var save = UiTheme.Button("Save changes", UiTheme.Green, Color.White); save.Location = new Point(245, 160); save.Width = 135;
        save.Click += (_, _) => { if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show("Name is required."); return; } _onSave((row.CNIC, name.Text.Trim(), province.SelectedItem?.ToString() ?? row.Province, row.Status)); form.DialogResult = DialogResult.OK; form.Close(); };
        form.Controls.Add(save);
        form.ShowDialog(FindForm());
        RefreshGrid();
    }

    private void DeleteSelected()
    {
        var cnic = SelectedCnic();
        if (string.IsNullOrWhiteSpace(cnic)) { MessageBox.Show("Select a record first."); return; }
        if (MessageBox.Show("Delete this citizen record from the current list?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _citizens.RemoveAll(x => x.CNIC == cnic);
        RefreshGrid();
    }
}
