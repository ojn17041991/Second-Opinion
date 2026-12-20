# Infrastructure commands

Run these from the repository root. They use the dev parameter file.

## Build

```powershell
az bicep build --file pipelines/infra/orchestrator.bicep
az bicep build-params --file pipelines/infra/params/dev.bicepparam --outfile $env:TEMP\infra-dev.json
```

## What-if (dev)

```powershell
az deployment sub what-if `
  --location uksouth `
  --template-file pipelines/infra/orchestrator.bicep `
  --parameters pipelines/infra/params/dev.bicepparam
```

## Deploy (dev)

```powershell
az deployment sub create `
  --location uksouth `
  --template-file pipelines/infra/orchestrator.bicep `
  --parameters pipelines/infra/params/dev.bicepparam
```
