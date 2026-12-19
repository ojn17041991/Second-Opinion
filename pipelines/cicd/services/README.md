###### Build

`az bicep build --file pipelines\cicd\services\orchestrator.bicep`

###### Preview

`az deployment group what-if --resource-group rg-so-apps-pre --parameters pipelines\cicd\services\pre.bicepparam --parameters "tag=$sha"`

`az deployment group what-if --resource-group rg-so-apps-prod --parameters pipelines\cicd\services\prod.bicepparam --parameters "tag=$sha"`

###### Deploy

`az deployment group create --resource-group rg-so-apps-pre --parameters pipelines\cicd\services\pre.bicepparam --parameters "tag=$sha"`

`az deployment group create --resource-group rg-so-apps-prod --parameters pipelines\cicd\services\prod.bicepparam --parameters "tag=$sha"`

Set `$sha` to the full commit SHA of the images to deploy. For the checked-out commit: `$sha = git rev-parse HEAD`.
