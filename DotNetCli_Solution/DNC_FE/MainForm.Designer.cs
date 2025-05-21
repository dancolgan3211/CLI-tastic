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
            btnDefineConnString = new Button();
            ckbCreatedbContext = new CheckBox();
            sptContainer = new SplitContainer();
            tvwOptions = new TreeView();
            listBox1 = new ListBox();
            btnCancelUpdateConnectionString = new Button();
            grpBoxConnections = new GroupBox();
            btnSaveConnectionString = new Button();
            grpSQLAccountInfo = new GroupBox();
            checkBox2 = new CheckBox();
            tbSQLPassword = new TextBox();
            label12 = new Label();
            tbSqlUserName = new TextBox();
            label11 = new Label();
            cbTrustedConnection = new CheckBox();
            tbSQLServerDatabaseName = new TextBox();
            label10 = new Label();
            tbSQLServerName = new TextBox();
            label9 = new Label();
            pnlUpdatePanel = new Panel();
            tbStatusUpdate = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sptContainer).BeginInit();
            sptContainer.Panel1.SuspendLayout();
            sptContainer.Panel2.SuspendLayout();
            sptContainer.SuspendLayout();
            grpBoxConnections.SuspendLayout();
            grpSQLAccountInfo.SuspendLayout();
            pnlUpdatePanel.SuspendLayout();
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
            panel1.Location = new Point(21, 212);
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
            btnExecute.Location = new Point(22, 380);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(90, 31);
            btnExecute.TabIndex = 13;
            btnExecute.Text = "Create";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(386, 380);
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
            // btnDefineConnString
            // 
            btnDefineConnString.Location = new Point(255, 180);
            btnDefineConnString.Name = "btnDefineConnString";
            btnDefineConnString.Size = new Size(146, 23);
            btnDefineConnString.TabIndex = 17;
            btnDefineConnString.Text = "Define Options";
            btnDefineConnString.UseVisualStyleBackColor = true;
            btnDefineConnString.Visible = false;
            btnDefineConnString.Click += button1_Click;
            // 
            // ckbCreatedbContext
            // 
            ckbCreatedbContext.AutoSize = true;
            ckbCreatedbContext.Location = new Point(115, 185);
            ckbCreatedbContext.Name = "ckbCreatedbContext";
            ckbCreatedbContext.Size = new Size(124, 19);
            ckbCreatedbContext.TabIndex = 18;
            ckbCreatedbContext.Text = "Create DBContext?";
            ckbCreatedbContext.UseVisualStyleBackColor = true;
            ckbCreatedbContext.CheckedChanged += ckbCreatedbContext_CheckedChanged;
            // 
            // sptContainer
            // 
            sptContainer.BackColor = SystemColors.ButtonFace;
            sptContainer.BorderStyle = BorderStyle.FixedSingle;
            sptContainer.Location = new Point(494, 12);
            sptContainer.Name = "sptContainer";
            // 
            // sptContainer.Panel1
            // 
            sptContainer.Panel1.AutoScroll = true;
            sptContainer.Panel1.AutoScrollMinSize = new Size(75, 0);
            sptContainer.Panel1.BackColor = SystemColors.ButtonHighlight;
            sptContainer.Panel1.Controls.Add(tvwOptions);
            sptContainer.Panel1.Controls.Add(listBox1);
            // 
            // sptContainer.Panel2
            // 
            sptContainer.Panel2.Controls.Add(btnCancelUpdateConnectionString);
            sptContainer.Panel2.Controls.Add(grpBoxConnections);
            sptContainer.Size = new Size(533, 368);
            sptContainer.SplitterDistance = 240;
            sptContainer.TabIndex = 22;
            sptContainer.Visible = false;
            // 
            // tvwOptions
            // 
            tvwOptions.Location = new Point(3, 3);
            tvwOptions.Name = "tvwOptions";
            tvwOptions.Size = new Size(232, 317);
            tvwOptions.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(3, 6);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 304);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnCancelUpdateConnectionString
            // 
            btnCancelUpdateConnectionString.Location = new Point(104, 330);
            btnCancelUpdateConnectionString.Name = "btnCancelUpdateConnectionString";
            btnCancelUpdateConnectionString.Size = new Size(104, 23);
            btnCancelUpdateConnectionString.TabIndex = 11;
            btnCancelUpdateConnectionString.Text = "Close Options";
            btnCancelUpdateConnectionString.UseVisualStyleBackColor = true;
            btnCancelUpdateConnectionString.Click += btnCancelUpdateConnectionString_Click_2;
            // 
            // grpBoxConnections
            // 
            grpBoxConnections.Controls.Add(btnSaveConnectionString);
            grpBoxConnections.Controls.Add(grpSQLAccountInfo);
            grpBoxConnections.Controls.Add(cbTrustedConnection);
            grpBoxConnections.Controls.Add(tbSQLServerDatabaseName);
            grpBoxConnections.Controls.Add(label10);
            grpBoxConnections.Controls.Add(tbSQLServerName);
            grpBoxConnections.Controls.Add(label9);
            grpBoxConnections.Location = new Point(3, 8);
            grpBoxConnections.Name = "grpBoxConnections";
            grpBoxConnections.Size = new Size(281, 312);
            grpBoxConnections.TabIndex = 1;
            grpBoxConnections.TabStop = false;
            // 
            // btnSaveConnectionString
            // 
            btnSaveConnectionString.Location = new Point(100, 207);
            btnSaveConnectionString.Name = "btnSaveConnectionString";
            btnSaveConnectionString.Size = new Size(75, 23);
            btnSaveConnectionString.TabIndex = 9;
            btnSaveConnectionString.Text = "Save";
            btnSaveConnectionString.UseVisualStyleBackColor = true;
            btnSaveConnectionString.Click += btnSaveConnectionString_Click_1;
            // 
            // grpSQLAccountInfo
            // 
            grpSQLAccountInfo.Controls.Add(checkBox2);
            grpSQLAccountInfo.Controls.Add(tbSQLPassword);
            grpSQLAccountInfo.Controls.Add(label12);
            grpSQLAccountInfo.Controls.Add(tbSqlUserName);
            grpSQLAccountInfo.Controls.Add(label11);
            grpSQLAccountInfo.Location = new Point(10, 100);
            grpSQLAccountInfo.Name = "grpSQLAccountInfo";
            grpSQLAccountInfo.Size = new Size(269, 95);
            grpSQLAccountInfo.TabIndex = 0;
            grpSQLAccountInfo.TabStop = false;
            grpSQLAccountInfo.Visible = false;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(90, 12);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(144, 19);
            checkBox2.TabIndex = 10;
            checkBox2.Text = "Trust Server Certificate";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // tbSQLPassword
            // 
            tbSQLPassword.Location = new Point(96, 58);
            tbSQLPassword.Name = "tbSQLPassword";
            tbSQLPassword.Size = new Size(167, 23);
            tbSQLPassword.TabIndex = 11;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(3, 66);
            label12.Name = "label12";
            label12.Size = new Size(60, 15);
            label12.TabIndex = 10;
            label12.Text = "Password:";
            // 
            // tbSqlUserName
            // 
            tbSqlUserName.Location = new Point(96, 29);
            tbSqlUserName.Name = "tbSqlUserName";
            tbSqlUserName.Size = new Size(167, 23);
            tbSqlUserName.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(3, 32);
            label11.Name = "label11";
            label11.Size = new Size(46, 15);
            label11.TabIndex = 8;
            label11.Text = "User Id:";
            // 
            // cbTrustedConnection
            // 
            cbTrustedConnection.AutoSize = true;
            cbTrustedConnection.Checked = true;
            cbTrustedConnection.CheckState = CheckState.Checked;
            cbTrustedConnection.Location = new Point(100, 84);
            cbTrustedConnection.Name = "cbTrustedConnection";
            cbTrustedConnection.Size = new Size(131, 19);
            cbTrustedConnection.TabIndex = 8;
            cbTrustedConnection.Text = "trusted connection?";
            cbTrustedConnection.UseVisualStyleBackColor = true;
            // 
            // tbSQLServerDatabaseName
            // 
            tbSQLServerDatabaseName.Location = new Point(101, 50);
            tbSQLServerDatabaseName.Name = "tbSQLServerDatabaseName";
            tbSQLServerDatabaseName.Size = new Size(167, 23);
            tbSQLServerDatabaseName.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 55);
            label10.Name = "label10";
            label10.Size = new Size(93, 15);
            label10.TabIndex = 2;
            label10.Text = "Database Name:";
            // 
            // tbSQLServerName
            // 
            tbSQLServerName.Location = new Point(101, 22);
            tbSQLServerName.Name = "tbSQLServerName";
            tbSQLServerName.Size = new Size(167, 23);
            tbSQLServerName.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 26);
            label9.Name = "label9";
            label9.Size = new Size(77, 15);
            label9.TabIndex = 0;
            label9.Text = "Server Name:";
            // 
            // pnlUpdatePanel
            // 
            pnlUpdatePanel.Controls.Add(tbStatusUpdate);
            pnlUpdatePanel.Location = new Point(54, 43);
            pnlUpdatePanel.Name = "pnlUpdatePanel";
            pnlUpdatePanel.Size = new Size(417, 331);
            pnlUpdatePanel.TabIndex = 23;
            pnlUpdatePanel.Visible = false;
            // 
            // tbStatusUpdate
            // 
            tbStatusUpdate.BackColor = Color.FromArgb(255, 128, 0);
            tbStatusUpdate.ForeColor = Color.White;
            tbStatusUpdate.Location = new Point(3, 4);
            tbStatusUpdate.Multiline = true;
            tbStatusUpdate.Name = "tbStatusUpdate";
            tbStatusUpdate.Size = new Size(411, 319);
            tbStatusUpdate.TabIndex = 25;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 423);
            Controls.Add(pnlUpdatePanel);
            Controls.Add(sptContainer);
            Controls.Add(ckbCreatedbContext);
            Controls.Add(btnDefineConnString);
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
            sptContainer.Panel1.ResumeLayout(false);
            sptContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)sptContainer).EndInit();
            sptContainer.ResumeLayout(false);
            grpBoxConnections.ResumeLayout(false);
            grpBoxConnections.PerformLayout();
            grpSQLAccountInfo.ResumeLayout(false);
            grpSQLAccountInfo.PerformLayout();
            pnlUpdatePanel.ResumeLayout(false);
            pnlUpdatePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void itemclicked(object sender, EventArgs e)
        {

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
        private Button btnDefineConnString;
        private CheckBox ckbCreatedbContext;
        private SplitContainer sptContainer;
        private ListBox listBox1;
        private TreeView tvwOptions;
        private GroupBox grpBoxConnections;
        private Button btnSaveConnectionString;
        private GroupBox grpSQLAccountInfo;
        private CheckBox checkBox2;
        private TextBox tbSQLPassword;
        private Label label12;
        private TextBox tbSqlUserName;
        private Label label11;
        private CheckBox cbTrustedConnection;
        private TextBox tbSQLServerDatabaseName;
        private Label label10;
        private TextBox tbSQLServerName;
        private Label label9;
        private Button btnCancelUpdateConnectionString;
        private Panel pnlUpdatePanel;
        private TextBox tbStatusUpdate;
    }
}
