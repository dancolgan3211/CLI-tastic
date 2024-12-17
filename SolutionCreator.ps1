param (
 	[Parameter(Mandatory=$true)]
 	[string]$ProjectSolutionArea,

 	[Parameter(Mandatory=$true)]
 	[string]$ProjectSolutionName,

  	[Parameter(Mandatory=$true)]
 	[string]$ProjectName,

  	[Parameter(Mandatory=$true)]
 	[string]$ProjectType,

   	[Parameter(Mandatory=$true)]
 	[string]$Framework,

    [Parameter(Mandatory=$true)]
 	[string]$ProjectLanguage
 )

    echo off
    $AreaExists = Test-Path $ProjectSolutionArea
    if ($AreaExists="True") 
    {
        mkdir $ProjectAreaPath\$ProjectSolutionName
        mkdir $ProjectAreaPath\$ProjectSolutionName\$ProjectName
        <#$set $ProjectFolder=$ProjectAreaPath\$ProjectSolutionName\$ProjectName#>

        cd $ProjectAreaPath\$ProjectSolutionName

        dotnet new sln -n $SolutionName


        cd $ProjectAreaPath\$ProjectSolutionName\$ProjectName
        dotnet new $ProjectType -n $ProjectName --framework $Framework -lang $ProjectLanguage

        cd $ProjectAreaPath\$ProjectSolutionName
        dotnet sln $SolutionName".sln" add $ProjectAreaPath\$ProjectSolutionName\$ProjectName\$ProjectName


        cd $ProjectAreaPath\$ProjectSolutionName\$ProjectName\$ProjectName

        if ($ProjectType -in ('console','web','webapi','mvc'))
        {
            dotnet add $ProjectName".csproj" package Microsoft.Extensions.Logging.Abstractions
            dotnet add $ProjectName".csproj" package Newtonsoft.Json
            dotnet add $ProjectName".csproj" package Microsoft.AspNetCore.Identity.UI
            dotnet add $ProjectName".csproj" package Microsoft.AspNetCore.Identity.EntityFrameworkCore
            dotnet add $ProjectName".csproj" package Microsoft.EntityFrameworkCore.SqlServer
            dotnet add $ProjectName".csproj" package Microsoft.EntityFrameworkCore.Tools
            dotnet add $ProjectName".csproj" package Microsoft.EntityFrameworkCore.Design
        }
        
        $currentDate = Get-Date
        $formattedDate = $currentDate.ToString("MM-dd-yyyy")
        <# ADD NEW LOGGER FOR DI #>

        $AddLoggersearchtext = [regex]::Escape('var builder = WebApplication.CreateBuilder(args);')
        $AddLoggerreplacementText = "
        #region USING STATEMENTS
            using Microsoft.EntityFrameworkCore;
        #endregion

        var builder = WebApplication.CreateBuilder(args);

        #region CREATE THE LOGGER AND ADD IT
            //==================================================
            //*CSOFT $formattedDate 
            //      LOGGING SERVICES FOR APPLICATION;
            //==================================================
            var logger = LoggerFactory.Create(options => { }).CreateLogger(`"" + $ProjectName + "`");
            builder.Services.AddSingleton(logger);
        #endregion"


        try {
            (Get-Content -Path $filePath) -replace $AddLoggersearchtext, $AddLoggerreplacementText | Set-Content -Path $filePath
        }
        catch {
            Write-Error "An error occurred: $_"
            exit 999
        }    
    
            $AddAppDBContextsearchtext = [regex]::Escape('builder.Services.AddControllersWithViews();')
    
            $AddAppDBContextReplace = "builder.Services.AddControllersWithViews();

        #region APPLICATION DBCONTEXT
            //==================================================
            //*CSOFT $formattedDate 
            //      ADDING DBCONTEXT BASELINE FOR APP;
            //==================================================
            var connectionString = builder.Configuration.GetConnectionString(`"DefaultConnection`") ?? throw new InvalidOperationException(`"Connection string 'DefaultConnection' not found.`");

            //TODO: `"DEVELOPER WILL NEED TO CREATE THE OBJECT YET FOR DBCONTEXT`"
            builder.Services.AddDbContext<ApplicationDbContext>
            (
                options =>
                    options.UseSqlServer(connectionString)
            );
        #endregion"
    
        try 
        {
            (Get-Content -Path $filePath) -replace $AddAppDBContextsearchtext, $AddAppDBContextReplace | Set-Content -Path $filePath
        }
        catch 
        {
            Write-Error "An error occurred: $_"
            exit 999
        }    

        exit 1    
    } 
    else
    {
        exit 999  
    }
    



<#
$ProjectAreaPath = "F:\_playground"
cd $ProjectAreaPath
$ProjectSolutionName = "DansSolution"
$ProjectName="MyProject"
$ProjectType = "console"
$Framework = "net9.0"






#>