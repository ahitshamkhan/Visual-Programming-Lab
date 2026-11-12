
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace VP_lab_9_Database_Connection
{
    public partial class Form2 : Form
    {
        private TextBox txtLastName;
        private Button btnSearch;
        private Button btnShowAll;
        private DataGridView dgvStudents;
        private Label lblStatus;

        public Form2()
        {
            InitializeComponent();
            BuildUI();
            LoadStudents(null);
        }

        // =====================================
        // FORM DESIGN
        // =====================================
        private void BuildUI()
        {
            Text = "Student Department Search - Lab 9.2";
            Size = new Size(1100, 650);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 10);

            Controls.Clear();

            // Header
            Label title = new Label
            {
                Text = "Student Department Search",
                Font = new Font(
                    "Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(35, 25),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Visual Programming Lab 9.2 | INNER JOIN + PostgreSQL",
                Location = new Point(38, 75),
                ForeColor = Color.Gray,
                AutoSize = true
            };

            Controls.Add(title);
            Controls.Add(subtitle);

            // Search panel
            Panel searchPanel = new Panel
            {
                Location = new Point(35, 120),
                Size = new Size(1000, 135),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.White
            };

            Controls.Add(searchPanel);

            Label lblSearch = new Label
            {
                Text = "Enter Student Last Name",
                Location = new Point(20, 15),
                AutoSize = true
            };

            txtLastName = new TextBox
            {
                Name = "txtLastName",
                Location = new Point(20, 50),
                Size = new Size(300, 32),
                Font = new Font("Segoe UI", 11)
            };

            btnSearch = CreateButton(
                "Retrieve By Last Name",
                340,
                Color.FromArgb(37, 99, 235),
                230);

            btnShowAll = CreateButton(
                "Show All Students",
                590,
                Color.FromArgb(22, 163, 74),
                190);

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtLastName);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnShowAll);

            // Table title
            Label tableTitle = new Label
            {
                Text = "Student & Department Records",
                Font = new Font(
                    "Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(35, 285),
                AutoSize = true
            };

            Controls.Add(tableTitle);

            // DataGridView
            dgvStudents = new DataGridView
            {
                Name = "dgvStudents",
                Location = new Point(35, 330),
                Size = new Size(1000, 220),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                RowTemplate = { Height = 35 }
            };

            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvStudents.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvStudents.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvStudents.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            Controls.Add(dgvStudents);

            // Status label
            lblStatus = new Label
            {
                Text = "Loading records...",
                Location = new Point(38, 565),
                ForeColor = Color.DarkSlateGray,
                AutoSize = true,
                Anchor = AnchorStyles.Left |
                         AnchorStyles.Bottom
            };

            Controls.Add(lblStatus);

            // Button events
            btnSearch.Click += BtnSearch_Click;
            btnShowAll.Click += BtnShowAll_Click;

            // Enter key performs search
            txtLastName.KeyDown += TxtLastName_KeyDown;
        }

        // =====================================
        // BUTTON DESIGN
        // =====================================
        private Button CreateButton(
            string text,
            int x,
            Color background,
            int width)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 47),
                Size = new Size(width, 40),
                BackColor = background,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold)
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // =====================================
        // RETRIEVE DATA USING INNER JOIN
        // =====================================
        private void LoadStudents(string lastName)
        {
            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    string query = @"
                        SELECT
                            s.StudentID AS ""Student ID"",
                            s.FirstName AS ""First Name"",
                            s.LastName AS ""Last Name"",
                            s.Major AS ""Major"",
                            d.DepartmentName AS ""Department Name"",
                            d.DepartmentChair AS ""Department Chair""
                        FROM Student s
                        INNER JOIN Department d
                            ON s.DepartmentID = d.DepartmentID
                        WHERE
                            (@lastName IS NULL
                             OR LOWER(s.LastName) = LOWER(@lastName))
                        ORDER BY s.StudentID";

                    using (var command =
                        new NpgsqlCommand(query, connection))
                    {
                        // Parameterized query
                        command.Parameters.Add(
                            "lastName",
                            NpgsqlTypes.NpgsqlDbType.Text
                        ).Value =
                            lastName == null
                            ? (object)DBNull.Value
                            : lastName;

                        // ADO.NET DataAdapter
                        using (var adapter =
                            new NpgsqlDataAdapter(command))
                        {
                            // Store records in DataTable
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            // Display records
                            dgvStudents.DataSource = table;

                            dgvStudents.ClearSelection();

                            lblStatus.Text =
                                "Total Records: " +
                                table.Rows.Count;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Database Error";

                MessageBox.Show(
                    "Error retrieving students: " +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // SEARCH BY LAST NAME
        // =====================================
        private void BtnSearch_Click(
            object sender, EventArgs e)
        {
            string lastName =
                txtLastName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show(
                    "Please enter a last name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtLastName.Focus();
                return;
            }

            LoadStudents(lastName);
        }

        // =====================================
        // SHOW ALL STUDENTS
        // =====================================
        private void BtnShowAll_Click(
            object sender, EventArgs e)
        {
            txtLastName.Clear();
            LoadStudents(null);
        }

        // =====================================
        // SEARCH USING ENTER KEY
        // =====================================
        private void TxtLastName_KeyDown(
            object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private void Form2_Load(
            object sender, EventArgs e)
        {
        }
    }
}
