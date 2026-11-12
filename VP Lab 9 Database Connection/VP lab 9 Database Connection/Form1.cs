
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace VP_lab_9_Database_Connection
{
    public partial class Form1 : Form
    {
        private TextBox txtName;
        private TextBox txtAge;
        private DataGridView dgvStudents;
        private Label lblConnectionStatus;

        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;

        // ADO.NET objects
        private DataSet studentData;
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();

            BuildStudentUI();
            TestDatabaseConnection();

            // Load database records
            LoadStudents();

            // Connect buttons to events
            btnInsert.Click += BtnInsert_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;

            // Select a student from the table
            dgvStudents.CellClick += DgvStudents_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ========================================
        // BUILD USER INTERFACE
        // ========================================

        private void BuildStudentUI()
        {
            Text = "Student Management System - VP Lab 09";
            Size = new Size(950, 650);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 10);

            Controls.Clear();

            Panel main = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                BackColor = Color.FromArgb(245, 247, 251)
            };

            Controls.Add(main);

            Label title = new Label
            {
                Text = "Student Management System",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(30, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Visual Programming Lab 09 | ADO.NET + PostgreSQL",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(33, 65),
                AutoSize = true
            };

            lblConnectionStatus = new Label
            {
                Text = "Checking database...",
                ForeColor = Color.DarkOrange,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(690, 40)
            };

            main.Controls.Add(title);
            main.Controls.Add(subtitle);
            main.Controls.Add(lblConnectionStatus);

            // Input section
            Panel inputPanel = new Panel
            {
                Location = new Point(30, 110),
                Size = new Size(820, 160),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.White
            };

            main.Controls.Add(inputPanel);

            Label nameLabel = new Label
            {
                Text = "Student Name",
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtName = new TextBox
            {
                Name = "txtName",
                Location = new Point(20, 50),
                Size = new Size(350, 30),
                Font = new Font("Segoe UI", 11)
            };

            Label ageLabel = new Label
            {
                Text = "Student Age",
                Location = new Point(410, 20),
                AutoSize = true
            };

            txtAge = new TextBox
            {
                Name = "txtAge",
                Location = new Point(410, 50),
                Size = new Size(180, 30),
                Font = new Font("Segoe UI", 11)
            };

            inputPanel.Controls.Add(nameLabel);
            inputPanel.Controls.Add(txtName);
            inputPanel.Controls.Add(ageLabel);
            inputPanel.Controls.Add(txtAge);

            btnInsert = CreateButton(
                "Insert", 20,
                Color.FromArgb(22, 163, 74));

            btnUpdate = CreateButton(
                "Update", 150,
                Color.FromArgb(37, 99, 235));

            btnDelete = CreateButton(
                "Delete", 280,
                Color.FromArgb(220, 38, 38));

            btnRefresh = CreateButton(
                "Refresh", 410,
                Color.FromArgb(71, 85, 105));

            inputPanel.Controls.Add(btnInsert);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
            inputPanel.Controls.Add(btnRefresh);

            // Student table
            Label tableTitle = new Label
            {
                Text = "Student Records",
                Font = new Font(
                    "Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(30, 295),
                AutoSize = true
            };

            main.Controls.Add(tableTitle);

            dgvStudents = new DataGridView
            {
                Name = "dgvStudents",
                Location = new Point(30, 340),
                Size = new Size(820, 200),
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
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 }
            };

            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvStudents.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI", 10, FontStyle.Bold);

            dgvStudents.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvStudents.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            main.Controls.Add(dgvStudents);
        }

        private Button CreateButton(
            string text, int x, Color background)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 105),
                Size = new Size(115, 38),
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

        // ========================================
        // DATABASE CONNECTION
        // ========================================

        private void TestDatabaseConnection()
        {
            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    connection.Open();

                    lblConnectionStatus.Text =
                        "● Database Connected";

                    lblConnectionStatus.ForeColor =
                        Color.ForestGreen;
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.Text =
                    "● Connection Failed";

                lblConnectionStatus.ForeColor =
                    Color.Firebrick;

                MessageBox.Show(
                    ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ========================================
        // DISPLAY STUDENTS
        // ========================================

        private void LoadStudents()
        {
            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    // DataAdapter retrieves database records
                    using (var adapter =
                        new NpgsqlDataAdapter(
                            "SELECT StudentID, Name, Age FROM Student",
                            connection))
                    {
                        // DataSet stores records in memory
                        studentData = new DataSet();

                        adapter.Fill(studentData, "Students");

                        // Bind data to DataGridView
                        dgvStudents.DataSource =
                            studentData.Tables["Students"];
                    }
                }

                dgvStudents.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Load Error: " + ex.Message);
            }
        }

        // ========================================
        // INSERT STUDENT
        // ========================================

        private void BtnInsert_Click(
            object sender, EventArgs e)
        {
            int age;

            if (!ValidateInputs(out age))
                return;

            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(
                        @"INSERT INTO Student (Name, Age)
                          VALUES (@name, @age)",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "age", age);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Student inserted successfully!");

                ClearInputs();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Insert Error: " + ex.Message);
            }
        }

        // ========================================
        // SELECT STUDENT
        // ========================================

        private void DgvStudents_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvStudents.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(
                row.Cells["studentid"].Value);

            txtName.Text =
                row.Cells["name"].Value.ToString();

            txtAge.Text =
                row.Cells["age"].Value.ToString();
        }

        // ========================================
        // UPDATE STUDENT
        // ========================================

        private void BtnUpdate_Click(
            object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                    "Please select a student first.");
                return;
            }

            int age;

            if (!ValidateInputs(out age))
                return;

            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(
                        @"UPDATE Student
                          SET Name = @name, Age = @age
                          WHERE StudentID = @id",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "age", age);

                        command.Parameters.AddWithValue(
                            "id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Student updated successfully!");

                ClearInputs();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Update Error: " + ex.Message);
            }
        }

        // ========================================
        // DELETE STUDENT
        // ========================================

        private void BtnDelete_Click(
            object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                    "Please select a student first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var connection =
                    DbConfig.GetConnection())
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(
                        @"DELETE FROM Student
                          WHERE StudentID = @id",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Student deleted successfully!");

                ClearInputs();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete Error: " + ex.Message);
            }
        }

        // ========================================
        // REFRESH
        // ========================================

        private void BtnRefresh_Click(
            object sender, EventArgs e)
        {
            ClearInputs();
            LoadStudents();
        }

        // ========================================
        // VALIDATION
        // ========================================

        private bool ValidateInputs(out int age)
        {
            age = 0;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Please enter student name.");
                return false;
            }

            if (!int.TryParse(txtAge.Text, out age)
                || age <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid student age.");
                return false;
            }

            return true;
        }

        // ========================================
        // CLEAR INPUTS
        // ========================================

        private void ClearInputs()
        {
            txtName.Clear();
            txtAge.Clear();
            selectedId = -1;

            dgvStudents.ClearSelection();
            txtName.Focus();
        }
    }
}
