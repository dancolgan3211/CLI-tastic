using DNC_FE.Models.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
/*
    ======================================================
    Developer:   D. Colgan
    Date:        12/15/2024
    Purpose: 
    Function gathers the necessary attributes to pass to 
    the microsoft dotnet new command line (CLI)
    line utiliy to automate the creation of development
    projects

    function: CreateProject
        12/17/24: TODO: Add selection and entry of nuGet
                  packages on screen.
    function: GetAllDotNetNewTemplates
        12/17/24: BUG - some template information from the
                  utility isn't being consumed properl into
                  the drop down list.  The "project types"
                  are failing on createproject
    function: ExecuteCommand
    function: AddNuGetPackages

    =======================================================
*/

namespace DNC_FE.Services
{
    public class DotNetCli_Tool_Service : iAvailDotNetNewTemplate
    {
       
        #region 'VARIABLES'
        public string currentProcessText {  get; set; }
        private string projectSolutionArea {  get; set; }
        private string projectSolutionName { get; set; }
        private string projectName { get; set; }
        private string projectType { get; set; }
        private string framework { get; set; }
        private string projectLanguage { get; set; }
        private bool UseCleanPattern { get; set; }
        private string projectUnitTestingPlatform { get; set; }
        private string projectAreaPath { get; set; }
        private string solutionName  { get; set; }
        private string filePath { get; set; }
        private string currentPath { get; set; }
        private string sourcePath  { get; set; }
        private string testingPath { get; set; }
        private bool CreateDBContext { get; set; }
        private string DBScaffoldConnection { get; set; }
        private string DBScaffoldParams { get; set; }
        private string dbContextCreateConnection { get; set; }
        private string databaseCreateConnection { get; set; }
        public string UpdateStatusText { get; set; } = string.Empty;
        
        public void UpdateUIStatus(string updateText, int level)
        {
            switch (level)
            {
                case 0:
                    UpdateStatusText = UpdateStatusText.Length != 0 ? UpdateStatusText + Environment.NewLine + "  " + updateText : "  " + updateText;
                    break;
                case 1:
                    UpdateStatusText = UpdateStatusText.Length != 0 ? UpdateStatusText + Environment.NewLine + "  ...." + updateText : "  ...." + updateText;
                    break;
                case 2:
                    UpdateStatusText = UpdateStatusText.Length != 0 ? UpdateStatusText + Environment.NewLine + "      ...." + updateText : "      ...." + updateText;
                    break;
            }
            
            MainForm.UpdateStatusText(UpdateStatusText);

        }
        public MainForm MainForm { get; set; }
        #endregion
        public bool CreateSolution()
        {



            //CREATES THE FOLDER FOR THE OVERALL STORAGE USING THE SOLUTIONNAME 
            UpdateUIStatus("Creating Solution", 1);
            currentPath = Directory.CreateDirectory(Path.Combine(projectAreaPath, projectSolutionName)).FullName;
            Directory.SetCurrentDirectory(currentPath);
            ExecuteCommand($"dotnet new sln -n {solutionName}");
            Directory.SetCurrentDirectory(currentPath);
            sourcePath = Path.Combine(projectAreaPath,projectSolutionName);
            UpdateUIStatus("Solution Created", 1);
            return true;
        }
        
        public bool CreateParentFoldersForCleanPattern()
        {
            Application.DoEvents();
            UpdateUIStatus("Creating 'SRC' folder for clean pattern", 1);
            Application.DoEvents();
            currentPath = Directory.CreateDirectory(Path.Combine(projectAreaPath, projectSolutionName, "SRC")).FullName;
            sourcePath = Path.Combine(projectAreaPath, projectSolutionName, "SRC");
            Application.DoEvents();
            UpdateUIStatus("Creating 'TEST' folder for clean pattern", 1);
            Application.DoEvents();
            testingPath = Directory.CreateDirectory(Path.Combine(projectAreaPath, projectSolutionName, "TEST")).FullName;
            return true;
        }

        public bool CreateAPIProjectForCleanPattern()
        {
            UpdateUIStatus("Creating API Project", 1);
            
            currentPath = Directory.CreateDirectory(Path.Combine(currentPath, "API")).FullName;
            Directory.SetCurrentDirectory(currentPath);
            ExecuteCommand($"dotnet new webapi -n {projectName + ".API"} -controllers -lang {projectLanguage}");

            UpdateUIStatus("adding API Project to Solution", 2);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\API\\" + projectName + ".api\\" + projectName + ".api.csproj");

            UpdateUIStatus("adding NuGet Packages for API Project", 2);
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".api", projectName + ".api.csproj"), "API");

            return true;
        }

        public bool CreateCoreProjectsForCleanPattern()
        {
            UpdateUIStatus("adding Core Projects", 1);
            currentPath = Directory.CreateDirectory(Path.Combine(sourcePath, "CORE")).FullName;
            Directory.SetCurrentDirectory(currentPath);
            ExecuteCommand($"dotnet new classlib -n {projectName + ".APPLICATION"} -lang {projectLanguage}");
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".Application", projectName + ".application.csproj"), "APPLICATION");
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\CORE\\" + projectName + ".application\\" + projectName + ".application.csproj");
            ExecuteCommand($"dotnet new classlib -n {projectName + ".DOMAIN"} -lang {projectLanguage}");
            UpdateUIStatus("adding NuGet packages for Core Projects", 2);
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".domain", projectName + ".domain.csproj"), "DOMAIN");
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\CORE\\" + projectName + ".domain\\" + projectName + ".domain.csproj");
            UpdateUIStatus("adding Core Projects to solution", 2);
            return true;
        }
        static bool DatabaseExists(string connectionString, string databaseName)
        {
            string query = $"SELECT database_id FROM sys.databases WHERE Name = @databaseName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@databaseName", databaseName);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        return result != null;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message}");
                        return false;
                    }
                }
            }
        }
        public bool CreateInfrastructureProjectsForCleanPattern()
        {
            UpdateUIStatus("Creating Infrastructure Solution Folder", 2);
            currentPath = Directory.CreateDirectory(Path.Combine(sourcePath, "INFRASTRUCTURE")).FullName;
            UpdateUIStatus($"Creating {projectName}.infrastructure.csproj",3);
            Directory.SetCurrentDirectory(currentPath);
            ExecuteCommand($"dotnet new classlib -n {projectName + ".Infrastructure"} -lang {projectLanguage}");
            UpdateUIStatus($"{projectName}.infrastructure.csproj created successfully", 3);
            UpdateUIStatus($"Adding default Nuget packages for {projectName}.infrastructure.csproj", 3);
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".infrastructure", projectName + ".infrastructure.csproj"), "INFRASTRUCTURE");
            UpdateUIStatus($"adding {projectName}.infrastructure.csproj to the solution", 3);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\INFRASTRUCTURE\\" + projectName + ".infrastructure\\" + projectName + ".infrastructure.csproj");
            UpdateUIStatus($"Creating {projectName}.persistence.csproj", 3);
            ExecuteCommand($"dotnet new classlib -n {projectName + ".Persistence"} -lang {projectLanguage}");
            UpdateUIStatus($"{projectName}.persistence.csproj created successfully", 3);
            UpdateUIStatus($"adding default Nuget packages for {projectName}.persistence.csproj", 3);
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".persistence", projectName + ".persistence.csproj"), "PERSISTENCE");
            UpdateUIStatus($"adding {projectName}.persistence.csproj to the solution", 3);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\INFRASTRUCTURE\\" + projectName + ".Persistence\\" + projectName + ".persistence.csproj");

            if (CreateDBContext)
            {
                UpdateUIStatus($"Beginning Context Creation file create", 2);
                string outputDir = Directory.CreateDirectory(projectAreaPath + "\\" + projectSolutionName + "\\Src\\INFRASTRUCTURE\\" + projectName + ".Persistence\\DatabaseContext").FullName;
                string CreateDir = outputDir.Replace("\\DatabaseContext", "");
                string[] ConnectionArguments = dbContextCreateConnection.Split(";");
                string[] ScaffoldArguments = DBScaffoldConnection.Split(";");
                string dbName = ConnectionArguments[1].Replace("Database=", "");
                string provider = ScaffoldArguments[0].Replace("provider=", "");

                if (DatabaseExists(databaseCreateConnection, dbName))
                {
                    Console.WriteLine("Database exists. Connecting...");

                    Console.WriteLine($"dotnet ef dbcontext scaffold \"{dbContextCreateConnection}\" -o {outputDir} -c {projectName}DbContext {provider}");
                    ExecuteCommand($"dotnet ef dbcontext scaffold \"{dbContextCreateConnection}\" -o {outputDir} -c {projectName}DbContext {provider}");
                    //var processInfo = new ProcessStartInfo
                    //{
                    //    FileName = "dotnet",
                    //    Arguments = $"ef dbcontext scaffold \"{dbContextCreateConnection}\" {provider} -o {outputDir}",
                    //    RedirectStandardOutput = true,
                    //    RedirectStandardError = true,
                    //    UseShellExecute = false,
                    //    CreateNoWindow = true
                    //};
                    //try
                    //{
                    //    using (var process = new Process())
                    //    {
                    //        process.StartInfo = processInfo;
                    //        process.OutputDataReceived += (sender, args) => Console.WriteLine(args.Data);
                    //        process.ErrorDataReceived += (sender, args) => Console.WriteLine(args.Data);

                    //        process.Start();
                    //        process.BeginOutputReadLine();
                    //        process.BeginErrorReadLine();
                    //        process.WaitForExit();
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    MessageBox.Show("Error creating Scaffold:" + ex.Message.ToString());
                    //}

                }
                else
                {
                    UpdateUIStatus($"Creating database {dbName} on sql server", 3);
                    using (SqlConnection connection = new SqlConnection(databaseCreateConnection))
                    {
                        try
                        {
                            connection.Open();
                            string createDbQuery = $"CREATE DATABASE {dbName}";

                            using (SqlCommand command = new SqlCommand(createDbQuery, connection))
                            {
                                command.ExecuteNonQuery();
                                //Console.WriteLine($"Database '{dbName}' created successfully.");
                                UpdateUIStatus($"database created successfully", 3);
                            }

                            Directory.SetCurrentDirectory(projectAreaPath + "\\" + projectSolutionName + "\\Src\\INFRASTRUCTURE\\" + projectName + ".Persistence\\");
                            //Console.WriteLine($"dotnet ef dbcontext scaffold \"{dbContextCreateConnection}\" -o {outputDir} -c {projectName}DbContext {provider}");
                            string projectnamePath = projectAreaPath + "\\" + projectSolutionName + "\\Src\\INFRASTRUCTURE\\" + projectName + ".Persistence.csproj";
                            UpdateUIStatus($"creating dbcontext (scaffolding) and adding to {outputDir}", 3);
                            ExecuteCommand($"dotnet ef dbcontext scaffold \"{dbContextCreateConnection} \" {provider} -o {outputDir} -p {projectName + ".Persistence.csproj"}  -c {projectName}DbContext");
                            UpdateUIStatus($"database scaffolding created successfully", 3);
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("The dbContext file could not be created please see messages in output.");
                            Console.WriteLine($"An error occurred: {ex.Message}");
                        }
                    }
                }

            }
            return true;
        }

        public bool CreateUIProjectsForCleanPattern()
        {
            UpdateUIStatus($"creating {projectName}.ui.csproj", 2);
            currentPath = Directory.CreateDirectory(Path.Combine(sourcePath, "UI")).FullName;
            Directory.SetCurrentDirectory(currentPath);
            ExecuteCommand($"dotnet new {projectType} -n {projectName + ".UI"} -lang {projectLanguage}");
            UpdateUIStatus($"{projectName}.ui.csproj created successfully", 3);
            UpdateUIStatus($"adding default Nuget packages to {projectName}.UI.csproj", 3);
            AddNuGetPackages(Path.Combine(currentPath, projectName + ".UI", projectName + ".UI.csproj"), "UI");
            UpdateUIStatus($"adding {projectName}.ui.csproj to the solution", 3);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\Src\\UI\\" + projectName + ".UI\\" + projectName + ".UI.csproj");
            UpdateUIStatus($"successfully added {projectName}.ui.csproj to the solution", 3);
            return true;
        }

        public bool CreateUnitTestProjectsForCleanPattern()
        {
            UpdateUIStatus($"creating {projectName}.application.testing.csproj", 2);
            ExecuteCommand($"dotnet new {projectUnitTestingPlatform} -n {projectName + ".application.testing"} -lang {projectLanguage}");
            UpdateUIStatus($"successfully created {projectName}.application.testing.csproj", 3);
            UpdateUIStatus($"adding {projectName}.application.Testing.csproj to the solution", 3);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\TEST\\" + projectName + ".application.testing\\" + projectName + ".application.testing.csproj");
            UpdateUIStatus($"successfully added {projectName}.application.Testing.csproj to the solution", 3);
            UpdateUIStatus($"creating {projectName}.persistence.integrationTests.csproj", 3);
            ExecuteCommand($"dotnet new {projectUnitTestingPlatform} -n {projectName + ".persistence.integrationTests"} -lang {projectLanguage}");
            UpdateUIStatus($"successfully created {projectName}.persistence.integrationTests.csproj", 3);
            UpdateUIStatus($"adding {projectName}.persistence.integrationTests.csproj to the solution", 3);
            ExecuteCommand($"dotnet sln " + projectAreaPath + "\\" + projectSolutionName + "\\" + solutionName + ".sln add " + projectAreaPath + "\\" + projectSolutionName + "\\TEST\\" + projectName + ".persistence.integrationtests\\" + projectName + ".persistence.integrationtests.csproj");
            UpdateUIStatus($"successfully added {projectName}.persistence.integrationTests.csproj to the solution", 3);
            return true;
        }
        public async Task<int> CreateProject(string[] args)
        {
            UpdateUIStatus("Beginning Creation", 0);
            
            if (args.Length < 8)
            {
                Console.WriteLine("Please provide all required parameters.");

                return 101;
            }

            // ========================================
            // SET FROM ARGUMENTS
            // ========================================
            projectSolutionArea = args[0];
            projectSolutionName = args[1];
            projectName = args[2];
            projectType = args[3];
            framework = args[4];
            framework = $"net{framework}";
            projectLanguage = args[5];
            UseCleanPattern = args[6] == "true" ? true : false;
            projectUnitTestingPlatform = args[7];
            CreateDBContext = args[8] == "true" ? true : false;
            dbContextCreateConnection = args[9];
            DBScaffoldConnection = args[10];
            databaseCreateConnection = args[11];
            projectAreaPath = projectSolutionArea; 
            solutionName = projectSolutionName;
            filePath = Path.Combine(projectAreaPath, projectSolutionName, projectName, $"{projectName}.csproj");

            
            if (Directory.Exists(projectSolutionArea))
            {
                if (UseCleanPattern)
                {
                    var SolutionSuccess = CreateSolution();
                    if (SolutionSuccess)
                    {
                        
                        var ParentSuccess = CreateParentFoldersForCleanPattern();
                        if (ParentSuccess)
                        {
                            //SET IT BACK TO SRC TO ADD API SECTION
                            Directory.SetCurrentDirectory(sourcePath);
                            CreateAPIProjectForCleanPattern();
                            

                            //SET IT BACK TO SRC TO ADD CORE SECTION
                            Directory.SetCurrentDirectory(sourcePath);
                            CreateCoreProjectsForCleanPattern();

                            //SET IT BACK TO SRC TO ADD INFRASTRUCTURE SECTION
                            Directory.SetCurrentDirectory(sourcePath);
                            CreateInfrastructureProjectsForCleanPattern();

                            //SET IT BACK TO SRC TO ADD UI SECTION
                            Directory.SetCurrentDirectory(sourcePath);
                            CreateUIProjectsForCleanPattern();

                            //DEVELOPER WILL ADD PACKAGES FOR WHATEVER IS NEEDED - STANDARD PACKAGES CAN BE ADDED
                            //WHEN DISCOVERED ABSOLUTELY NECESSARY

                            currentPath = testingPath;
                            Directory.SetCurrentDirectory(currentPath);
                            if (projectUnitTestingPlatform != null)
                            {
                                CreateUnitTestProjectsForCleanPattern();
                            }
                        }
                    }

                }
                else
                {
                    //CREATES THE FOLDER FOR THE OVERALL STORAGE USING THE SOLUTIONNAME 
                    Directory.CreateDirectory(Path.Combine(projectAreaPath, projectSolutionName + "SOL"));
                    //SETS THE CURRENT DIRECTORY THERE...
                    Directory.SetCurrentDirectory(Path.Combine(projectAreaPath, projectSolutionName + "SOL"));
                    //NOW CREATES THE FOLDER INSIDE IT FOR THE PROJECT ITSELF
                    Directory.CreateDirectory(Path.Combine(projectAreaPath, projectSolutionName + "sol", projectName + "Proj"));
                    //SETS THE CURRENT DIRECTORY THERE...
                    Directory.SetCurrentDirectory(Path.Combine(projectAreaPath, projectSolutionName + "SOL"));
                    //WE ARE STILL IN THE OVERALL STORAGE FOLDER AS CURRENT FOLDER WHICH IS WHERE THE SOLUTION
                    //SHOULD RESIDE... CREATE THE SOLUTION
                    ExecuteCommand($"dotnet new sln -n {solutionName}");
                    //NOW SET THE CURRENT DIRECTORY TO THE PROJECT FOLDER INSIDE THE OVERALL STORAGE
                    Directory.SetCurrentDirectory(Path.Combine(projectAreaPath, projectSolutionName + "sol", projectName + "Proj"));
                    //EXECUTE THE CREATION OF THE NEW PROJECT IN THAT FOLDER
                    ExecuteCommand($"dotnet new {projectType} -n {projectName} --framework {framework} -lang {projectLanguage}");
                    //NOW SET THE CURRENT FOLDER BACK TO THE OVERAL SOLUTION/STORAGE FOLDER
                    Directory.SetCurrentDirectory(Path.Combine(projectAreaPath, projectSolutionName + "SOL"));
                    //AND ADD THE NEWLY CREATED PROJECT INTO THE SOLUTION FILE
                    ExecuteCommand($"dotnet sln {solutionName}.sln add {Path.Combine(projectAreaPath, projectSolutionName + "sol", projectName + "Proj", projectName, projectName + ".csproj")}");
                    //LASTLY SET THE CURRENT DIRECTORY BACK TO THE LOCATION OF THE CSPROJ FILE SO NUGET CAN ADD WHAT IT HAS
                    Directory.SetCurrentDirectory(Path.Combine(projectAreaPath, projectSolutionName + "sol", projectName + "Proj", projectName));
                    if (projectType == "console" || projectType == "web" || projectType == "webapi" || projectType == "mvc")
                    {
                        AddNuGetPackages(projectName);
                    }
                    projectSolutionName = projectSolutionName + "SOL";
                }

                //========================================================================================================
                //WHETHER OR NOT WE ARE USING CLEAN PATTERN OR NOT WE WILL USE THE UI PROJECT TO BASELINE THE PROGRAM.CS
                //========================================================================================================
                UpdateUIStatus($"updating {projectName}.UI.csproj 'Program.cs' file", 2);
                string formattedDate = DateTime.Now.ToString("MM-dd-yyyy");
                string addLoggerSearchText = Regex.Escape("var builder = WebApplication.CreateBuilder(args);");
                string addLoggerReplacementText = $@"
                #region USING STATEMENTS
                    using Microsoft.EntityFrameworkCore;
                #endregion

                var builder = WebApplication.CreateBuilder(args);

                #region CREATE THE LOGGER AND ADD IT
                //==================================================
                //*CSOFT {formattedDate} 
                //      LOGGING SERVICES FOR APPLICATION;
                //==================================================
                var logger = LoggerFactory.Create(options => {{ }}).CreateLogger(""{projectName}"");
                builder.Services.AddSingleton(logger);
                #endregion
                ";

                try
                {
                    if (UseCleanPattern == false)
                    {
                        filePath = Path.Combine(projectAreaPath, projectSolutionName, projectName, projectName, "Program.cs").ToString();
                        ReplaceInFile(filePath, addLoggerSearchText, addLoggerReplacementText);
                    }
                    else
                    {
                        filePath = Path.Combine(projectAreaPath, projectSolutionName, "Src", "UI", projectName + ".UI", "Program.cs").ToString();
                        ReplaceInFile(filePath, addLoggerSearchText, addLoggerReplacementText);
                    }
                    
                    string addAppDbContextSearchText = Regex.Escape("builder.Services.AddControllersWithViews();");
                    string addAppDbContextReplacementText = $@"
                        builder.Services.AddControllersWithViews();

                        //#region APPLICATION DBCONTEXT
                        //==================================================
                        //*CSOFT {formattedDate} 
                        //      ADDING DBCONTEXT BASELINE FOR APP;
                        //==================================================
                        var connectionString = builder.Configuration.GetConnectionString(""DefaultConnection"") ?? throw new InvalidOperationException(""Connection string 'DefaultConnection' not found."");

                        //TODO: ""DEVELOPER WILL NEED TO CREATE THE OBJECT YET FOR DBCONTEXT""
                        builder.Services.AddDbContext<{projectName + "DBContext"}>
                        (
                            options =>
                                options.UseSqlServer(connectionString)
                        );
                        //#endregion

                        ";
                    ReplaceInFile(filePath, addAppDbContextSearchText, addAppDbContextReplacementText);
                    UpdateUIStatus($"successfully updated {projectName}.UI.csproj 'Program.cs' file", 3);

                    UpdateUIStatus($"adding project reference to {projectName}.persistence.csproj to { projectName}.UI.csproj", 3);
                    string PathToReferencedProject = Path.Combine(projectAreaPath, projectName, "SRC", "Infrastructure", projectName + ".persistence", projectName + ".persistence.csproj");
                    string PathToCoreProject = Path.Combine(projectAreaPath, projectName, "SRC", "UI", projectName + ".UI", projectName + ".UI.csproj");
                    ExecuteCommand($"dotnet add {PathToCoreProject} reference {PathToReferencedProject}");
                    UpdateUIStatus($"successfully updated {projectName}.UI.csproj project reference' file", 3);
                    return 1;

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    return 150;
                }
            }
            else
            {
               return 999;
            }

        }


        static List<string> SplitStringIntoColumns(string input, List<int> columnLengths)
        {
            List<string> columns = new List<string>();
            int currentIndex = 0;

            foreach (int length in columnLengths)
            {
                if (currentIndex + length <= input.Length)
                {
                    columns.Add(input.Substring(currentIndex, length).TrimEnd());
                    currentIndex += length;
                }
                else
                {
                    columns.Add(input.Substring(currentIndex));
                    break;
                }
            }

            return columns;
        }
        public List<AvailableDotNetNewTemplate> GetAllDotNetNewTemplates()
        {
            string framework = String.Empty;
            string TemplateName = String.Empty;
            string language = String.Empty;
            string platforms = String.Empty;
            string displayproperty = String.Empty;
            List<int> columnLengths = new List<int>();
            List<AvailableDotNetNewTemplate> templates = new List<AvailableDotNetNewTemplate>();

            AvailableDotNetNewTemplate InitialSelect = new AvailableDotNetNewTemplate();

            InitialSelect.DisplayValueForSelection = "Please Select";

            templates.Add(InitialSelect);

            // Define the columns you want to display -- dotnet new did not work as
            // documented with .net9.0
            //string columns = "Template,ShortName,Language,Tags";

            // Create the process start info
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"new list",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // Start the process
            using (Process process = Process.Start(startInfo))
            {
                // Read the output
                using (System.IO.StreamReader reader = process.StandardOutput)
                {
                    int lineno = 0;
                    string result = (string)reader.ReadToEnd();
                    
                    string[] lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.TrimEntries);
                    foreach (string line in lines)
                    {
                        lineno = lineno + 1;

                        /*
                         * YES THIS IS SHITTY CODING...GET RID OF IT AS SOON AS POSSIBLE 
                        */
                        if (lineno >= 5 && lineno <= 89)
                        {
                            
                           AvailableDotNetNewTemplate DNT = new AvailableDotNetNewTemplate();
                            
                           columnLengths = new List<int> { 42, 28, 12,77 }; // Custom lengths for each column

                            if (line.Length > 0)
                            {



                                List<string> columns = SplitStringIntoColumns(line, columnLengths);


                                TemplateName = columns[0];
                                framework = columns[1];
                                language = columns[2];
                                platforms = columns[3];
                                displayproperty = TemplateName + " | " + framework + " | " + language + " | " + platforms;



                                DNT.TemplateName = TemplateName;
                                DNT.ShortName = framework;
                                DNT.Language = language;
                                DNT.tags = platforms;
                                DNT.DisplayValueForSelection = displayproperty;

                                templates.Add(DNT);
                            }
                        }
                    }
                }
            }
            return templates;
        }

        static void ExecuteCommand(string command)
        {
            try
            {
                var processInfo = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = System.Diagnostics.Process.Start(processInfo))
                {
                    process.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                return;
            }
        }

        public void UpdateLabel(Label label, string newText)
        {
            if (label.InvokeRequired)
            {
                label.Invoke(new MethodInvoker(() => label.Text = newText));
            }
            else
            {
                label.Text = newText;
            }
        }
        static void AddNuGetPackages(string projectName,string projectarea = "")
        {
            string[] packages = Array.Empty<string>();

           switch (projectarea.ToUpper())
            {
                case "":
                    packages = new[]{
                        "Microsoft.Extensions.Logging.Abstractions",
                        "Newtonsoft.Json",
                        "Microsoft.AspNetCore.Identity.UI",
                        "Microsoft.AspNetCore.Identity.EntityFrameworkCore",
                        "Microsoft.EntityFrameworkCore.SqlServer",
                        "Microsoft.EntityFrameworkCore.Tools",
                        "Microsoft.EntityFrameworkCore.Design"
                    };
                    break;
                case "API":
                    packages = new[]{
                        "Newtonsoft.Json",
                        "NSwag.AspNetCore",
                        "AutoMapper",
                        "AutoMapper.Extensions.Microsoft.DependencyInjection",
                        "FluentValidation",
                        "FluentValidation.DependencyInjectionExtensions",
                        "MediateR"
                    };
                    break;
                case "INFRASTRUCTURE":
                    packages = new[]{
                        "Microsoft.Extensions.Options.ConfigurationExtensions",
                        "SendGrid",
                        "SendGrid.Extensions.DependencyInjection"
                    };

                    break;
                case "PERSISTENCE":
                    packages = new[]
                    {
                        "Microsoft.EntityFrameworkCore",
                        "Microsoft.EntityFrameworkCore.SqlServer",
                        "Microsoft.EntityFrameworkCore.Design",
                        "Microsoft.EntityFrameworkCore.Tools"
                    };
                    break;
                default:
                    Console.WriteLine("Unknown type.");
                    break;
            }

            

            foreach (var package in packages)
            {
                ExecuteCommand($"dotnet add {projectName} package {package}");
            }
        }


        public List<string> GetDotNetVersions()
        {
            string path = @"SOFTWARE\Microsoft\NET Framework Setup\NDP";
            List<string> display_framwork_name = new List<string>();
            display_framwork_name.Add("Please Select");
            RegistryKey installed_versions = Registry.LocalMachine.OpenSubKey(path);
            string[] version_names = installed_versions.GetSubKeyNames();

            for (int i = 1; i <= version_names.Length - 1; i++)
            {
                string temp_name = "Microsoft .NET Framework " + version_names[i].ToString() + "  SP" + installed_versions.OpenSubKey(version_names[i]).GetValue("SP");
                display_framwork_name.Add(temp_name);
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"--list-sdks",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // Start the process
            using (Process process = Process.Start(startInfo))
            {
                // Read the output
                using (System.IO.StreamReader reader = process.StandardOutput)
                {
                    string result = (string)reader.ReadToEnd();
                    string[] lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                    foreach (string line in lines)
                    {
                        if (line.Length > 0)
                        {
                            display_framwork_name.Add(line.Substring(0, 3));
                        }
                    }
                }
            }


            return display_framwork_name;
        }
        public List<AvailableDotNetNewTemplate> GetUnitTestingPlatforms(List<AvailableDotNetNewTemplate> AllDotNetProjectTypes)
        {
            List<AvailableDotNetNewTemplate> ReturnValues = new List<AvailableDotNetNewTemplate>();

            AvailableDotNetNewTemplate InitialSelect = new AvailableDotNetNewTemplate();

            InitialSelect.DisplayValueForSelection = "Please Select";

            ReturnValues.Add(InitialSelect);

            foreach (AvailableDotNetNewTemplate template in AllDotNetProjectTypes)
            {
                if (template.TemplateName.Contains("MSTest") || template.TemplateName.Contains("NUnit") || template.TemplateName.Contains("XUnit"))
                {
                    AvailableDotNetNewTemplate DNT = new AvailableDotNetNewTemplate();
                        DNT.TemplateName = template.TemplateName;
                    DNT.ShortName = template.ShortName;
                    DNT.Language = template.Language;
                    DNT.tags = template.tags;
                    DNT.DisplayValueForSelection = template.DisplayValueForSelection;
                    ReturnValues.Add(DNT);
                    
                }
            }

            return ReturnValues;
            
        }

        static void ReplaceInFile(string filePath, string searchText, string replacementText)
        {
            string content = File.ReadAllText(filePath);
            content = Regex.Replace(content, searchText, replacementText);
            File.WriteAllText(filePath, content);
        }

      
    }
}
