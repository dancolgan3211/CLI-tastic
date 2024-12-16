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
 	[string]$Framework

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
        dotnet new $ProjectType -n $ProjectName --framework $Framework

        cd $ProjectAreaPath\$ProjectSolutionName
        dotnet sln $SolutionName".sln" add $ProjectAreaPath\$ProjectSolutionName\$ProjectName\$ProjectName


        cd $ProjectAreaPath\$ProjectSolutionName\$ProjectName\$ProjectName
        dotnet add $ProjectName".csproj" package Microsoft.Extensions.Logging
        dotnet add $ProjectName".csproj" package Newtonsoft.Json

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