$filepath = "F:\_playground\DefaultNew_mvcSol\DefaultNew_mvc_Project\DefaultNew_mvc_Project\Program.cs"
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
    
 try {
        (Get-Content -Path $filePath) -replace $AddAppDBContextsearchtext, $AddAppDBContextReplace | Set-Content -Path $filePath
    }
    catch {
        Write-Error "An error occurred: $_"
    }    

        <#$UsingFirstLine = 1
        foreach ($line in $fileContent) 
        {
            # Process each line
            if ($line -contains "Using" -and $UsingFirstLine -eq 1)
            {
                $newLine = $line -replace "Using", "#region USING STATEMENTS Using"
                $line= $newLine
                $UsingFirstLine = $UsingFirstLine + 1
            }
            else
            {
                if($line -notcontains "Using" -and $UsingFirstLine -gt 1)
                {
                    $newLine = $line -replace $_, $_ + "#endregion"
                }               
            }
        }
       
        #>