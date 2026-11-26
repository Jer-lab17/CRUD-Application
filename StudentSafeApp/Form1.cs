using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StudentSafeApp
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            courseComboBox.Items.Clear();

            courseComboBox.Items.AddRange(
                new object[] { "BSIT", "BSCS", "BSIS" });

            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                DataTable table = repository.GetAll();
                studentsGrid.DataSource = table;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                ShowMessage("Could not load students. Please try again.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowMessage("An unexpected error occurred.");
            }
            finally
            {

            }
        }

        private bool InputIsValid()
        {
            string id = studentIdTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                ShowMessage("Please enter Student ID.");
                studentIdTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter student name.");
                nameTextBox.Focus();
                return false;
            }

            if (courseComboBox.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(courseComboBox.Text.Trim()))
            {
                ShowMessage("Please select a course.");
                courseComboBox.Focus();
                return false;
            }

            return true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (!InputIsValid())
                return;

            string id = studentIdTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();
            string course = courseComboBox.Text.Trim();

            saveButton.Enabled = false;

            try
            {
                repository.Insert(id, name, course);

                LoadStudents();
                ClearInputs();

                ShowMessage("Student saved successfully.");
            }
            catch (SqlException ex) when (
                ex.Number == 2627 || ex.Number == 2601)
            {
                Debug.WriteLine(ex);
                ShowMessage("Student ID already exists.");
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                ShowMessage(
                    "Could not save the student. Please try again.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowMessage("An unexpected error occurred.");
            }
            finally
            {

                saveButton.Enabled = true;
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (!InputIsValid())
                return;

            string id = studentIdTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();
            string course = courseComboBox.Text.Trim();

            updateButton.Enabled = false;

            try
            {
                int rows = repository.Update(id, name, course);

                if (rows == 0)
                {
                    ShowMessage("Student not found.");
                    return;
                }

                LoadStudents();
                ClearInputs();

                ShowMessage("Student updated successfully.");
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                ShowMessage(
                    "Could not update the student. Please try again.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowMessage("An unexpected error occurred.");
            }
            finally
            {
                updateButton.Enabled = true;
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            string id = studentIdTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                ShowMessage("Please select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            deleteButton.Enabled = false;

            try
            {
                int rows = repository.Delete(id);

                if (rows == 0)
                {
                    ShowMessage("Student not found. No record was deleted.");
                    return;
                }

                LoadStudents();
                ClearInputs();

                ShowMessage("Student deleted successfully.");
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                ShowMessage(
                    "Could not delete the student. Please try again.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowMessage("An unexpected error occurred.");
            }
            finally
            {
                deleteButton.Enabled = true;
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearInputs();
            feedbackLabel.Text = string.Empty;
        }

        private void studentsGrid_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = studentsGrid.Rows[e.RowIndex];

            studentIdTextBox.Text =
                Convert.ToString(row.Cells["StudentId"].Value);

            nameTextBox.Text =
                Convert.ToString(row.Cells["Name"].Value);

            courseComboBox.Text =
                Convert.ToString(row.Cells["Course"].Value);
        }

        private void ClearInputs()
        {
            studentIdTextBox.Clear();
            nameTextBox.Clear();

            courseComboBox.SelectedIndex = -1;
            courseComboBox.Text = string.Empty;
        }

        private void ShowMessage(string message)
        {
            feedbackLabel.Text = message;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
        }
    }
}