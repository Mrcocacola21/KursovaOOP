using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Kursova
{
    public partial class Form1 : Form
    {
        private Institution institution;

        public Form1()
        {
            InitializeComponent();
            institution = new Institution("Default Institution");
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Load Institution Data"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string jsonData = File.ReadAllText(openFileDialog.FileName);
                    institution = JsonConvert.DeserializeObject<Institution>(jsonData);
                    MessageBox.Show("Data loaded successfully.");
                    RefreshDataGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading file: {ex.Message}");
                }
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Save Institution Data"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string jsonData = JsonConvert.SerializeObject(institution, Formatting.Indented);
                    File.WriteAllText(saveFileDialog.FileName, jsonData);
                    MessageBox.Show("Data saved successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving file: {ex.Message}");
                }
            }
        }

        private void createTableButton_Click(object sender, EventArgs e)
        {
            string groupName = Prompt.ShowDialog("Enter Group Name:", "Create Group");
            try
            {
                if (!string.IsNullOrEmpty(groupName))
                {
                    var group = new Group<string>(groupName, "Additional Info");
                    institution.AddGroup(group);
                    MessageBox.Show("Group created successfully.");
                    RefreshDataGrid();
                }
                else
                {
                    MessageBox.Show("Group name cannot be empty.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating group: {ex.Message}");
            }
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            string groupName = Prompt.ShowDialog("Enter Group Name:", "Add Student to Group");
            var group = institution.Groups.FirstOrDefault(g => g.GroupName == groupName);

            try
            {
                if (group != null)
                {
                    string firstName = Prompt.ShowDialog("Enter Student First Name:", "Add Student");
                    string lastName = Prompt.ShowDialog("Enter Student Last Name:", "Add Student");
                    string studentId = Prompt.ShowDialog("Enter Student ID:", "Add Student");

                    if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(studentId))
                    {
                        var student = new Student(firstName, lastName, studentId);
                        group.AddStudent(student);
                        MessageBox.Show("Student added successfully.");
                        RefreshDataGrid();
                    }
                    else
                    {
                        MessageBox.Show("All fields are required.");
                    }
                }
                else
                {
                    MessageBox.Show("Group not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding student: {ex.Message}");
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGrid.SelectedRows.Count > 0)
                {
                    var selectedRow = dataGrid.SelectedRows[0];
                    string groupName = selectedRow.Cells["GroupName"].Value.ToString();
                    string studentId = selectedRow.Cells["StudentId"].Value.ToString();

                    var group = institution.Groups.FirstOrDefault(g => g.GroupName == groupName);
                    var student = group?.Students.FirstOrDefault(s => s.StudentId == studentId);

                    if (student != null)
                    {
                        string newFirstName = Prompt.ShowDialog("Enter New First Name:", "Edit Student");
                        string newLastName = Prompt.ShowDialog("Enter New Last Name:", "Edit Student");
                        string newGroupName = Prompt.ShowDialog("Enter New Group Name:", "Edit Student Group");

                        if (!string.IsNullOrEmpty(newFirstName)) student.FirstName = newFirstName;
                        if (!string.IsNullOrEmpty(newLastName)) student.LastName = newLastName;

                        if (!string.IsNullOrEmpty(newGroupName) && newGroupName != groupName)
                        {
                            var newGroup = institution.Groups.FirstOrDefault(g => g.GroupName == newGroupName);
                            if (newGroup == null)
                            {
                                newGroup = new Group<string>(newGroupName, "Additional Info");
                                institution.AddGroup(newGroup);
                            }
                            group.Students.Remove(student);
                            newGroup.AddStudent(student);
                        }

                        MessageBox.Show("Student information updated successfully.");
                        RefreshDataGrid();
                    }
                    else
                    {
                        MessageBox.Show("Student not found.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row to edit.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing student: {ex.Message}");
            }
        }

        private void deleteRowButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGrid.SelectedRows.Count > 0)
                {
                    var selectedRow = dataGrid.SelectedRows[0];
                    string groupName = selectedRow.Cells["GroupName"].Value.ToString();
                    string studentId = selectedRow.Cells["StudentId"].Value.ToString();

                    var group = institution.Groups.FirstOrDefault(g => g.GroupName == groupName);
                    var student = group?.Students.FirstOrDefault(s => s.StudentId == studentId);

                    if (student != null)
                    {
                        group.Students.Remove(student);
                        MessageBox.Show("Row deleted successfully.");
                        RefreshDataGrid();
                    }
                    else
                    {
                        MessageBox.Show("Student not found.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row to delete.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting row: {ex.Message}");
            }
        }

        private void clearDataGridButton_Click(object sender, EventArgs e)
        {
            try
            {
                dataGrid.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing DataGrid: {ex.Message}");
            }
        }

        private void sortByLastNameButton_Click(object sender, EventArgs e)
        {
            try
            {
                var sortedGroups = institution.Groups.Select(g => new
                {
                    GroupName = g.GroupName,
                    Students = g.Students.OrderBy(s => s.LastName).ToList()
                }).ToList();

                var bindingSource = new BindingSource();
                bindingSource.DataSource = sortedGroups.SelectMany(g => g.Students.DefaultIfEmpty(new Student("", "", "")).Select(s => new
                {
                    GroupName = g.GroupName,
                    StudentFirstName = s.FirstName,
                    StudentLastName = s.LastName,
                    StudentId = s.StudentId
                })).ToList();

                dataGrid.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting by last name: {ex.Message}");
            }
        }

        private void sortByIdButton_Click(object sender, EventArgs e)
        {
            try
            {
                var sortedGroups = institution.Groups.Select(g => new
                {
                    GroupName = g.GroupName,
                    Students = g.Students.OrderBy(s => s.StudentId).ToList()
                }).ToList();

                var bindingSource = new BindingSource();
                bindingSource.DataSource = sortedGroups.SelectMany(g => g.Students.DefaultIfEmpty(new Student("", "", "")).Select(s => new
                {
                    GroupName = g.GroupName,
                    StudentFirstName = s.FirstName,
                    StudentLastName = s.LastName,
                    StudentId = s.StudentId
                })).ToList();

                dataGrid.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting by ID: {ex.Message}");
            }
        }

        private void RefreshDataGrid()
        {
            try
            {
                dataGrid.DataSource = null;

                var bindingSource = new BindingSource();
                var groupsWithStudents = institution.Groups
                    .SelectMany(g => g.Students.DefaultIfEmpty(new Student("", "", "")).Select(s => new
                    {
                        GroupName = g.GroupName,
                        StudentFirstName = s.FirstName,
                        StudentLastName = s.LastName,
                        StudentId = s.StudentId
                    }))
                    .ToList();

                bindingSource.DataSource = groupsWithStudents;
                dataGrid.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing DataGrid: {ex.Message}");
            }
        }
    }

    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                Text = caption
            };

            Label textLabel = new Label() { Left = 50, Top = 20, Text = text };
            TextBox inputBox = new TextBox() { Left = 50, Top = 50, Width = 300 };
            Button confirmation = new Button() { Text = "Ok", Left = 150, Width = 100, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }
    }
}
