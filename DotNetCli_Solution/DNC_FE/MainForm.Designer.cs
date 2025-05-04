namespace DNC_FE
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            tbCreationPath = new TextBox();
            label2 = new Label();
            btnSelectProjectLocation = new Button();
            label3 = new Label();
            cboNetProjectType = new ComboBox();
            label4 = new Label();
            tbSolutionName = new TextBox();
            label5 = new Label();
            tbProjectName = new TextBox();
            label6 = new Label();
            cboNetVersion = new ComboBox();
            panel1 = new Panel();
            cbIncludeUnitTesting = new CheckBox();
            cboUnitTestingPlatform = new ComboBox();
            label7 = new Label();
            btnCustomizeSolName = new Button();
            btnExecute = new Button();
            btnClose = new Button();
            ckbuseCleanPattern = new CheckBox();
            label8 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(8, 8);
            label1.Name = "label1";
            label1.Size = new Size(480, 36);
            label1.TabIndex = 0;
            label1.Text = "Welcome to the DotNetCli Project Creation Tool.  Please provide the selections below that define your project creation.  Note: If using the clean pattern your project type is for UI.";
            // 
            // tbCreationPath
            // 
            tbCreationPath.AutoCompleteMode = AutoCompleteMode.Suggest;
            tbCreationPath.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories;
            tbCreationPath.Enabled = false;
            tbCreationPath.Location = new Point(117, 59);
            tbCreationPath.Name = "tbCreationPath";
            tbCreationPath.PlaceholderText = "Use Ellipse to select folder ===>";
            tbCreationPath.Size = new Size(331, 23);
            tbCreationPath.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 64);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 2;
            label2.Text = "Create In:";
            // 
            // btnSelectProjectLocation
            // 
            btnSelectProjectLocation.Location = new Point(452, 60);
            btnSelectProjectLocation.Name = "btnSelectProjectLocation";
            btnSelectProjectLocation.Size = new Size(24, 23);
            btnSelectProjectLocation.TabIndex = 3;
            btnSelectProjectLocation.Text = "....";
            btnSelectProjectLocation.UseVisualStyleBackColor = true;
            btnSelectProjectLocation.Click += btnSelectProjectLocation_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 97);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 4;
            label3.Text = "Project Type:";
            // 
            // cboNetProjectType
            // 
            cboNetProjectType.FormattingEnabled = true;
            cboNetProjectType.Location = new Point(116, 94);
            cboNetProjectType.Name = "cboNetProjectType";
            cboNetProjectType.Size = new Size(360, 23);
            cboNetProjectType.TabIndex = 5;
            cboNetProjectType.DropDown += cboNetProjectType_DropDown;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 44);
            label4.Name = "label4";
            label4.Size = new Size(89, 15);
            label4.TabIndex = 6;
            label4.Text = "Solution Name:";
            // 
            // tbSolutionName
            // 
            tbSolutionName.AutoCompleteMode = AutoCompleteMode.Suggest;
            tbSolutionName.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories;
            tbSolutionName.BackColor = SystemColors.ScrollBar;
            tbSolutionName.Enabled = false;
            tbSolutionName.Location = new Point(107, 41);
            tbSolutionName.Name = "tbSolutionName";
            tbSolutionName.PlaceholderText = "Solution Name will default to project name by default";
            tbSolutionName.Size = new Size(303, 23);
            tbSolutionName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 15);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 8;
            label5.Text = "Project Name:";
            // 
            // tbProjectName
            // 
            tbProjectName.AutoCompleteMode = AutoCompleteMode.Suggest;
            tbProjectName.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories;
            tbProjectName.Location = new Point(107, 12);
            tbProjectName.Name = "tbProjectName";
            tbProjectName.PlaceholderText = "Please enter a project name";
            tbProjectName.Size = new Size(331, 23);
            tbProjectName.TabIndex = 9;
            tbProjectName.KeyDown += OnKeyDownHandler;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 126);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 10;
            label6.Text = ".NET Version";
            // 
            // cboNetVersion
            // 
            cboNetVersion.FormattingEnabled = true;
            cboNetVersion.Location = new Point(116, 126);
            cboNetVersion.Name = "cboNetVersion";
            cboNetVersion.Size = new Size(360, 23);
            cboNetVersion.TabIndex = 11;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(cbIncludeUnitTesting);
            panel1.Controls.Add(cboUnitTestingPlatform);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(btnCustomizeSolName);
            panel1.Controls.Add(tbProjectName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(tbSolutionName);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(22, 180);
            panel1.Name = "panel1";
            panel1.Size = new Size(454, 138);
            panel1.TabIndex = 12;
            // 
            // cbIncludeUnitTesting
            // 
            cbIncludeUnitTesting.AutoSize = true;
            cbIncludeUnitTesting.Location = new Point(107, 74);
            cbIncludeUnitTesting.Name = "cbIncludeUnitTesting";
            cbIncludeUnitTesting.Size = new Size(171, 19);
            cbIncludeUnitTesting.TabIndex = 20;
            cbIncludeUnitTesting.Text = "Include Unit Testing Project";
            cbIncludeUnitTesting.UseVisualStyleBackColor = true;
            cbIncludeUnitTesting.CheckedChanged += cbIncludeUnitTesting_CheckedChanged;
            // 
            // cboUnitTestingPlatform
            // 
            cboUnitTestingPlatform.Enabled = false;
            cboUnitTestingPlatform.FormattingEnabled = true;
            cboUnitTestingPlatform.Location = new Point(107, 97);
            cboUnitTestingPlatform.Name = "cboUnitTestingPlatform";
            cboUnitTestingPlatform.Size = new Size(331, 23);
            cboUnitTestingPlatform.TabIndex = 19;
            cboUnitTestingPlatform.DropDown += CboUnitTestingPlatform_DropDown;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 101);
            label7.Name = "label7";
            label7.Size = new Size(102, 15);
            label7.TabIndex = 18;
            label7.Text = "Unit Test Platform";
            // 
            // btnCustomizeSolName
            // 
            btnCustomizeSolName.Location = new Point(416, 41);
            btnCustomizeSolName.Name = "btnCustomizeSolName";
            btnCustomizeSolName.Size = new Size(24, 23);
            btnCustomizeSolName.TabIndex = 13;
            btnCustomizeSolName.Text = "....";
            btnCustomizeSolName.UseVisualStyleBackColor = true;
            btnCustomizeSolName.Click += btnCustomizeSolName_Click;
            // 
            // btnExecute
            // 
            btnExecute.Location = new Point(22, 324);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(90, 31);
            btnExecute.TabIndex = 13;
            btnExecute.Text = "Create";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(386, 324);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 31);
            btnClose.TabIndex = 14;
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ckbuseCleanPattern
            // 
            ckbuseCleanPattern.AutoSize = true;
            ckbuseCleanPattern.Location = new Point(116, 155);
            ckbuseCleanPattern.Name = "ckbuseCleanPattern";
            ckbuseCleanPattern.Size = new Size(201, 19);
            ckbuseCleanPattern.TabIndex = 15;
            ckbuseCleanPattern.Text = "Setup project with CLEAN format";
            ckbuseCleanPattern.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Red;
            label8.Location = new Point(323, 155);
            label8.Name = "label8";
            label8.Size = new Size(41, 15);
            label8.TabIndex = 16;
            label8.Text = "**New";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(497, 367);
            Controls.Add(label8);
            Controls.Add(ckbuseCleanPattern);
            Controls.Add(btnClose);
            Controls.Add(btnExecute);
            Controls.Add(panel1);
            Controls.Add(cboNetVersion);
            Controls.Add(label6);
            Controls.Add(cboNetProjectType);
            Controls.Add(label3);
            Controls.Add(btnSelectProjectLocation);
            Controls.Add(label2);
            Controls.Add(tbCreationPath);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "DotNETCLI Project Creation";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void CboUnitTestingPlatform_DropDown(object sender, EventArgs e)
        {
            AdjustComboBoxDropDownWidth(cboUnitTestingPlatform);
        }

        #endregion

        private Label label1;
        private TextBox tbCreationPath;
        private Label label2;
        private Button btnSelectProjectLocation;
        private Label label3;
        private ComboBox cboNetProjectType;
        private Label label4;
        private TextBox tbSolutionName;
        private Label label5;
        private TextBox tbProjectName;
        private Label label6;
        private ComboBox cboNetVersion;
        private Panel panel1;
        private Button btnCustomizeSolName;
        private Button btnExecute;
        private Button btnClose;
        private CheckBox ckbuseCleanPattern;
        private ComboBox cboUnitTestingPlatform;
        private Label label7;
        private CheckBox cbIncludeUnitTesting;
        private Label label8;
    }
}
