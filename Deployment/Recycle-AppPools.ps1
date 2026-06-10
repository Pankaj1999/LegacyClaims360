param(
    [string]$EnvironmentName = "DEV"
)

$serverList = if ($EnvironmentName -eq "DEV") { @("DEVWEB01", "DEVWEB02") } elseif ($EnvironmentName -eq "UAT") { @("UATWEB01") } else { @("PREWEB01") }

foreach ($server in $serverList) {
    Write-Host "Recycling app pool on $server"
    Invoke-Command -ComputerName $server -ScriptBlock {
        Import-Module WebAdministration
        Restart-WebAppPool -Name "LegacyClaims360-AppPool"
        Restart-WebAppPool -Name "LegacyClaims360-WCFPool"
    }
}
