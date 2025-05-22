using DNC_FE.Models.Interfaces;
using DNC_FE.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Windows.Forms;
using System.Configuration;
using System.Collections.Specialized;


namespace DNC_FE
{
    public partial class MainForm : Form
    {
        public bool isSolutionNameEnabled;
        private DotNetCli_Tool_Service _DotNetTemplateService;
        private List<string> _DotNetVersions;
        private List<AvailableDotNetNewTemplate> _DotNetNewTemplateList;
        private List<AvailableDotNetNewTemplate> _UnitTestingOptions;
        private string dbContextCreateConnectionString = string.Empty;
        private string databaseCreationConnectionString = string.Empty;
        private string dbScaffoldArguments = string.Empty;
        public MainForm(IServiceProvider objServiceProvider)
        {
            _DotNetTemplateService = (DotNetCli_Tool_Service?)objServiceProvider.GetService<DotNetCli_Tool_Service>();
            _DotNetTemplateService.MainForm = this;
            _DotNetNewTemplateList = _DotNetTemplateService.GetAllDotNetNewTemplates();
            _DotNetVersions = _DotNetTemplateService.GetDotNetVersions();
            _UnitTestingOptions = _DotNetTemplateService.GetUnitTestingPlatforms(_DotNetNewTemplateList);
            InitializeComponent();
            isSolutionNameEnabled = tbSolutionName.Enabled;

        }
        public MainForm()
        {

        }
        public void UpdateStatusText(string textToUpdate)
        {
            Application.DoEvents();
            tbStatusUpdate.Text = textToUpdate;
            Application.DoEvents();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            var _bindingSource = new BindingSource();
            _bindingSource.DataSource = _DotNetNewTemplateList;
            cboNetProjectType.DataSource = _bindingSource.DataSource;
            cboNetProjectType.DisplayMember = "DisplayValueForSelection";
            cboNetProjectType.ValueMember = "ShortName";
            cboNetProjectType.SelectedIndex = 0;

            var _versionbindingSource = new BindingSource();
            _versionbindingSource.DataSource = _DotNetVersions;
            cboNetVersion.DataSource = _versionbindingSource.DataSource;
            cboNetVersion.SelectedIndex = 0;


            var _unitTestingPlatformSource = new BindingSource();
            _unitTestingPlatformSource.DataSource = _UnitTestingOptions;
            cboUnitTestingPlatform.DataSource = _unitTestingPlatformSource.DataSource;
            cboUnitTestingPlatform.DisplayMember = "DisplayValueForSelection";
            cboUnitTestingPlatform.ValueMember = "ShortName";
            cboUnitTestingPlatform.SelectedIndex = 0;

            sptContainer.Visible = false;
            sptContainer.Left = 15;
            sptContainer.Top = 47;
            sptContainer.Height = 575;


            this.Width = 515;
            btnDefineConnString.Visible = false;

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Access the appSettings section
            AppSettingsSection appSettings = config.AppSettings;

            appSettings.Settings.Clear();

            config.Save(ConfigurationSaveMode.Modified);

            //Refresh the section to reflect changes
            ConfigurationManager.RefreshSection("appSettings");

            //Console.WriteLine("All appSettings have been removed.");

            TreeNode TVParent = new TreeNode("Options");
            TreeNode TVConnections = TVParent.Nodes.Add("dbContext Connections");
            // Iterate through the settings and display them
            foreach (string key in appSettings.Settings.AllKeys)
            {
                string valuestring = ConfigurationManager.AppSettings[key];
                listBox1.Items.Add(key);
                TVConnections.Nodes.Add(key);
            }
            if (appSettings.Settings.AllKeys.Count() == 0)
            {
                TVConnections.Nodes.Add("Add New");
            }
            TreeNode TVLogging = TVParent.Nodes.Add("Logging");
            TVLogging.Nodes.Add("Serialog");
            TVLogging.Nodes.Add("ILogger");

            tvwOptions.Nodes.Add(TVParent);

            //"anotherobject" is the _dotnettemplateservice;
            //BindingSource infoTextBindingSource = new BindingSource { DataSource=_DotNetTemplateService.UpdateStatusText};
            //_bindingSource.DataSource = _DotNetTemplateService;
            //lblInfoText.DataBindings.Add("Text", infoTextBindingSource, "currentProcessText", false, DataSourceUpdateMode.OnPropertyChanged);


        }

        private void btnSelectProjectLocation_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Select a folder";
                folderBrowserDialog.ShowNewFolderButton = true;

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    tbCreationPath.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

        private void AdjustComboBoxDropDownWidth(ComboBox cbo)
        {
            // Set the maximum number of items to display in the drop-down
            cbo.MaxDropDownItems = 10;

            // Calculate the width needed to display the longest item
            int maxWidth = cbo.DropDownWidth;
            Graphics g = cbo.CreateGraphics();
            Font font = cbo.Font;
            int padding = 20; // Adding some padding to avoid cutting off the text

            // Loop through all the items in the ComboBox
            foreach (AvailableDotNetNewTemplate item in cbo.Items)
            {
                string itemText;

                // Check if the item is a DataRowView (used when binding data)
                //if (item is DataRowView dataRowView)
                //{
                //    // Retrieve the text from the bound column (DisplayMember)
                //    itemText = dataRowView[cbo.DisplayMember].ToString();
                //}
                //else
                //{
                // If not a DataRowView, just use ToString
                itemText = item.DisplayValueForSelection.ToString();
                //}

                // Measure the width of the item text
                int itemWidth = (int)(g.MeasureString(itemText, font).Width + padding);

                // Set the max width for the dropdown if this item is wider
                if (itemWidth > maxWidth)
                {
                    maxWidth = itemWidth;
                }
            }

            // Set the drop-down width to accommodate the longest item with padding
            cbo.DropDownWidth = maxWidth;
        }

        private void cboNetProjectType_DropDown(object sender, EventArgs e)
        {
            AdjustComboBoxDropDownWidth(cboNetProjectType);
        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                tbSolutionName.Enabled = true;
                tbSolutionName.Text = tbProjectName.Text + ".sln";
                tbSolutionName.Enabled = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            pnlUpdatePanel.Visible = true;
            Application.DoEvents();
            string solutionLessExt;
            AvailableDotNetNewTemplate unitTestingSelected = null;
            Cursor.Current = Cursors.WaitCursor;
            //THIS WILL TAKE THE APPROPRIATE VALUES THAT HAVE BEEN SELECTED AND CALL THE CREATEPROJECT
            //SCRIPT THAT WILL PRODUCE THE REQUESTED RESULT.
            if (tbSolutionName.Text.Length > 0)
            {
                solutionLessExt = tbSolutionName.Text.Substring(0, length: (tbSolutionName.Text.Length - 4));
            }
            else
            {
                solutionLessExt = tbProjectName.Text;
            }
            if (cboUnitTestingPlatform.SelectedItem != null)
            {
                unitTestingSelected = (AvailableDotNetNewTemplate)cboUnitTestingPlatform.SelectedItem;

            }

            string[] ProcessArguments;
            ProcessArguments = new string[] { tbCreationPath.Text, solutionLessExt, tbProjectName.Text, cboNetProjectType.SelectedValue.ToString(), cboNetVersion.SelectedValue.ToString(), "C#", ckbuseCleanPattern.Checked == true ? "true" : "false", unitTestingSelected.ShortName != "" ? unitTestingSelected.ShortName : "None", ckbCreatedbContext.Checked ? "true" : "false", dbContextCreateConnectionString, dbScaffoldArguments, databaseCreationConnectionString };

            string retMessage = string.Empty;
            int returnvalue = 0;
            tbStatusUpdate.Text = "Starting Project Creation...";
            Application.DoEvents();
            returnvalue = _DotNetTemplateService.CreateProject(ProcessArguments).Result;

            switch (returnvalue)
            {
                case 1:
                    //everything went off without a problem
                    retMessage = $"";
                    retMessage += "************************************************************************ ";
                    retMessage += "The Solution and Project and support files defined were created successfully";
                    retMessage += "************************************************************************";
                    retMessage += "";
                    break;
                case 101:
                    retMessage = $"The Solution Area Directory {tbCreationPath.Text} was not found or could not be accessed.  The dotNet creation script cannot continue";
                    break;
                case 150:
                    retMessage = "An error occurred attempting to alter the Program.cs file to include supported libraries.";
                    break;
                case 999:
                    retMessage = "An unexpected error has occurred";
                    break;
            }


            //lblInfoText.Text = retMessage;
            tbStatusUpdate.Text += Environment.NewLine + Environment.NewLine + retMessage;
            //MessageBox.Show(retMessage, "DotNet Cli Project Creation", MessageBoxButtons.OK);

            Cursor.Current = Cursors.Default;
        }

        private void btnCustomizeSolName_Click(object sender, EventArgs e)
        {
            tbSolutionName.Enabled = true;
            tbSolutionName.BackColor = Color.White;
        }

        private void cboUnitTestingPlatform_DropDown(object sender, EventArgs e)
        {
            AdjustComboBoxDropDownWidth(cboUnitTestingPlatform);
        }

        private void cbIncludeUnitTesting_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIncludeUnitTesting.Checked)
            {
                cboUnitTestingPlatform.Enabled = true;
            }
            else
            {
                cboUnitTestingPlatform.SelectedIndex = 0;
                cboUnitTestingPlatform.Enabled = false;
            }
        }

        private void cbTrustedConnection_CheckedChanged(object sender, EventArgs e)
        {
            if (!cbTrustedConnection.Checked)
            {
                grpSQLAccountInfo.Visible = true;
            }
            else
            {
                grpSQLAccountInfo.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbProjectName.Text == String.Empty)
            {
                MessageBox.Show("Before setting up connection, fill-in project name below;");

            }
            this.Width = 575;
            sptContainer.Visible = true;
        }

        private void btnSaveConnectionString_Click(object sender, EventArgs e)
        {
            string provider = "Microsoft.EntityFrameworkCore.SqlServer";
            string outputDir = tbCreationPath.Text + "\\" + tbProjectName.Text + "\\Src\\INFRASTRUCTURE\\" + tbProjectName.Text + ".Persistence\\DatabaseContext\\";
            string server = tbSQLServerName.Text;
            string userId = tbSqlUserName.Text;
            string password = tbSQLPassword.Text;
            string databaseName = tbSQLServerDatabaseName.Text;
            //TODO: CODE CONNECTION STRING SAVE
            if (cbTrustedConnection.Checked == false)
            {
                if (tbSqlUserName.Text == String.Empty || tbSQLPassword.Text == String.Empty)
                {
                    MessageBox.Show("Please provide missing values for Username and password in your sql connection;");
                    return;
                }
                else
                {
                    databaseCreationConnectionString = $"Server={server};User Id={userId};Password={password}";
                    dbContextCreateConnectionString = $"Server={server};Database={databaseName};User Id={userId};Password={password};";
                }

            }
            else
            {
                //its a trusted connection
                databaseCreationConnectionString = $"Server={server};Integrated Security=true;";
                dbContextCreateConnectionString = $"Server={server};Database={databaseName};Integrated Security=true;";

            }




            dbScaffoldArguments = $"provider={provider};outputDir={outputDir}";

            //SaveAppSetting(tbProjectName.Text + "-databaseconn", databaseCreationConnectionString);
            SaveAppSetting(tbProjectName.Text, dbContextCreateConnectionString);




            sptContainer.Visible = false;
        }

        static void SaveAppSetting(string key, string value)
        {
            // Open the configuration file
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Check if the key exists, then update or add it
            if (config.AppSettings.Settings[key] != null)
            {
                config.AppSettings.Settings[key].Value = value;
            }
            else
            {
                config.AppSettings.Settings.Add(key, value);
            }

            // Save the changes and refresh the section
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private void btnCancelUpdateConnectionString_Click(object sender, EventArgs e)
        {
            sptContainer.Visible = false;
        }

        private void ckbCreatedbContext_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbCreatedbContext.Checked)
            {
                btnDefineConnString.Visible = true;
            }
            else
            {
                btnDefineConnString.Visible = false;
            }
        }



        private string[] FormatConfigurationText(string values)
        {
            string[] result = values.Split(";");
            result[0] = result[0].Replace("imapserver=", "").Replace("Server=", "");
            result[1] = result[1].Replace("Database=", "");

            return result;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sAttr = ConfigurationManager.AppSettings.Get(listBox1.SelectedIndex);
            string[] values = FormatConfigurationText(sAttr);
            if (values.Length > 0)
            {
                tbSQLServerName.Text = values[0];
                tbSQLServerDatabaseName.Text = values[1];
            }
            else
            {
                tbSQLServerName.Text = "";
                tbSQLServerDatabaseName.Text = "";
                tbSqlUserName.Text = "";
                tbSQLPassword.Text = "";
            }
        }


        private void btnCancelUpdateConnectionString_Click_2(object sender, EventArgs e)
        {
            this.Width = 515;
            sptContainer.Visible = false;
        }

        private void btnSaveConnectionString_Click_1(object sender, EventArgs e)
        {
            string provider = "Microsoft.EntityFrameworkCore.SqlServer";
            string outputDir = tbCreationPath.Text + "\\" + tbProjectName.Text + "\\Src\\INFRASTRUCTURE\\" + tbProjectName.Text + ".Persistence\\DatabaseContext\\";
            string server = tbSQLServerName.Text;
            string userId = tbSqlUserName.Text;
            string password = tbSQLPassword.Text;
            string databaseName = tbSQLServerDatabaseName.Text;
            //TODO: CODE CONNECTION STRING SAVE
            if (cbTrustedConnection.Checked == false)
            {
                if (tbSqlUserName.Text == String.Empty || tbSQLPassword.Text == String.Empty)
                {
                    MessageBox.Show("Please provide missing values for Username and password in your sql connection;");
                    return;
                }
                else
                {
                    databaseCreationConnectionString = $"Server={server};User Id={userId};Password={password}";
                    dbContextCreateConnectionString = $"Server={server};Database={databaseName};User Id={userId};Password={password};";
                }

            }
            else
            {
                //its a trusted connection
                databaseCreationConnectionString = $"Server={server};Integrated Security=true;";
                dbContextCreateConnectionString = $"Server={server};Database={databaseName};Integrated Security=true;";

            }




            dbScaffoldArguments = $"provider={provider};outputDir={outputDir}";

            //SaveAppSetting(tbProjectName.Text + "-databaseconn", databaseCreationConnectionString);
            SaveAppSetting(tbProjectName.Text, dbContextCreateConnectionString);




            sptContainer.Visible = false;
        }
    }
}
