###### Build

`az bicep build --file pipelines\cicd\services\orchestrator.bicep`

###### Preview

`az deployment sub what-if --location uksouth --template-file pipelines\cicd\services\orchestrator.bicep --parameters pipelines\cicd\services\pre.bicepparam --parameters "tag=$sha"`

`az deployment sub what-if --location uksouth --template-file pipelines\cicd\services\orchestrator.bicep --parameters pipelines\cicd\services\prod.bicepparam --parameters "tag=$sha"`

###### Deploy

`az deployment sub create --location uksouth --template-file pipelines\cicd\services\orchestrator.bicep --parameters pipelines\cicd\services\pre.bicepparam --parameters "tag=$sha"`

`az deployment sub create --location uksouth --template-file pipelines\cicd\services\orchestrator.bicep --parameters pipelines\cicd\services\prod.bicepparam --parameters "tag=$sha"`

Set `$sha` to the full commit SHA of the images to deploy. For the checked-out commit: `$sha = git rev-parse HEAD`.
