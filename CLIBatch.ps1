
<# **********************************************#>
<# Author:                  Dan Colgan           #>
<# Date:                    12/16/2024           #>
<# Original Creation:       06/15/2024           #>
<# **********************************************#>
<# Purpose:                                      #>
<# 
    Continuing Refactoring of Batch File to
    minimize the steps to create projects in
    dotnet for the project types and typical 
    tools I use
#>

<# NOTE: THE ONLY LINES THAT WOULD NEED TO CHANGE#>
<# IN UTILIZING THIS BATCH ARE HIGHLIGHTED BELOW #>

<# ITEM 1: THE PATH TO THE GENERAL LOCAL CODE    #>
<# AREA WHERE YOU WANT PROJECTS created          #>
$SolutionDir = "F:\_playground"

<# ITEM 2: TYPE OF .NET TEMPLATE TO USE          
    This is not an exhaustive list. please see
    https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-new
    for all options

    options:
    "console", "classlib","wpf","wpflib"
    "wpfcustomcontrollib","wpfusercontrollib",
    "winforms", "winformslib","worker","mstest",
    "mstest-class","nunit", "nunit-test", "xunit",
    "razorcomponent","page", "viewimports",
    "viewstart","blazor", "blazorwasm", "web"
    "razorclasslib", "webapi", "webapiaot",
    "apiController", "sln", "editorconfig",
    "toolmanifest", "webconfig"
#>
$ProjectType1 = "mvc"


<# ITEM 3: NAME OF YOUR Solution                 #>
$SolutionName = "DefaultNew_" + $ProjectType1 + "Sol"

<# ITEM 4: NAME OF YOUR PROJECT                  #>
$ProjectName1 = "DefaultNew_" + $ProjectType1 + "_Project"

<# ITEM 5: .NET VERSION TO USE                   #>
$ProjectFramework1 = "net9.0"

<# ITEM 6: .NET LANGUAGE TO USE                  #>
$ProjectLanguage1 = "C#"

<# ITEM 7: WHAT PORT SHOULD THE APP USE FOR HTTP/HTTPS #>
$ProjectHttpPort1 = "5031"

<# ITEM 8: WHAT PORT SHOULD THE APP USE FOR HTTP/HTTPS #>
$ProjectHttpsPort1 = "7090"



<#  DO NOT TOUCH UNLESS REFACTORING THE OVERALL
    script
#>
$FullSolutionPath = $SolutionDir + "\" + $SolutionName
$AreaExists = Test-Path $SolutionDir
$scriptPath = "F:\Colgan_Software\DotNetCli_BatchCreation\SolutionCreator.ps1"
$ProjectSolutionArea = $SolutionDir
$ProjectSolutionName = $SolutionName
$ProjectName = $ProjectName1
$ProjectType = $ProjectType1
$ProjectFramework = $ProjectFramework1
$ProjectLanguage = $ProjectLanguage1
& $scriptPath $ProjectSolutionArea $ProjectSolutionName $ProjectName $ProjectType $ProjectFramework $ProjectLanguage
$returnCode = $LASTEXITCODE
if ($returnCode -gt 1) {
    Write-Output "The Solution Area Directory $SolutionDir was not found.  The dotNet creation script cannot continue"
}
else
{
    

    Write-Output ""
    Write-Output "****************************************************************************"
    Write-Output "The Solution and Project and support files defined were created successfully"
    Write-Output "****************************************************************************"
    Write-Output ""

    $vs2022 = "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe"
    $vsWorkingDir = $FullSolutionPath
    $vsArgValue = $FullSolutionPath + "\" + $SolutionName + ".sln"
    Start-Process $vs2022 -WorkingDirectory $vsWorkingDir -ArgumentList $vsArgValue 

    
}



<#$scriptpath ="F:\_playground\dotNet_ProjectCreation_Batch\SolutionCreator.ps1" -ProjectAreaPath %SolutionDir% -ProjectSolutionName %SolutionName% -ProjectName %ProjectName% -ProjectType %ProjectType% -Framework %SProjectFramework%
powershell -File #>

<#$ProjectHttpPort = $ProjectHttpPort1
$ProjectHttpsPort = $ProjectHttpsPort1
& $scriptPath $ProjectSolutionArea $ProjectSolutionName $ProjectName $ProjectType $ProjectFramework $ProjectLanguage $ProjectHttpPort $ProjectHttpsPort#>