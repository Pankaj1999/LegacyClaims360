param(
    [string]$EnvironmentName = "DEV",
    [string]$WebSiteName = "LegacyClaims360-Portal"
)

$targetServer = if ($EnvironmentName -eq "DEV") { "DEVWEB01" } elseif ($EnvironmentName -eq "UAT") { "UATWEB01" } else { "PREWEB01" }
$physicalPath = "D:\LegacyApps\LegacyClaims360\Portal"

Write-Host "Deploying $WebSiteName to $targetServer"
Import-Module WebAdministration

Invoke-Command -ComputerName $targetServer -ScriptBlock {
    param($name, $path)
    if (-not (Test-Path "IIS:\Sites\$name")) {
        New-Website -Name $name -Port 80 -PhysicalPath $path -ApplicationPool "LegacyClaims360-AppPool"
    }
    Set-ItemProperty "IIS:\Sites\$name" -Name physicalPath -Value $path
} -ArgumentList $WebSiteName, $physicalPath
