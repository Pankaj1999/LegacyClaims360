# Technical Debt Register

| ID | Area | Debt Item | Impact | Risk |
|----|------|-----------|--------|------|
| TD-001 | Hosting | IIS server names hardcoded in scripts and configs | Fragile deployments | High |
| TD-002 | Security | Static `machineKey` shared between environments | Cross-environment coupling | Medium |
| TD-003 | App Architecture | Web Forms + code-behind stateful interactions | Difficult to test/modernize | High |
| TD-004 | Integration | WCF netTcpBinding dependency | Migration complexity to cloud-native APIs | High |
| TD-005 | Data | Mixed Oracle + SQL Server transactional paths | Operational complexity and vendor lock-in | High |
| TD-006 | DevOps | Classic Azure DevOps release pipelines | Limited traceability and drift control | Medium |
| TD-007 | Deployment | Manual approval gates and deployment groups | Slow, error-prone releases | Medium |
| TD-008 | Session | Long session timeout and in-proc state | Scale-out and resiliency issues | High |
| TD-009 | Config | Environment transforms and machine.config assumptions | Fragile runtime behavior | Medium |
| TD-010 | PKI | Certificates nearing expiration in PREPROD | Service interruption risk | High |
