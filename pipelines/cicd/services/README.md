###### Build

`az bicep build --file pipelines\cicd\services\orchestrator.bicep`

###### Preview

`az deployment group what-if --resource-group rg-so-apps-pre --template-file pipelines\cicd\services\orchestrator.bicep --parameters environment=pre projectName=so tag=latest`

`az deployment group what-if --resource-group rg-so-apps-prod --template-file pipelines\cicd\services\orchestrator.bicep --parameters environment=prod projectName=so tag=latest`

###### Deploy

`az deployment group create --resource-group rg-so-apps-pre --template-file pipelines\cicd\services\orchestrator.bicep --parameters environment=pre projectName=so tag=latest`

`az deployment group create --resource-group rg-so-apps-prod --template-file pipelines\cicd\services\orchestrator.bicep --parameters environment=prod projectName=so tag=latest`
