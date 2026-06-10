# Deployment Guide

## Deployment Model

LegacyClaims360 is deployed manually using PowerShell from deployment jump boxes. Builds produce Web Deploy packages that are promoted to DEV, UAT, and PREPROD.

## Standard Steps

1. Trigger classic build and collect package output.
2. Update release variables for target environment.
3. Execute certificate binding script if thumbprints changed.
4. Recycle app pools during low-traffic maintenance window.
5. Deploy WCF and Web packages with Web Deploy scripts.
6. Perform smoke validation from on-prem browser clients.

## Environment Notes

- **DEV**: Frequent deployments, relaxed manual approval.
- **UAT**: Business validation required before PREPROD promotion.
- **PREPROD**: Change advisory sign-off + strict downtime windows.

Detailed commands are in `/Deployment` scripts and environment instruction markdown files.
