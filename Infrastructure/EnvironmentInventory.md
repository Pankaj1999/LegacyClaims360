# Environment Inventory

## Networking

- DEV ingress: `dev-claims-lb.corp.local`
- UAT ingress: `uat-claims-lb.corp.local`
- PREPROD ingress: `pre-claims-lb.corp.local`
- net.tcp port 8090 opened only inside corp datacenter VLAN 12

## Service Accounts

- `CORP\svc_claims_deploy` for deployment tasks
- `CORP\svc_claims_app` for app pool identity
- `CORP\svc_claims_smoke` for smoke checks

## Data Endpoints

- Oracle: ORADEV01, ORAUAT01, ORAPRE01
- SQL Server: SQLDEV01, SQLUAT01, SQLPRE01

## Legacy Constraints

- Machine.config contains custom Oracle performance counters expected by app startup.
- IIS nodes are maintained by separate operations team; config drift is common.
- ARR routing and sticky sessions are required for multi-step claim submission.
