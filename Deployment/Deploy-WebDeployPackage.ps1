param(
    [string]$PackagePath,
    [string]$EnvironmentName = "DEV"
)

$msDeploy = "C:\Program Files\IIS\Microsoft Web Deploy V3\msdeploy.exe"
$server = if ($EnvironmentName -eq "DEV") { "DEVWEB01" } elseif ($EnvironmentName -eq "UAT") { "UATWEB01" } else { "PREWEB01" }

& $msDeploy -verb:sync -source:package="$PackagePath" -dest:auto,computerName="https://$server:8172/msdeploy.axd?site=LegacyClaims360-Portal",authType="NTLM" -setParam:name="IIS Web Application Name",value="LegacyClaims360-Portal"

if ($LASTEXITCODE -ne 0) {
    throw "Web Deploy package deployment failed for $EnvironmentName"
}
