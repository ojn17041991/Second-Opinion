## Build

```powershell
az bicep build --file pipelines/infra/orchestrator.bicep
```

## Dry Run

```powershell
az deployment sub what-if `
  --location uksouth `
  --template-file pipelines/infra/orchestrator.bicep `
  --parameters pipelines/infra/params/dev.bicepparam
```

## Deploy

```powershell
az deployment sub create `
  --location uksouth `
  --template-file pipelines/infra/orchestrator.bicep `
  --parameters pipelines/infra/params/dev.bicepparam
```
