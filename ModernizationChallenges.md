# Modernization Challenges

## Application Layer

- Web Forms postback lifecycle and session-heavy pages are tightly coupled with UI events.
- Authentication relies on Windows Integrated security, difficult to externalize.
- Legacy code-behind patterns complicate separation of concerns.

## Service Layer

- WCF net.tcp endpoints require protocol and hosting translation for cloud migration.
- Service contracts are synchronous and optimized for on-prem LAN latency.
- Service throttling/timeouts are tuned for IIS on dedicated Windows servers.

## Data Layer

- Oracle and SQL Server coexistence introduces duplicated data access logic.
- Stored-procedure-first strategy reduces portability to managed database services.
- Connection management assumes stable low-latency intranet connectivity.

## Platform & Operations

- Classic release pipelines are not IaC-native and rely on deployment groups.
- IIS and ARR routing are configured with environment-specific assumptions.
- Certificate management is tracked manually through spreadsheets and scripts.

## Low-Risk Starting Points

- Convert release definitions to YAML templates while preserving deployment gates.
- Externalize static server names and app pool settings to variable groups.
- Introduce adapter layer around WCF operations before full API migration.
- Move session-affecting claim workflow state into persistent backing store.
