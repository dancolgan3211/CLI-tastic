using DNC_FE.Models.Interfaces;
using DNC_FE.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Windows.Forms;

namespace DNC_FE
{
    public partial class MainForm : Form
    {
        public bool isSolutionNameEnabled;
        private DotNetCli_Tool_Service _DotNetTemplateService;
        private List<string> _DotNetVersions;
        private List<AvailableDotNetNewTemplate> _DotNetNewTemplateList;
        private List<AvailableDotNetNewTemplate> _UnitTestingOptions;
        public MainForm(IServiceProvider objServiceProvider)
        {
            _DotNetTemplateService = (DotNetCli_Tool_Service?)objServiceProvider.GetService<DotNetCli_Tool_Service>();
            _DotNetNewTemplateList = _DotNetTemplateService.GetAllDotNetNewTemplates();
            _DotNetVersions = _DotNetTemplateService.GetDotNetVersions();
            _UnitTestingOptions = _DotNetTemplateService.GetUnitTestingPlatforms(_DotNetNewTemplateList);
            InitializeComponent();
            isSolutionNameEnabled = tbSolutionName.Enabled;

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

            this.Width = 507;
            btnDefineConnString.Visible = false;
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
            ProcessArguments = new string[] { tbCreationPath.Text, solutionLessExt, tbProjectName.Text, cboNetProjectType.SelectedValue.ToString(), cboNetVersion.SelectedValue.ToString(), "C#", ckbuseCleanPattern.Checked == true ? "true" : "false", unitTestingSelected.ShortName != "" ? unitTestingSelected.ShortName : "None" };

            string retMessage = string.Empty;
            int returnvalue = 0;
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

            MessageBox.Show(retMessage, "DotNet Cli Project Creation", MessageBoxButtons.OK);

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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!ckbCreatedbContext.Checked)
            {
                groupBox2.Visible = false;
            }
            else
            {
                groupBox2.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            sptContainer.Visible = true;
        }

        private void btnSaveConnectionString_Click(object sender, EventArgs e)
        {
            //TODO: CODE CONNECTION STRING SAVE
            sptContainer.Visible = false;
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

    }
}
