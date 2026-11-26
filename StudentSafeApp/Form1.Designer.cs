
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace StudentSafeApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label studentIdLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label courseLabel;
        private System.Windows.Forms.Label feedbackLabel;

        private System.Windows.Forms.TextBox studentIdTextBox;
        private System.Windows.Forms.TextBox nameTextBox;

        private System.Windows.Forms.ComboBox courseComboBox;

        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button clearButton;

        private System.Windows.Forms.DataGridView studentsGrid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            studentIdLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            courseLabel = new System.Windows.Forms.Label();
            feedbackLabel = new System.Windows.Forms.Label();

            studentIdTextBox = new System.Windows.Forms.TextBox();
            nameTextBox = new System.Windows.Forms.TextBox();

            courseComboBox = new System.Windows.Forms.ComboBox();

            saveButton = new System.Windows.Forms.Button();
            updateButton = new System.Windows.Forms.Button();
            deleteButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();

            studentsGrid = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)studentsGrid).BeginInit();
            SuspendLayout();

            studentIdLabel.AutoSize = true;
            studentIdLabel.Location = new System.Drawing.Point(30, 30);
            studentIdLabel.Name = "studentIdLabel";
            studentIdLabel.Size = new System.Drawing.Size(65, 15);
            studentIdLabel.Text = "Student ID:";

            studentIdTextBox.Location = new System.Drawing.Point(130, 27);
            studentIdTextBox.Name = "studentIdTextBox";
            studentIdTextBox.Size = new System.Drawing.Size(250, 23);

            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(30, 70);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(42, 15);
            nameLabel.Text = "Name:";

            nameTextBox.Location = new System.Drawing.Point(130, 67);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new System.Drawing.Size(250, 23);

            courseLabel.AutoSize = true;
            courseLabel.Location = new System.Drawing.Point(30, 110);
            courseLabel.Name = "courseLabel";
            courseLabel.Size = new System.Drawing.Size(47, 15);
            courseLabel.Text = "Course:";

            courseComboBox.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            courseComboBox.Location = new System.Drawing.Point(130, 107);
            courseComboBox.Name = "courseComboBox";
            courseComboBox.Size = new System.Drawing.Size(250, 23);

            saveButton.Location = new System.Drawing.Point(30, 155);
            saveButton.Name = "saveButton";
            saveButton.Size = new System.Drawing.Size(85, 32);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;

            updateButton.Location = new System.Drawing.Point(125, 155);
            updateButton.Name = "updateButton";
            updateButton.Size = new System.Drawing.Size(85, 32);
            updateButton.Text = "Update";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;

            deleteButton.Location = new System.Drawing.Point(220, 155);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new System.Drawing.Size(85, 32);
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;

            clearButton.Location = new System.Drawing.Point(315, 155);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(85, 32);
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;

            studentsGrid.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentsGrid.Location = new System.Drawing.Point(30, 215);
            studentsGrid.Name = "studentsGrid";
            studentsGrid.Size = new System.Drawing.Size(600, 250);
            studentsGrid.TabIndex = 9;
            studentsGrid.CellClick += studentsGrid_CellClick;
            studentsGrid.ReadOnly = true;
            studentsGrid.AllowUserToAddRows = false;
            studentsGrid.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            studentsGrid.MultiSelect = false;
            studentsGrid.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            feedbackLabel.AutoSize = false;
            feedbackLabel.Location = new System.Drawing.Point(30, 480);
            feedbackLabel.Name = "feedbackLabel";
            feedbackLabel.Size = new System.Drawing.Size(600, 35);
            feedbackLabel.Text = "";
            feedbackLabel.ForeColor = System.Drawing.Color.DarkGreen;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(670, 540);

            Controls.Add(studentIdLabel);
            Controls.Add(studentIdTextBox);
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(courseLabel);
            Controls.Add(courseComboBox);

            Controls.Add(saveButton);
            Controls.Add(updateButton);
            Controls.Add(deleteButton);
            Controls.Add(clearButton);

            Controls.Add(studentsGrid);
            Controls.Add(feedbackLabel);

            Name = "Form1";
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Student Management System";

            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)studentsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
