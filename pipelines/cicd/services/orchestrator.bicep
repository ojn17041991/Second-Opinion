targetScope = 'resourceGroup'

import { getContainerAppEnvironmentName, getApiServiceEnvironmentVariableName, getInternalContainerAppUrl, getApplicationInsightsName, getMonitorName, getSharedName, getServiceBusNamespace, getKeyVaultName } from '../../helpers/naming.bicep'

@allowed(['pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Container image tag to deploy. Must be supplied at deployment time.')
param tag string = ''

@description('Service definitions loaded from services.json file.')
var services = json(loadTextContent('../services.json')).services

@description('Internal addresses of API services in the Container Apps environment.')
var apiServiceEnvironmentVariables = map(filter(services, service => service.type == 'api' && !service.externalIngress), service => {
  name: getApiServiceEnvironmentVariableName(service.name)
  value: getInternalContainerAppUrl(projectName, service.name, environment, containerAppEnvironment.properties.defaultDomain)
})

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: getContainerAppEnvironmentName(projectName, environment)
}

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: getKeyVaultName(subscription().id, projectName, environment)
  scope: resourceGroup(getSharedName(projectName, environment))
}

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: getApplicationInsightsName(projectName, environment)
  scope: resourceGroup(getMonitorName(projectName, environment))
}

module service './service/apps.bicep' = [for service in services: {
  name: 'cicd-service-${service.name}'
  params: {
		environment: environment
		projectName: projectName
		serviceName: service.name
		serviceType: service.type
		externalIngress: service.externalIngress
		containerAppEnvironmentId: containerAppEnvironment.id
		applicationInsightsConnectionString: applicationInsights.properties.ConnectionString
		serviceBusNamespace: getServiceBusNamespace(subscription().id, projectName, environment)
		keyVaultUrl: keyVault.properties.vaultUri
		apiServiceEnvironmentVariables: apiServiceEnvironmentVariables
		tag: tag
  }
}]

output servicePrincipalIds array = [for (svc, i) in services: service[i].outputs.managedIdentityPrincipalId]
