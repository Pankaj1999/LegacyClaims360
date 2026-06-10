# Environment Overview

## DEV

- Web servers: DEVWEB01, DEVWEB02
- Service host: DEVSVC01
- Databases: ORADEV01 / SQLDEV01
- Purpose: Development integration and smoke testing

## UAT

- Web server: UATWEB01
- Service host: UATSVC01
- Databases: ORAUAT01 / SQLUAT01
- Purpose: Business UAT and release readiness

## PREPROD

- Web server: PREWEB01
- Service host: PRESVC01
- Databases: ORAPRE01 / SQLPRE01
- Purpose: Final validation mirroring production footprint

## Shared Operational Constraints

- Domain-joined Windows Server VMs
- IIS + ARR based ingress routing
- Windows Authentication with constrained delegation
- Manual certificate lifecycle tracking
