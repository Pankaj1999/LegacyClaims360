# LegacyClaims360

LegacyClaims360 is a legacy enterprise insurance claims platform built as a multi-project .NET Framework 4.0 solution hosted on Windows Server + IIS.

## Portfolio Structure

- **ClaimsPortal.Web**: ASP.NET Web Forms UI (Windows Authentication + Session State)
- **ClaimsServices.WCF**: WCF service tier (netTcpBinding hosted in IIS)
- **ClaimsDataAccess**: Shared repository/data access library using Oracle + SQL Server
- **Deployment**: PowerShell and Web Deploy based operational scripts
- **AzureDevOps**: Classic build/release pipeline artifacts
- **Infrastructure**: IIS/ARR/environment/server/certificate inventories

## Runtime Characteristics

- Tight dependency on Active Directory integrated authentication
- Long-running ASP.NET in-proc session state for multi-step claim workflows
- Oracle and SQL Server mixed data sources in operational paths
- WCF endpoints with IIS/net.tcp dependencies
- Environment-specific config transforms and server naming assumptions

## Why This Repository Exists

This repository intentionally includes realistic technical debt patterns accumulated over 10+ years to support AI-assisted modernization analysis, including:

- legacy hosting assumptions
- operationally fragile deployment patterns
- infrastructure drift
- aging certificate lifecycle management
- hardcoded server and app pool references
- tightly coupled config-driven behavior

See supporting documents:

- `/TechnicalDebtRegister.md`
- `/ModernizationChallenges.md`
- `/DeploymentGuide.md`
- `/EnvironmentOverview.md`
