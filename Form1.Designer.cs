namespace Kursova
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">True if managed resources should be disposed; otherwise, False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.loadButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.createTableButton = new System.Windows.Forms.Button();
            this.addStudentButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.deleteRowButton = new System.Windows.Forms.Button();
            this.clearDataGridButton = new System.Windows.Forms.Button();
            this.sortByLastNameButton = new System.Windows.Forms.Button();
            this.sortByIdButton = new System.Windows.Forms.Button();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // loadButton
            // 
            this.loadButton.Location = new System.Drawing.Point(12, 12);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(100, 30);
            this.loadButton.TabIndex = 0;
            this.loadButton.Text = "Load Data";
            this.loadButton.UseVisualStyleBackColor = true;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(118, 12);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(100, 30);
            this.saveButton.TabIndex = 1;
            this.saveButton.Text = "Save Data";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // createTableButton
            // 
            this.createTableButton.Location = new System.Drawing.Point(12, 48);
            this.createTableButton.Name = "createTableButton";
            this.createTableButton.Size = new System.Drawing.Size(100, 30);
            this.createTableButton.TabIndex = 2;
            this.createTableButton.Text = "Create Group";
            this.createTableButton.UseVisualStyleBackColor = true;
            this.createTableButton.Click += new System.EventHandler(this.createTableButton_Click);
            // 
            // addStudentButton
            // 
            this.addStudentButton.Location = new System.Drawing.Point(118, 48);
            this.addStudentButton.Name = "addStudentButton";
            this.addStudentButton.Size = new System.Drawing.Size(100, 30);
            this.addStudentButton.TabIndex = 3;
            this.addStudentButton.Text = "Add Student";
            this.addStudentButton.UseVisualStyleBackColor = true;
            this.addStudentButton.Click += new System.EventHandler(this.addStudentButton_Click);
            // 
            // editButton
            // 
            this.editButton.Location = new System.Drawing.Point(12, 84);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(100, 30);
            this.editButton.TabIndex = 4;
            this.editButton.Text = "Edit Student";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // deleteRowButton
            // 
            this.deleteRowButton.Location = new System.Drawing.Point(118, 84);
            this.deleteRowButton.Name = "deleteRowButton";
            this.deleteRowButton.Size = new System.Drawing.Size(100, 30);
            this.deleteRowButton.TabIndex = 5;
            this.deleteRowButton.Text = "Delete Row";
            this.deleteRowButton.UseVisualStyleBackColor = true;
            this.deleteRowButton.Click += new System.EventHandler(this.deleteRowButton_Click);
            // 
            // clearDataGridButton
            // 
            this.clearDataGridButton.Location = new System.Drawing.Point(12, 120);
            this.clearDataGridButton.Name = "clearDataGridButton";
            this.clearDataGridButton.Size = new System.Drawing.Size(100, 30);
            this.clearDataGridButton.TabIndex = 6;
            this.clearDataGridButton.Text = "Clear Grid";
            this.clearDataGridButton.UseVisualStyleBackColor = true;
            this.clearDataGridButton.Click += new System.EventHandler(this.clearDataGridButton_Click);
            // 
            // sortByLastNameButton
            // 
            this.sortByLastNameButton.Location = new System.Drawing.Point(118, 120);
            this.sortByLastNameButton.Name = "sortByLastNameButton";
            this.sortByLastNameButton.Size = new System.Drawing.Size(100, 30);
            this.sortByLastNameButton.TabIndex = 7;
            this.sortByLastNameButton.Text = "Sort by Last Name";
            this.sortByLastNameButton.UseVisualStyleBackColor = true;
            this.sortByLastNameButton.Click += new System.EventHandler(this.sortByLastNameButton_Click);
            // 
            // sortByIdButton
            // 
            this.sortByIdButton.Location = new System.Drawing.Point(224, 120);
            this.sortByIdButton.Name = "sortByIdButton";
            this.sortByIdButton.Size = new System.Drawing.Size(100, 30);
            this.sortByIdButton.TabIndex = 8;
            this.sortByIdButton.Text = "Sort by ID";
            this.sortByIdButton.UseVisualStyleBackColor = true;
            this.sortByIdButton.Click += new System.EventHandler(this.sortByIdButton_Click);
            // 
            // dataGrid
            // 
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(12, 156);
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.Size = new System.Drawing.Size(760, 393);
            this.dataGrid.TabIndex = 9;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.sortByIdButton);
            this.Controls.Add(this.sortByLastNameButton);
            this.Controls.Add(this.clearDataGridButton);
            this.Controls.Add(this.deleteRowButton);
            this.Controls.Add(this.editButton);
            this.Controls.Add(this.addStudentButton);
            this.Controls.Add(this.createTableButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.loadButton);
            this.Name = "Form1";
            this.Text = "Institution Management";
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button createTableButton;
        private System.Windows.Forms.Button addStudentButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button deleteRowButton;
        private System.Windows.Forms.Button clearDataGridButton;
        private System.Windows.Forms.Button sortByLastNameButton;
        private System.Windows.Forms.Button sortByIdButton;
        private System.Windows.Forms.DataGridView dataGrid;
    }
}
