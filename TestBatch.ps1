
$SolutionDir = "F:\_playground"
$SolutionName = "DanNewConsoleSolution"
$ProjectName1 = "DanTestConsoleProject"
$ProjectType1 = "console"
$ProjectFramework1 = "net9.0"
$FullSolutionPath = $SolutionDir + "\" + $SolutionName
$AreaExists = Test-Path $SolutionDir
$scriptPath = "F:\_playground\dotNet_ProjectCreation_Batch\SolutionCreator.ps1"
$ProjectSolutionArea = $SolutionDir
$ProjectSolutionName = $SolutionName
$ProjectName = $ProjectName1
$ProjectType = $ProjectType1
$ProjectFramework = $ProjectFramework1
& $scriptPath $ProjectSolutionArea $ProjectSolutionName $ProjectName $ProjectType $ProjectFramework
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