# UAT Deployment Instructions

1. Confirm CAB and business approval ticket references.
2. Trigger manual approval in classic release pipeline stage `UAT Deploy`.
3. Run `Deploy-IISSite.ps1 -EnvironmentName UAT` if site metadata drift is detected.
4. Run `Deploy-WebDeployPackage.ps1 -EnvironmentName UAT`.
5. Execute smoke checks with `CORP\svc_claims_smoke` account.
