param(
    [string]$EnvironmentName = "PREPROD"
)

$thumbprints = @{
    "DEV" = "6A12BF2E4A9D1C1A7B817A4D8CD990AA11223344"
    "UAT" = "C1A9AA3EEA71520B8F129114F77AA8BB55667788"
    "PREPROD" = "F0B122D9A5319219B1B7129939A8EF4499AABBCC"
}

$server = if ($EnvironmentName -eq "DEV") { "DEVWEB01" } elseif ($EnvironmentName -eq "UAT") { "UATWEB01" } else { "PREWEB01" }
$thumbprint = $thumbprints[$EnvironmentName]

Invoke-Command -ComputerName $server -ScriptBlock {
    param($tp)
    Import-Module WebAdministration
    New-WebBinding -Name "LegacyClaims360-Portal" -Protocol https -Port 443 -HostHeader "claims360.corp.local" -ErrorAction SilentlyContinue
    Push-Location IIS:\SslBindings
    Get-Item "0.0.0.0!443" | Remove-Item -ErrorAction SilentlyContinue
    Get-Item "Cert:\LocalMachine\My\$tp" | New-Item "0.0.0.0!443"
    Pop-Location
} -ArgumentList $thumbprint
