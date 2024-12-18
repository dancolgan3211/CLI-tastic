using DNC_FE.Models.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DNC_FE.Services
{
    public class DotNetCli_Tool_Service : iAvailDotNetNewTemplate
    {
        public int CreateProject(string[] args)
        {
            if (args.Length < 6)
            {
                Console.WriteLine("Please provide all required parameters.");
                return 101;
            }

            string projectSolutionArea = args[0];
            string projectSolutionName = args[1];
            string projectName = args[2];
            string projectType = args[3];
            string framework = args[4];
            framework = $"net{framework}";
            string projectLanguage = args[5];

            string projectAreaPath = projectSolutionArea; // Assuming this is set somewhere
            string solutionName = projectSolutionName; // Assuming this is set somewhere
            string filePath = Path.Combine(projectAreaPath, projectSolutionName, projectName, $"{projectName}.csproj");

            if (Directory.Exists(projectSolutionArea))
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
                    filePath = Path.Combine(projectAreaPath, projectSolutionName + "sol", projectName + "Proj", projectName, "Program.cs").ToString();
                    ReplaceInFile(filePath, addLoggerSearchText, addLoggerReplacementText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    return 150;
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
builder.Services.AddDbContext<ApplicationDbContext>
(
    options =>
        options.UseSqlServer(connectionString)
);
//#endregion

";

                try
                {
                    ReplaceInFile(filePath, addAppDbContextSearchText, addAppDbContextReplacementText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    return 150;
                }

                return 1;
            }
            else
            {
               return 999;
            }

        }
        public List<AvailableDotNetNewTemplate> GetAllDotNetNewTemplates()
        {
            List<AvailableDotNetNewTemplate> templates = new List<AvailableDotNetNewTemplate>();
            AvailableDotNetNewTemplate InitialSelect = new AvailableDotNetNewTemplate();
            InitialSelect.DisplayValueForSelection = "Please Select";
            templates.Add(InitialSelect);
            // Define the columns you want to display
            string columns = "Template,ShortName,Language,Tags";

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
                    string[] colsplit = null;
                    string[] lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                    foreach (string line in lines)
                    {
                        lineno = lineno + 1;
                        if (lineno >= 5 && lineno <= 89)
                        {
                            string TemplateName = null;
                            string framework = null;
                            string language = null;
                            string platforms = null;
                            string displayproperty = null;
                            AvailableDotNetNewTemplate DNT = new AvailableDotNetNewTemplate();
                            string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                            if (parts.Length == 4)
                            {
                                TemplateName = parts[0];
                                framework = parts[1];
                                language = parts[2];
                                platforms = parts[3];
                                displayproperty = TemplateName + " | " + framework + " | " + language + " | " + platforms;


                            }
                            else
                            {
                                TemplateName = parts[0] + " " + parts[1] + " " + parts[2];
                                framework = parts[3];
                                language = parts[4];
                                platforms = string.Join("/", parts.Skip(5));
                                displayproperty = TemplateName + " | " + framework + " | " + language + " | " + platforms;

                            }

                            //framework = parts[3];
                            //language = parts[4];
                            //platforms = string.Join("/", parts.Skip(5));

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
            //string columns = "name|shortName|language|tags";
            //// Create a new process to run the dotnet new --list command
            //Process process = new Process();
            //process.StartInfo.FileName = "dotnet";
            //process.StartInfo.Arguments = $"new list -columns<{columns}>";
            //process.StartInfo.RedirectStandardOutput = true;
            //process.StartInfo.UseShellExecute = false;
            //process.StartInfo.CreateNoWindow = true;



            //// Start the process
            //process.Start();

            //// Read the output
            //string output = process.StandardOutput.ReadToEnd();
            ////process.WaitForExit();

            ////// Split the output into lines and add to the list
            ////string[] lines = (string[])output.Split(new[] { Environment.NewLine }, StringSplitOptions.None).Skip(2);
            ////foreach (string line in lines)
            ////{
            ////    if (!string.IsNullOrWhiteSpace(line))
            ////    {
            ////        AvailableDotNetNewTemplate DNT = new AvailableDotNetNewTemplate();
            ////        DNT.TemplateName = line[0].ToString();
            ////        DNT.ShortName = line[1].ToString();
            ////        DNT.Language = line[2].ToString();
            ////        DNT.tags = line[3].ToString();
            ////        templates.Add(DNT);
            ////    }
            ////}

            return templates;
        }

        static void ExecuteCommand(string command)
        {
            var processInfo = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + command)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = System.Diagnostics.Process.Start(processInfo))
            {
                process.WaitForExit();
            }
        }


        static void AddNuGetPackages(string projectName)
        {
            string[] packages = new[]
            {
            "Microsoft.Extensions.Logging.Abstractions",
            "Newtonsoft.Json",
            "Microsoft.AspNetCore.Identity.UI",
            "Microsoft.AspNetCore.Identity.EntityFrameworkCore",
            "Microsoft.EntityFrameworkCore.SqlServer",
            "Microsoft.EntityFrameworkCore.Tools",
            "Microsoft.EntityFrameworkCore.Design"
        };

            foreach (var package in packages)
            {
                ExecuteCommand($"dotnet add {projectName}.csproj package {package}");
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

        static void ReplaceInFile(string filePath, string searchText, string replacementText)
        {
            string content = File.ReadAllText(filePath);
            content = Regex.Replace(content, searchText, replacementText);
            File.WriteAllText(filePath, content);
        }
    }
}
