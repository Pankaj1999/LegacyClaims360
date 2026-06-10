# DEV Deployment Instructions

1. Validate latest package from classic build artifact `drop/LegacyClaims360.zip`.
2. Run `Deploy-WebDeployPackage.ps1 -EnvironmentName DEV` from deployment jump host.
3. Execute `Recycle-AppPools.ps1 -EnvironmentName DEV`.
4. Verify `http://devweb01/LegacyClaims360/Login.aspx` and repeat for DEVWEB02.
5. Notify QA channel with deployment timestamp.
