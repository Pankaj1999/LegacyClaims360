# PREPROD Deployment Instructions

1. Confirm production certificate thumbprints are copied to PREPROD variable set.
2. Execute `Bind-Certificates.ps1 -EnvironmentName PREPROD`.
3. Deploy package using service account with local admin rights on PREWEB01.
4. Recycle app pools and verify WCF endpoint `net.tcp://presvc01:8090/ClaimsService.svc`.
5. Keep rollback package for 14 days under `D:\LegacyApps\Backups\LegacyClaims360`.
